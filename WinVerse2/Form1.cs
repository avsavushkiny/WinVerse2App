using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Web.Script.Serialization;

namespace WinVerse2
{
    public partial class Form1 : Form
    {
        private BackgroundWorker worker;
        private string configFilePath;
        private string reposHistoryFilePath;
        private JavaScriptSerializer jsonSerializer;

        // Placeholder texts
        private const string REPO_URL_PLACEHOLDER = "https://github.com/username/repository.git";
        private const string TOKEN_PLACEHOLDER = "Enter your personal access token";
        private const string FILENAME_PLACEHOLDER = "newfile.txt";
        //private const string COMMIT_TEMPLATE_PLACEHOLDER = "Select commit template...";

        // List to store repository history
        private List<RepositoryHistoryItem> repositoryHistory;
        // Относительный путь от корня репозитория
        private string currentRelativePath = "";
        private Dictionary<string, string> commitTemplates;

        private const string DEFAULT_REPOS_FOLDER = "GitRepos";

        private string GetCurrentRelativePath()
        {
            return currentRelativePath;
        }

        private void SetCurrentRelativePath(string path)
        {
            currentRelativePath = path;
            UpdateCurrentPathLabel();
        }

        private void UpdateCurrentPathLabel()
        {
            string displayPath = string.IsNullOrEmpty(currentRelativePath) ? "\\" : $"\\{currentRelativePath}";
            lblCurrentPath.Text = $"Current path: {displayPath}";
            lblCurrentPath.Visible = true;
        }

        private string GetFullPath(string relativePath)
        {
            string repoPath = txtRepoPath.Text;
            if (string.IsNullOrEmpty(currentRelativePath))
            {
                return Path.Combine(repoPath, relativePath);
            }
            else
            {
                return Path.Combine(repoPath, currentRelativePath, relativePath);
            }
        }

        private void lstFiles_DoubleClick(object sender, EventArgs e)
        {
            if (lstFiles.SelectedItem == null) return;

            string selectedItem = lstFiles.SelectedItem.ToString();

            // Если это папка (обозначена квадратными скобками)
            if (selectedItem.StartsWith("[") && selectedItem.EndsWith("]"))
            {
                string folderName = selectedItem.Trim('[', ']');

                // Специальный случай - переход на уровень выше
                if (folderName == "..")
                {
                    NavigateUp();
                }
                else
                {
                    NavigateIntoFolder(folderName);
                }
            }
            else
            {
                // Если это файл - открываем его
                menuOpenWithDefault_Click(sender, e);
            }
        }

        private void NavigateUp()
        {
            if (string.IsNullOrEmpty(currentRelativePath))
                return;

            // Переходим на уровень выше
            string parentPath = Path.GetDirectoryName(currentRelativePath);
            SetCurrentRelativePath(parentPath);
            RefreshFileList();
        }

        private void NavigateIntoFolder(string folderName)
        {
            string newPath = string.IsNullOrEmpty(currentRelativePath)
                ? folderName
                : Path.Combine(currentRelativePath, folderName);

            SetCurrentRelativePath(newPath);
            RefreshFileList();
        }

        public Form1()
        {
            commitTemplates = new Dictionary<string, string>
            {
                ["Autocommit"] = "Autocommit",
                ["Feature"] = "feat: ",
                ["Fix"] = "fix: ",
                ["Docs"] = "docs: ",
                ["Style"] = "style: ",
                ["Refactor"] = "refactor: ",
                ["Test"] = "test: ",
                ["Chore"] = "chore: ",
                ["Performance"] = "perf: ",
                ["Build"] = "build: ",
                ["CI"] = "ci: "
            };

            InitializeComponent();
            InitializeBackgroundWorker();
            InitializePlaceholderText();
            InitializeDarkContextMenu();
            InitializeCommitMessageContextMenu();
            InitializeToolTips();

            // цвет
            InitializeFileListStyling();


            btnSwitchBranch.Click += btnSwitchBranch_Click;
            btnCreateBranch.Click += btnCreateBranch_Click;
            btnDeleteBranch.Click += btnDeleteBranch_Click;
            btnMergeBranch.Click += btnMergeBranch_Click;
            cmbBranches.SelectedIndexChanged += cmbBranches_SelectedIndexChanged;
            //end 2510

            configFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "GitManager", "config.json");
            reposHistoryFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "GitManager", "repos_history.json");
            jsonSerializer = new JavaScriptSerializer();
            repositoryHistory = new List<RepositoryHistoryItem>();

            // Создаем папку для репозиториев по умолчанию
            EnsureDefaultReposFolder();

            LoadSavedData();
            LoadRepositoriesHistory();

            // Обновляем Токен по чек-боксу
            UpdateTokenVisibility();

            // Устанавливаем светлосерый цвет для текста URL
            if (txtRepoUrl.Text != REPO_URL_PLACEHOLDER)
            {
                txtRepoUrl.ForeColor = Color.Gray;
            }

            if (txtToken.Text != TOKEN_PLACEHOLDER)
            {
                txtToken.ForeColor = Color.Gray;
            }

            if (txtFileName.Text != FILENAME_PLACEHOLDER)
            {
                txtFileName.ForeColor = Color.Gray;
            }

            InitializeBranchControls();
            DisplayVersion();
            UpdateRepositoriesComboBox();
            RefreshBranchesList();
        }

        // Класс для хранения истории репозиториев
        public class RepositoryHistoryItem
        {
            public string Name { get; set; }
            public string Url { get; set; }
            public string LocalPath { get; set; }
            public DateTime LastAccessed { get; set; }
        }

        private void InitializeBackgroundWorker()
        {
            worker = new BackgroundWorker();
            worker.WorkerReportsProgress = true;
            worker.WorkerSupportsCancellation = true;
            worker.DoWork += Worker_DoWork;
            worker.RunWorkerCompleted += Worker_RunWorkerCompleted;
        }

        private void InitializePlaceholderText()
        {
            // Set initial placeholder state
            txtRepoUrl_Leave(null, null);
            txtToken_Leave(null, null);
            txtFileName_Leave(null, null);
        }

        private void InitializeDarkContextMenu()
        {
            // Настройка рендерера для темной темы
            contextMenuFiles.Renderer = new DarkToolStripRenderer();
        }

        #region Repository History Methods

        private void LoadRepositoriesHistory()
        {
            try
            {
                if (File.Exists(reposHistoryFilePath))
                {
                    string json = File.ReadAllText(reposHistoryFilePath);
                    repositoryHistory = jsonSerializer.Deserialize<List<RepositoryHistoryItem>>(json) ?? new List<RepositoryHistoryItem>();

                    // Сортируем по дате последнего доступа (сначала новые)
                    repositoryHistory = repositoryHistory.OrderByDescending(r => r.LastAccessed).ToList();

                    AppendOutput($"Loaded {repositoryHistory.Count} repositories from history");
                }
            }
            catch (Exception ex)
            {
                AppendOutput($"Error loading repositories history: {ex.Message}");
                repositoryHistory = new List<RepositoryHistoryItem>();
            }
        }

        private void SaveRepositoriesHistory()
        {
            try
            {
                string directory = Path.GetDirectoryName(reposHistoryFilePath);
                if (!Directory.Exists(directory))
                    Directory.CreateDirectory(directory);

                string json = jsonSerializer.Serialize(repositoryHistory);
                File.WriteAllText(reposHistoryFilePath, json, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                AppendOutput($"Error saving repositories history: {ex.Message}");
            }
        }

        private void AddToRepositoryHistory(string name, string url, string localPath)
        {
            try
            {
                // Проверяем, существует ли уже такой репозиторий в истории
                var existingRepo = repositoryHistory.FirstOrDefault(r =>
                    r.Url.Equals(url, StringComparison.OrdinalIgnoreCase) ||
                    r.LocalPath.Equals(localPath, StringComparison.OrdinalIgnoreCase));

                if (existingRepo != null)
                {
                    // Обновляем существующую запись
                    existingRepo.Name = name;
                    existingRepo.LocalPath = localPath;
                    existingRepo.LastAccessed = DateTime.Now;

                    // Перемещаем в начало списка
                    repositoryHistory.Remove(existingRepo);
                    repositoryHistory.Insert(0, existingRepo);
                }
                else
                {
                    // Добавляем новую запись
                    var newRepo = new RepositoryHistoryItem
                    {
                        Name = name,
                        Url = url,
                        LocalPath = localPath,
                        LastAccessed = DateTime.Now
                    };

                    repositoryHistory.Insert(0, newRepo);
                }

                // Ограничиваем размер истории (например, последние 20 репозиториев)
                if (repositoryHistory.Count > 20)
                {
                    repositoryHistory = repositoryHistory.Take(20).ToList();
                }

                SaveRepositoriesHistory();
                UpdateRepositoriesComboBox();

                AppendOutput($"Repository '{name}' added to history");
            }
            catch (Exception ex)
            {
                AppendOutput($"Error adding to repository history: {ex.Message}");
            }
        }

        // Метод показывает домен git
        private void UpdateRepositoriesComboBox()
        {
            try
            {
                cmbRepositoriesHistory.BeginUpdate();
                cmbRepositoriesHistory.Items.Clear();

                foreach (var repo in repositoryHistory)
                {
                    string displayText;

                    if (!string.IsNullOrEmpty(repo.Url))
                    {
                        string domain = ExtractDomainFromUrl(repo.Url);
                        displayText = $"{domain} - {repo.Name}";
                    }
                    else
                    {
                        displayText = $"local - {repo.Name}";
                    }

                    cmbRepositoriesHistory.Items.Add(displayText);
                }

                if (cmbRepositoriesHistory.Items.Count > 0)
                {
                    cmbRepositoriesHistory.SelectedIndex = 0;
                }

                cmbRepositoriesHistory.EndUpdate();

                // Показываем/скрываем метку и комбобокс в зависимости от наличия истории
                lblRepositoriesHistory.Visible = cmbRepositoriesHistory.Items.Count > 0;
                cmbRepositoriesHistory.Visible = cmbRepositoriesHistory.Items.Count > 0;
            }
            catch (Exception ex)
            {
                AppendOutput($"Error updating repositories combo box: {ex.Message}");
            }
        }

        private string ExtractDomainFromUrl(string url)
        {
            try
            {
                if (string.IsNullOrEmpty(url))
                    return "local";

                // Обрабатываем git URL форматы
                if (url.StartsWith("git@"))
                {
                    // Формат: git@github.com:username/repo.git
                    int atIndex = url.IndexOf('@');
                    int colonIndex = url.IndexOf(':');
                    if (atIndex >= 0 && colonIndex > atIndex)
                    {
                        return url.Substring(atIndex + 1, colonIndex - atIndex - 1);
                    }
                }
                else if (url.StartsWith("http"))
                {
                    // Формат: https://github.com/username/repo.git
                    Uri uri = new Uri(url);
                    return uri.Host;
                }
                else if (url.Contains("://"))
                {
                    // Другие протоколы
                    Uri uri = new Uri(url);
                    return uri.Host;
                }

                return "unknown";
            }
            catch (Exception)
            {
                return "invalid";
            }
        }
        //end Метод показывает домен git

        private void cmbRepositoriesHistory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbRepositoriesHistory.SelectedIndex >= 0 && cmbRepositoriesHistory.SelectedIndex < repositoryHistory.Count)
            {
                var selectedRepo = repositoryHistory[cmbRepositoriesHistory.SelectedIndex];

                // Обновляем поля формы
                txtRepoUrl.Text = selectedRepo.Url;
                txtRepoPath.Text = selectedRepo.LocalPath;

                // Сбрасываем текущий путь
                SetCurrentRelativePath("");

                // Обновляем цвет текста
                txtRepoUrl.ForeColor = Color.LightGray;

                // Обновляем дату последнего доступа
                selectedRepo.LastAccessed = DateTime.Now;
                SaveRepositoriesHistory();

                // Обновляем список файлов
                RefreshFileList();

                AppendOutput($"Switched to repository: {selectedRepo.Name}");
            }
        }

        private void btnClearHistory_Click(object sender, EventArgs e)
        {
            try
            {
                var result = MessageBox.Show("Are you sure you want to clear all repository history?",
                    "Confirm Clear", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    repositoryHistory.Clear();
                    SaveRepositoriesHistory();
                    UpdateRepositoriesComboBox();
                    AppendOutput("Repository history cleared");
                }
            }
            catch (Exception ex)
            {
                AppendOutput($"Error clearing repository history: {ex.Message}");
            }
        }

        #endregion

        #region Placeholder Text Methods

        private void txtRepoUrl_Enter(object sender, EventArgs e)
        {
            if (txtRepoUrl.Text == REPO_URL_PLACEHOLDER)
            {
                txtRepoUrl.Text = "";
                txtRepoUrl.ForeColor = Color.LightGray;
            }
        }

        private void txtRepoUrl_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRepoUrl.Text))
            {
                txtRepoUrl.Text = REPO_URL_PLACEHOLDER;
                txtRepoUrl.ForeColor = Color.Gray;
            }
            else
            {
                // Если текст не placeholder, устанавливаем светлосерый цвет
                txtRepoUrl.ForeColor = Color.LightGray;
            }
        }

        //private void txtToken_Enter(object sender, EventArgs e)
        //{
        //    if (txtToken.Text == TOKEN_PLACEHOLDER)
        //    {
        //        txtToken.Text = "";
        //        txtToken.ForeColor = Color.LightGray; // Изменено на светлосерый
        //        txtToken.PasswordChar = '*';
        //    }
        //}


        //private void txtToken_Leave(object sender, EventArgs e)
        //{
        //    if (string.IsNullOrWhiteSpace(txtToken.Text))
        //    {
        //        txtToken.Text = TOKEN_PLACEHOLDER;
        //        txtToken.ForeColor = Color.Gray;
        //        txtToken.PasswordChar = '\0';
        //    }
        //    else
        //    {
        //        // Если текст не placeholder, устанавливаем светлосерый цвет
        //        txtToken.ForeColor = Color.LightGray;
        //    }
        //}

        private void txtToken_Enter(object sender, EventArgs e)
        {
            if (txtToken.Text == TOKEN_PLACEHOLDER)
            {
                txtToken.Text = "";
                txtToken.ForeColor = Color.LightGray;
                // Устанавливаем маску символов в зависимости от состояния чек-бокса
                if (!chkShowToken.Checked)
                {
                    txtToken.PasswordChar = '*';
                }
            }
        }

        private void txtToken_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtToken.Text))
            {
                txtToken.Text = TOKEN_PLACEHOLDER;
                txtToken.ForeColor = Color.Gray;
                txtToken.PasswordChar = '\0'; // Убираем маску для placeholder
            }
            else
            {
                txtToken.ForeColor = Color.LightGray;
                // Устанавливаем маску в зависимости от состояния чек-бокса
                if (!chkShowToken.Checked)
                {
                    txtToken.PasswordChar = '*';
                }
            }
        }

        private void txtFileName_Enter(object sender, EventArgs e)
        {
            if (txtFileName.Text == FILENAME_PLACEHOLDER)
            {
                txtFileName.Text = "";
                txtFileName.ForeColor = Color.LightGray;
            }
        }

        private void txtFileName_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFileName.Text))
            {
                txtFileName.Text = FILENAME_PLACEHOLDER;
                txtFileName.ForeColor = Color.Gray;
            }
        }

        #endregion

        // Helper methods to check if fields contain placeholder text
        private string GetRepoUrl()
        {
            string url = txtRepoUrl.Text.Trim();
            return (url == REPO_URL_PLACEHOLDER) ? "" : url;
        }

        private string GetToken()
        {
            string token = txtToken.Text.Trim();
            return (token == TOKEN_PLACEHOLDER) ? "" : token;
        }

        private string GetFileName()
        {
            string fileName = txtFileName.Text.Trim();
            return (fileName == FILENAME_PLACEHOLDER) ? "" : fileName;
        }

        private string GetCommitMessageWithDateTime()
        {
            string baseMessage = txtCommitMessage.Text.Trim();

            if (chkAutoDateTime.Checked)
            {
                string dateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                return $"{baseMessage} - {dateTime}";
            }

            return baseMessage;
        }

        private void UpdateSelectedCount()
        {
            int selectedCount = lstFiles.SelectedItems.Count;
            lblSelectedCount.Text = $"Selected: {selectedCount}";

            // Изменяем цвет в зависимости от количества выбранных файлов
            if (selectedCount == 0)
                lblSelectedCount.ForeColor = Color.LightGray;
            else if (selectedCount == 1)
                lblSelectedCount.ForeColor = Color.LightBlue;
            else
                lblSelectedCount.ForeColor = Color.LightCoral;
        }

        private void lstFiles_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateSelectedCount();
        }

        private void LoadSavedData()
        {
            try
            {
                if (File.Exists(configFilePath))
                {
                    string json = File.ReadAllText(configFilePath);
                    var config = jsonSerializer.Deserialize<Dictionary<string, string>>(json);

                    if (config != null)
                    {
                        if (config.ContainsKey("RepoPath"))
                            txtRepoPath.Text = config["RepoPath"];
                        if (config.ContainsKey("Token") && !string.IsNullOrEmpty(config["Token"]))
                        {
                            txtToken.Text = config["Token"];
                            txtToken.ForeColor = SystemColors.WindowText;
                            txtToken.PasswordChar = '*';
                        }
                        if (config.ContainsKey("RepoUrl") && !string.IsNullOrEmpty(config["RepoUrl"]))
                        {
                            txtRepoUrl.Text = config["RepoUrl"];
                            txtRepoUrl.ForeColor = SystemColors.WindowText;
                        }
                        if (config.ContainsKey("AutoDateTime"))
                        {
                            chkAutoDateTime.Checked = bool.Parse(config["AutoDateTime"]);
                        }
                        if (config.ContainsKey("CommitMessage") && !string.IsNullOrEmpty(config["CommitMessage"]))
                        {
                            txtCommitMessage.Text = config["CommitMessage"];
                        }
                        // Сохраняем состояние чек-бокса Токена
                        if (config.ContainsKey("ShowToken"))
                        {
                            chkShowToken.Checked = bool.Parse(config["ShowToken"]);
                        }

                        AppendOutput("Configuration loaded successfully");
                        RefreshFileList();
                    }
                }
            }
            catch (Exception ex)
            {
                AppendOutput($"Error loading configuration: {ex.Message}");
            }
        }


        private void SaveSettings()
        {
            try
            {
                string directory = Path.GetDirectoryName(configFilePath);
                if (!Directory.Exists(directory))
                    Directory.CreateDirectory(directory);

                var config = new Dictionary<string, string>
                {
                    ["RepoPath"] = txtRepoPath.Text,
                    ["Token"] = GetToken(),
                    ["RepoUrl"] = GetRepoUrl(),
                    ["AutoDateTime"] = chkAutoDateTime.Checked.ToString(),
                    ["CommitMessage"] = txtCommitMessage.Text,
                    ["ShowToken"] = chkShowToken.Checked.ToString()
                };

                string json = jsonSerializer.Serialize(config);
                File.WriteAllText(configFilePath, json, Encoding.UTF8);

                AppendOutput("✓ Settings saved successfully");
            }
            catch (Exception ex)
            {
                AppendOutput($"Error saving settings: {ex.Message}");
            }
        }

        private void btnSaveSettings_Click(object sender, EventArgs e)
        {
            SaveSettings();
        }

        private void btnLoadSettings_Click(object sender, EventArgs e)
        {
            LoadSavedData();
        }

        private void chkAutoDateTime_CheckedChanged(object sender, EventArgs e)
        {
            // Автоматически сохраняем настройку при изменении
            SaveSettings();
        }

        private string GetAuthenticatedUrl(string repoUrl, string token)
        {
            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(repoUrl))
                return repoUrl;

            // Handle different Git hosting services
            if (repoUrl.Contains("github.com"))
            {
                return repoUrl.Replace("https://", $"https://{token}@");
            }
            else if (repoUrl.Contains("gitlab.com"))
            {
                return repoUrl.Replace("https://", $"https://oauth2:{token}@");
            }
            else if (repoUrl.Contains("bitbucket.org"))
            {
                return repoUrl.Replace("https://", $"https://x-token-auth:{token}@");
            }
            else
            {
                // For generic Git servers
                return repoUrl.Replace("https://", $"https://{token}@");
            }
        }

        private string GetRepoNameFromUrl(string repoUrl)
        {
            try
            {
                Uri uri = new Uri(repoUrl);
                string path = uri.AbsolutePath;
                return Path.GetFileNameWithoutExtension(path);
            }
            catch
            {
                return "repository";
            }
        }

        //private void RefreshFileList()
        //{
        //    try
        //    {
        //        string repoPath = txtRepoPath.Text;
        //        if (!Directory.Exists(repoPath) || !Directory.Exists(Path.Combine(repoPath, ".git")))
        //        {
        //            lstFiles.Items.Clear();
        //            UpdateSelectedCount();
        //            return;
        //        }

        //        lstFiles.Items.Clear();

        //        // Добавляем специальный элемент для перехода на уровень выше (если не в корне)
        //        string currentRelativePath = GetCurrentRelativePath();
        //        if (!string.IsNullOrEmpty(currentRelativePath))
        //        {
        //            lstFiles.Items.Add("[..]"); // Специальный элемент для навигации вверх
        //        }

        //        // Получаем все папки в текущей директории
        //        var directories = Directory.GetDirectories(repoPath, "*", SearchOption.TopDirectoryOnly)
        //            .Where(dir => !dir.Contains("\\.git\\") && !dir.Contains("/.git/"))
        //            .Select(dir => Path.GetFileName(dir))
        //            .OrderBy(dir => dir)
        //            .ToList();

        //        // Добавляем папки с специальным префиксом
        //        foreach (var directory in directories)
        //        {
        //            lstFiles.Items.Add($"[{directory}]"); // Папки в квадратных скобках
        //        }

        //        // Получаем все файлы в текущей директории
        //        var files = Directory.GetFiles(repoPath, "*", SearchOption.TopDirectoryOnly)
        //            .Where(file => !file.Contains("\\.git\\") && !file.Contains("/.git/"))
        //            .Select(file => Path.GetFileName(file))
        //            .OrderBy(file => file)
        //            .ToList();

        //        // Добавляем файлы
        //        foreach (var file in files)
        //        {
        //            lstFiles.Items.Add(file);
        //        }

        //        UpdateSelectedCount();
        //        AppendOutput($"Found {directories.Count} folders and {files.Count} files in current directory");
        //    }
        //    catch (Exception ex)
        //    {
        //        AppendOutput($"Error refreshing file list: {ex.Message}");
        //    }
        //}

        private void RefreshFileList()
        {
            try
            {
                string repoPath = txtRepoPath.Text;
                if (!Directory.Exists(repoPath) || !Directory.Exists(Path.Combine(repoPath, ".git")))
                {
                    lstFiles.Items.Clear();
                    UpdateSelectedCount();
                    return;
                }

                lstFiles.Items.Clear();

                // Получаем полный путь к текущей директории
                string currentFullPath = string.IsNullOrEmpty(currentRelativePath)
                    ? repoPath
                    : Path.Combine(repoPath, currentRelativePath);

                // Проверяем существование текущей директории
                if (!Directory.Exists(currentFullPath))
                {
                    AppendOutput($"Directory not found: {currentFullPath}");
                    SetCurrentRelativePath(""); // Сбрасываем на корень
                    currentFullPath = repoPath; // Обновляем путь
                }

                // Добавляем специальный элемент для перехода на уровень выше (если не в корне)
                if (!string.IsNullOrEmpty(currentRelativePath))
                {
                    lstFiles.Items.Add("[..]"); // Специальный элемент для навигации вверх
                }

                // Получаем все папки в текущей директории
                var directories = Directory.GetDirectories(currentFullPath, "*", SearchOption.TopDirectoryOnly)
                    .Where(dir => !dir.Contains("\\.git\\") && !dir.EndsWith("\\.git") && !dir.Contains("/.git/"))
                    .Select(dir => Path.GetFileName(dir))
                    .OrderBy(dir => dir)
                    .ToList();

                // Добавляем папки с специальным префиксом
                foreach (var directory in directories)
                {
                    lstFiles.Items.Add($"[{directory}]"); // Папки в квадратных скобках
                }

                // Получаем все файлы в текущей директории
                var files = Directory.GetFiles(currentFullPath, "*", SearchOption.TopDirectoryOnly)
                    .Where(file => !file.Contains("\\.git\\") && !file.Contains("/.git/"))
                    .Select(file => Path.GetFileName(file))
                    .OrderBy(file => file)
                    .ToList();

                // Добавляем файлы
                foreach (var file in files)
                {
                    lstFiles.Items.Add(file);
                }

                UpdateSelectedCount();
                AppendOutput($"Found {directories.Count} folders and {files.Count} files in current directory");
            }
            catch (Exception ex)
            {
                AppendOutput($"Error refreshing file list: {ex.Message}");
            }

            RefreshBranchesList();
        }

        private void btnSelectRepo_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
            {
                txtRepoPath.Text = folderBrowserDialog.SelectedPath;
                SaveSettings();
                RefreshFileList();

                // Добавляем в историю, если это git репозиторий
                if (Directory.Exists(Path.Combine(txtRepoPath.Text, ".git")))
                {
                    string repoName = Path.GetFileName(txtRepoPath.Text);
                    AddToRepositoryHistory(repoName, "", txtRepoPath.Text);
                }
            }
        }

        private void btnRefreshFiles_Click(object sender, EventArgs e)
        {
            RefreshFileList();
        }

        private void btnAddExternalFile_Click(object sender, EventArgs e)
        {
            string repoPath = txtRepoPath.Text;

            if (string.IsNullOrEmpty(repoPath) || !Directory.Exists(Path.Combine(repoPath, ".git")))
            {
                MessageBox.Show("Please select a valid Git repository", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Диалог для выбора файлов И папок
            using (var dialog = new OpenFileDialog())
            {
                dialog.Multiselect = true;
                dialog.Title = "Select files and/or folders to add";
                dialog.ValidateNames = true; // Разрешаем невалидные имена (для папок)
                dialog.CheckFileExists = true;
                dialog.CheckPathExists = true;

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string[] selectedItems = dialog.FileNames;
                        AppendOutput($"Adding {selectedItems.Length} item(s) to repository...");

                        foreach (string sourceItem in selectedItems)
                        {
                            // Проверяем, является ли элемент папкой
                            if (Directory.Exists(sourceItem))
                            {
                                AddFolderToRepository(sourceItem, repoPath);
                            }
                            else if (File.Exists(sourceItem))
                            {
                                AddFileToRepository(sourceItem, repoPath);
                            }
                        }

                        RefreshFileList();
                        AppendOutput($"✓ Successfully added {selectedItems.Length} item(s) to repository");
                    }
                    catch (Exception ex)
                    {
                        AppendOutput($"Error adding external items: {ex.Message}");
                    }
                }
            }
        }

        private void AddFolderToRepository(string sourceFolder, string repoPath)
        {
            try
            {
                string folderName = Path.GetFileName(sourceFolder);
                if (string.IsNullOrEmpty(folderName))
                    folderName = new DirectoryInfo(sourceFolder).Name;

                string destFolderPath = Path.Combine(repoPath, folderName);

                // Если папка уже существует, добавляем суффикс
                if (Directory.Exists(destFolderPath))
                {
                    int counter = 1;
                    string newFolderName;
                    do
                    {
                        newFolderName = $"{folderName}_{counter}";
                        destFolderPath = Path.Combine(repoPath, newFolderName);
                        counter++;
                    } while (Directory.Exists(destFolderPath));
                    folderName = newFolderName;
                }

                // Копируем папку рекурсивно
                CopyDirectory(sourceFolder, destFolderPath, true);
                AppendOutput($"Folder copied to repository: {folderName}");

                // Добавляем папку в git (рекурсивно)
                ExecuteGitCommand($"add \"{folderName}\"", repoPath, $"Folder '{folderName}' added to staging", false);
            }
            catch (Exception ex)
            {
                AppendOutput($"Error adding folder '{Path.GetFileName(sourceFolder)}': {ex.Message}");
            }
        }

        private void AddFileToRepository(string sourceFile, string repoPath)
        {
            try
            {
                string fileName = Path.GetFileName(sourceFile);
                string destFilePath = Path.Combine(repoPath, fileName);

                // Если файл уже существует, добавляем суффикс
                if (File.Exists(destFilePath))
                {
                    string nameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
                    string extension = Path.GetExtension(fileName);
                    int counter = 1;
                    string newFileName;
                    do
                    {
                        newFileName = $"{nameWithoutExt}_{counter}{extension}";
                        destFilePath = Path.Combine(repoPath, newFileName);
                        counter++;
                    } while (File.Exists(destFilePath));
                    fileName = newFileName;
                }

                File.Copy(sourceFile, destFilePath, true);
                AppendOutput($"File copied to repository: {fileName}");

                // Добавляем файл в git
                ExecuteGitCommand($"add \"{fileName}\"", repoPath, $"File '{fileName}' added to staging", false);
            }
            catch (Exception ex)
            {
                AppendOutput($"Error adding file '{Path.GetFileName(sourceFile)}': {ex.Message}");
            }
        }

        // Вспомогательный метод для рекурсивного копирования папок
        private void CopyDirectory(string sourceDir, string destinationDir, bool recursive)
        {
            // Создаем целевую директорию
            Directory.CreateDirectory(destinationDir);

            // Копируем все файлы
            foreach (string file in Directory.GetFiles(sourceDir))
            {
                string destFile = Path.Combine(destinationDir, Path.GetFileName(file));
                File.Copy(file, destFile, true);
            }

            // Рекурсивно копируем подпапки
            if (recursive)
            {
                foreach (string subDir in Directory.GetDirectories(sourceDir))
                {
                    string destSubDir = Path.Combine(destinationDir, Path.GetFileName(subDir));
                    CopyDirectory(subDir, destSubDir, true);
                }
            }
        }

        private void btnDeleteFile_Click(object sender, EventArgs e)
        {
            string repoPath = txtRepoPath.Text;

            if (string.IsNullOrEmpty(repoPath) || !Directory.Exists(Path.Combine(repoPath, ".git")))
            {
                MessageBox.Show("Please select a valid Git repository", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (lstFiles.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select file(s) or folder(s) to delete", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Получаем полный путь к текущей директории
            string currentFullPath = string.IsNullOrEmpty(currentRelativePath)
                ? repoPath
                : Path.Combine(repoPath, currentRelativePath);

            var result = MessageBox.Show($"Are you sure you want to delete {lstFiles.SelectedItems.Count} selected item(s)?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                AppendOutput($"Deleting {lstFiles.SelectedItems.Count} selected item(s)...");

                foreach (var selectedItem in lstFiles.SelectedItems)
                {
                    string itemName = selectedItem.ToString();
                    string fullPath = Path.Combine(currentFullPath, itemName);

                    // Проверяем, является ли элемент папкой
                    bool isFolder = itemName.StartsWith("[") && itemName.EndsWith("]");

                    if (isFolder)
                    {
                        string folderName = itemName.Trim('[', ']');

                        // Пропускаем специальный элемент ".."
                        if (folderName == "..")
                            continue;

                        fullPath = Path.Combine(currentFullPath, folderName);

                        if (Directory.Exists(fullPath))
                        {
                            // Рекурсивно удаляем папку
                            Directory.Delete(fullPath, true);
                            AppendOutput($"Folder deleted: {folderName}");

                            // Удаляем из git
                            ExecuteGitCommand($"rm -r --cached \"{folderName}\"", currentFullPath, $"Folder '{folderName}' removed from git", false);
                        }
                    }
                    else
                    {
                        // Это файл
                        if (File.Exists(fullPath))
                        {
                            File.Delete(fullPath);
                            AppendOutput($"File deleted: {itemName}");

                            // Remove from git if it was tracked
                            ExecuteGitCommand($"rm --cached \"{itemName}\"", currentFullPath, $"File '{itemName}' removed from git", false);
                        }
                        else
                        {
                            AppendOutput($"Item not found: {itemName}");
                        }
                    }
                }

                // Refresh file list after deletion
                RefreshFileList();
                AppendOutput($"✓ Successfully deleted {lstFiles.SelectedItems.Count} item(s)");
            }
            catch (Exception ex)
            {
                AppendOutput($"Error deleting item(s): {ex.Message}");
            }
        }

        //private void btnClone_Click(object sender, EventArgs e)
        //{
        //    string repoUrl = GetRepoUrl();
        //    string token = GetToken();
        //    string basePath = txtRepoPath.Text;

        //    if (string.IsNullOrEmpty(repoUrl))
        //    {
        //        MessageBox.Show("Please enter repository URL", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        return;
        //    }

        //    if (string.IsNullOrEmpty(token))
        //    {
        //        var result = MessageBox.Show("No token provided. Continue without authentication?", "Warning",
        //            MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        //        if (result != DialogResult.Yes)
        //            return;
        //    }

        //    try
        //    {
        //        // Extract repository name from URL
        //        string repoName = ExtractRepoNameFromUrl(repoUrl);

        //        // Используем путь по умолчанию для репозиториев
        //        string fullRepoPath = GetRepoClonePath(repoName);

        //        // Create base directory if it doesn't exist
        //        string reposBasePath = GetDefaultReposPath();
        //        if (!Directory.Exists(reposBasePath))
        //            Directory.CreateDirectory(reposBasePath);

        //        // Check if directory already exists
        //        if (Directory.Exists(fullRepoPath))
        //        {
        //            var result = MessageBox.Show($"Directory '{repoName}' already exists. Overwrite?", "Confirm",
        //                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        //            if (result != DialogResult.Yes)
        //                return;

        //            // Try to delete directory
        //            try
        //            {
        //                Directory.Delete(fullRepoPath, true);
        //            }
        //            catch (Exception ex)
        //            {
        //                AppendOutput($"Error deleting directory: {ex.Message}");
        //                return;
        //            }
        //        }

        //        string authenticatedUrl = GetAuthenticatedUrl(repoUrl, token);

        //        // Клонируем прямо в целевую папку, а не в подпапку
        //        ExecuteGitCommand($"clone {authenticatedUrl} \"{fullRepoPath}\"", reposBasePath, "Repository cloned successfully");

        //        // Update repo path and refresh file list
        //        txtRepoPath.Text = fullRepoPath;
        //        SaveSettings();

        //        // Добавляем в историю репозиториев
        //        AddToRepositoryHistory(repoName, repoUrl, fullRepoPath);
        //    }
        //    catch (Exception ex)
        //    {
        //        AppendOutput($"Error preparing clone: {ex.Message}");
        //    }
        //}

        private void btnClone_Click(object sender, EventArgs e)
        {
            string repoUrl = GetRepoUrl();
            string token = GetToken();

            if (string.IsNullOrEmpty(repoUrl))
            {
                MessageBox.Show("Please enter repository URL", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            AppendOutput($"🔍 Starting clone process for: {repoUrl}");

            try
            {
                // Extract repository name from URL
                string repoName = ExtractRepoNameFromUrl(repoUrl);
                AppendOutput($"📝 Extracted repo name: '{repoName}'");

                // Используем путь по умолчанию для репозиториев
                string fullRepoPath = GetRepoClonePath(repoName);
                AppendOutput($"📍 Target path: {fullRepoPath}");

                // Create base directory if it doesn't exist
                string reposBasePath = GetDefaultReposPath();
                if (!Directory.Exists(reposBasePath))
                {
                    Directory.CreateDirectory(reposBasePath);
                    AppendOutput($"📁 Created base directory: {reposBasePath}");
                }

                // Check if directory already exists
                if (Directory.Exists(fullRepoPath))
                {
                    var result = MessageBox.Show($"Directory '{repoName}' already exists.\n\nPath: {fullRepoPath}\n\nDo you want to overwrite it?",
                        "Repository Exists", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result != DialogResult.Yes)
                    {
                        AppendOutput("❌ Operation cancelled by user");
                        return;
                    }

                    // Try to delete directory
                    try
                    {
                        AppendOutput("🗑️ Removing existing directory...");
                        Directory.Delete(fullRepoPath, true);
                        AppendOutput($"✓ Removed existing directory: {fullRepoPath}");
                    }
                    catch (Exception ex)
                    {
                        AppendOutput($"❌ Error removing existing directory: {ex.Message}");
                        MessageBox.Show($"Cannot remove existing directory: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                string authenticatedUrl = GetAuthenticatedUrl(repoUrl, token);
                AppendOutput($"🔐 Using authenticated URL: {authenticatedUrl.Replace(token, "***")}");

                // Клонируем репозиторий
                ExecuteGitCommand($"clone {authenticatedUrl} \"{fullRepoPath}\"", reposBasePath, "Repository cloned successfully");

                // Update repo path and refresh file list
                txtRepoPath.Text = fullRepoPath;
                SaveSettings();

                // Добавляем в историю репозиториев
                AddToRepositoryHistory(repoName, repoUrl, fullRepoPath);

                AppendOutput("✅ Clone process completed successfully");

            }
            catch (Exception ex)
            {
                AppendOutput($"❌ Error during clone process: {ex.Message}");
                MessageBox.Show($"Error during clone: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetRepoClonePath(string repoName)
        {
            // Просто возвращаем путь к папке репозитория в папке GitRepos
            return Path.Combine(GetDefaultReposPath(), repoName);
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string repoPath = txtRepoPath.Text;
            string fileName = GetFileName();

            if (string.IsNullOrEmpty(repoPath) || !Directory.Exists(Path.Combine(repoPath, ".git")))
            {
                MessageBox.Show("Please select a valid Git repository", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(fileName))
            {
                MessageBox.Show("Please enter file name", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // Create file if it doesn't exist
                string filePath = Path.Combine(repoPath, fileName);
                string directory = Path.GetDirectoryName(filePath);

                // Create directory if it doesn't exist
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                    Directory.CreateDirectory(directory);

                if (!File.Exists(filePath))
                {
                    File.WriteAllText(filePath, $"# {fileName}\n\nThis file was created by WinVerse2 (git manager)\nCreated: {DateTime.Now}\n");
                    AppendOutput($"File created: {fileName}");
                }

                // Add file to git
                ExecuteGitCommand($"add \"{fileName}\"", repoPath, $"File '{fileName}' added to staging");
            }
            catch (Exception ex)
            {
                AppendOutput($"Error adding file: {ex.Message}");
            }
        }

        private void btnCommit_Click(object sender, EventArgs e)
        {
            string repoPath = txtRepoPath.Text;
            string commitMessage = GetCommitMessageWithDateTime();

            if (string.IsNullOrEmpty(repoPath) || !Directory.Exists(Path.Combine(repoPath, ".git")))
            {
                MessageBox.Show("Please select a valid Git repository", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(commitMessage) || commitMessage == "Auto commit")
            {
                MessageBox.Show("Please enter commit message", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Add all selected files if any are selected
            if (lstFiles.SelectedItems.Count > 0)
            {
                AppendOutput($"Adding {lstFiles.SelectedItems.Count} selected file(s) to commit...");

                foreach (var item in lstFiles.SelectedItems)
                {
                    string file = item.ToString();
                    ExecuteGitCommand($"add \"{file}\"", repoPath, $"File '{file}' added to staging", false);
                }
            }

            ExecuteGitCommand($"commit -m \"{commitMessage}\"", repoPath, "Changes committed successfully");
        }

        private void btnPush_Click(object sender, EventArgs e)
        {
            string repoPath = txtRepoPath.Text;
            string token = GetToken();

            if (string.IsNullOrEmpty(repoPath) || !Directory.Exists(Path.Combine(repoPath, ".git")))
            {
                MessageBox.Show("Please select a valid Git repository", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(token))
            {
                var result = MessageBox.Show("No token provided. Push without authentication?", "Warning",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result != DialogResult.Yes)
                    return;
            }

            ExecuteGitCommand("push", repoPath, "Changes pushed successfully");
        }

        private void btnPull_Click(object sender, EventArgs e)
        {
            string repoPath = txtRepoPath.Text;
            string token = GetToken();

            if (string.IsNullOrEmpty(repoPath) || !Directory.Exists(Path.Combine(repoPath, ".git")))
            {
                MessageBox.Show("Please select a valid Git repository", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(token))
            {
                var result = MessageBox.Show("No token provided. Pull without authentication?", "Warning",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result != DialogResult.Yes)
                    return;
            }

            ExecuteGitCommand("pull", repoPath, "Changes pulled successfully");
        }

        private void chkSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            for (int i = 0; i < lstFiles.Items.Count; i++)
            {
                lstFiles.SetSelected(i, chkSelectAll.Checked);
            }
            UpdateSelectedCount();
        }

        private void ExecuteGitCommand(string command, string workingDirectory, string successMessage, bool refreshFiles = true)
        {
            if (worker.IsBusy)
            {
                MessageBox.Show("Another operation is in progress", "Busy", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Для команд, связанных с ветками, принудительно обновляем список веток
            bool isBranchCommand = command.StartsWith("checkout") ||
                                  command.StartsWith("branch") ||
                                  command.StartsWith("merge") ||
                                  command.StartsWith("push") && command.Contains("origin"); // Добавляем push команды

            worker.RunWorkerAsync(new GitCommand
            {
                Command = command,
                WorkingDirectory = workingDirectory,
                SuccessMessage = successMessage,
                RefreshFiles = refreshFiles || isBranchCommand // Всегда обновляем файлы для branch команд
            });
        }

        //private void Worker_DoWork(object sender, DoWorkEventArgs e)
        //{
        //    GitCommand gitCommand = e.Argument as GitCommand;

        //    try
        //    {
        //        ProcessStartInfo startInfo = new ProcessStartInfo
        //        {
        //            FileName = "git",
        //            Arguments = gitCommand.Command,
        //            WorkingDirectory = gitCommand.WorkingDirectory,
        //            UseShellExecute = false,
        //            RedirectStandardOutput = true,
        //            RedirectStandardError = true,
        //            CreateNoWindow = true
        //        };

        //        using (Process process = new Process())
        //        {
        //            process.StartInfo = startInfo;
        //            process.OutputDataReceived += (s, args) =>
        //            {
        //                if (!string.IsNullOrEmpty(args.Data))
        //                {
        //                    worker.ReportProgress(0, args.Data);
        //                }
        //            };
        //            process.ErrorDataReceived += (s, args) =>
        //            {
        //                if (!string.IsNullOrEmpty(args.Data))
        //                {
        //                    worker.ReportProgress(0, $"ERROR: {args.Data}");
        //                }
        //            };

        //            AppendOutput($"Executing: git {gitCommand.Command}");
        //            process.Start();
        //            process.BeginOutputReadLine();
        //            process.BeginErrorReadLine();
        //            process.WaitForExit();

        //            e.Result = new GitCommandResult
        //            {
        //                Success = process.ExitCode == 0,
        //                Message = gitCommand.SuccessMessage,
        //                RefreshFiles = gitCommand.RefreshFiles
        //            };
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        e.Result = new GitCommandResult
        //        {
        //            Success = false,
        //            Message = $"Error executing command: {ex.Message}",
        //            RefreshFiles = gitCommand.RefreshFiles
        //        };
        //    }
        //}

        private void PerformSyncOperation(GitCommand gitCommand, DoWorkEventArgs e)
        {
            try
            {
                string repoPath = gitCommand.WorkingDirectory;
                List<string> operations = new List<string>();

                // Проверяем, есть ли изменения для коммита
                string statusOutput = ExecuteGitCommandWithOutput("status --porcelain", repoPath);

                if (!string.IsNullOrEmpty(statusOutput))
                {
                    worker.ReportProgress(0, "Found changes to commit...");

                    // Добавляем все изменения
                    ExecuteGitCommandWithOutput("add .", repoPath);
                    worker.ReportProgress(0, "All changes staged");

                    // Создаем коммит
                    string commitMessage = $"Auto-sync: {DateTime.Now:yyyy-MM-dd HH:mm:ss}";
                    string commitResult = ExecuteGitCommandWithOutput($"commit -m \"{commitMessage}\"", repoPath);

                    if (commitResult.Contains("nothing to commit"))
                    {
                        worker.ReportProgress(0, "No changes to commit");
                    }
                    else
                    {
                        worker.ReportProgress(0, "Changes committed");
                        operations.Add("committed");
                    }
                }

                // Пушим изменения, если были коммиты
                worker.ReportProgress(0, "⬆️ Pushing changes to remote...");
                string pushResult = ExecuteGitCommandWithOutput("push", repoPath);

                if (!pushResult.Contains("Everything up-to-date"))
                {
                    worker.ReportProgress(0, "Changes pushed to remote");
                    operations.Add("pushed");
                }
                else
                {
                    worker.ReportProgress(0, "Already up-to-date with remote");
                }

                // Обновляем локальные файлы
                worker.ReportProgress(0, "Refreshing local file list...");

                e.Result = new GitCommandResult
                {
                    Success = true,
                    Message = $"Synchronization complete. Operations: {(operations.Count > 0 ? string.Join(", ", operations) : "none")}",
                    RefreshFiles = true
                };
            }
            catch (Exception ex)
            {
                e.Result = new GitCommandResult
                {
                    Success = false,
                    Message = $"Sync operation failed: {ex.Message}",
                    RefreshFiles = false
                };
            }
        }

        private string ExecuteGitCommandWithOutput(string command, string workingDirectory)
        {
            try
            {
                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = "git",
                    Arguments = command,
                    WorkingDirectory = workingDirectory,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };

                using (Process process = new Process())
                {
                    process.StartInfo = startInfo;
                    process.Start();

                    string output = process.StandardOutput.ReadToEnd();
                    string error = process.StandardError.ReadToEnd();
                    process.WaitForExit();

                    if (!string.IsNullOrEmpty(error) && process.ExitCode != 0)
                    {
                        return $"ERROR: {error}";
                    }

                    return output + error;
                }
            }
            catch (Exception ex)
            {
                return $"ERROR: {ex.Message}";
            }
        }

        private void Worker_DoWork(object sender, DoWorkEventArgs e)
        {
            GitCommand gitCommand = e.Argument as GitCommand;

            // Специальная обработка для операции синхронизации
            if (gitCommand.Command == "sync_operation")
            {
                PerformSyncOperation(gitCommand, e);
                return;
            }

            // Остальной существующий код для обычных git команд...
            try
            {
                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = "git",
                    Arguments = gitCommand.Command,
                    WorkingDirectory = gitCommand.WorkingDirectory,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };

                using (Process process = new Process())
                {
                    process.StartInfo = startInfo;
                    process.OutputDataReceived += (s, args) =>
                    {
                        if (!string.IsNullOrEmpty(args.Data))
                        {
                            worker.ReportProgress(0, args.Data);
                        }
                    };
                    process.ErrorDataReceived += (s, args) =>
                    {
                        if (!string.IsNullOrEmpty(args.Data))
                        {
                            worker.ReportProgress(0, $"ERROR: {args.Data}");
                        }
                    };

                    AppendOutput($"Executing: git {gitCommand.Command}");
                    process.Start();
                    process.BeginOutputReadLine();
                    process.BeginErrorReadLine();
                    process.WaitForExit();

                    e.Result = new GitCommandResult
                    {
                        Success = process.ExitCode == 0,
                        Message = gitCommand.SuccessMessage,
                        RefreshFiles = gitCommand.RefreshFiles
                    };
                }
            }
            catch (Exception ex)
            {
                e.Result = new GitCommandResult
                {
                    Success = false,
                    Message = $"Error executing command: {ex.Message}",
                    RefreshFiles = gitCommand.RefreshFiles
                };
            }
        }

        //private void Worker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        //{
        //    if (e.Error != null)
        //    {
        //        AppendOutput($"Error: {e.Error.Message}");
        //    }
        //    else if (e.Result is GitCommandResult result)
        //    {
        //        if (result.Success)
        //        {
        //            AppendOutput($"✓ {result.Message}");
        //            if (result.RefreshFiles)
        //            {
        //                RefreshFileList();
        //                // Добавляем обновление списка веток при успешном выполнении git команд
        //                RefreshBranchesList();
        //            }
        //        }
        //        else
        //        {
        //            AppendOutput($"✗ {result.Message}");
        //        }
        //    }
        //}

        private void Worker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (e.Error != null)
            {
                AppendOutput($"Error: {e.Error.Message}");
            }
            else if (e.Result is GitCommandResult result)
            {
                if (result.Success)
                {
                    AppendOutput($"✅ {result.Message}");
                    if (result.RefreshFiles)
                    {
                        RefreshFileList();
                        RefreshBranchesList();
                    }
                }
                else
                {
                    AppendOutput($"{result.Message}");
                }
            }
        }

        //private void AppendOutput(string text)
        //{
        //    if (txtOutput.InvokeRequired)
        //    {
        //        txtOutput.Invoke(new Action<string>(AppendOutput), text);
        //    }
        //    else
        //    {
        //        txtOutput.AppendText($"{DateTime.Now:HH:mm:ss} - {text}\n");
        //        txtOutput.ScrollToCaret();
        //    }
        //}

        // color
        private void AppendOutput(string text, Color color)
        {
            if (txtOutput.InvokeRequired)
            {
                txtOutput.Invoke(new Action<string, Color>(AppendOutput), text, color);
            }
            else
            {
                // Сохраняем текущую позицию выделения
                int start = txtOutput.TextLength;

                // Добавляем текст
                txtOutput.AppendText($"{DateTime.Now:HH:mm:ss} - {text}\n");

                // Применяем цвет к добавленному тексту
                int end = txtOutput.TextLength;
                txtOutput.Select(start, end - start);
                txtOutput.SelectionColor = color;
                txtOutput.SelectionLength = 0; // Сбрасываем выделение

                txtOutput.ScrollToCaret();
            }
        }

        // Перегрузка метода для обратной совместимости
        private void AppendOutput(string text)
        {
            AppendOutput(text, GetMessageColor(text));
        }

        private Color GetMessageColor(string message)
        {
            if (string.IsNullOrEmpty(message))
                return Color.LightGray;

            string lowerMessage = message.ToLower();

            // Успешные операции - зеленый
            if (lowerMessage.Contains("✓") || lowerMessage.Contains("✅") ||
                lowerMessage.Contains("success") || lowerMessage.Contains("complete") ||
                lowerMessage.Contains("loaded") || lowerMessage.Contains("saved") ||
                lowerMessage.Contains("created") || lowerMessage.Contains("added") ||
                lowerMessage.Contains("pushed") || lowerMessage.Contains("pulled") ||
                lowerMessage.Contains("committed") || lowerMessage.Contains("cloned"))
                return Color.LightGreen;

            // Ошибки - красный
            if (lowerMessage.Contains("✗") || lowerMessage.Contains("❌") ||
                lowerMessage.Contains("error") || lowerMessage.Contains("failed") ||
                lowerMessage.Contains("exception") || lowerMessage.Contains("invalid") ||
                lowerMessage.Contains("not found") || lowerMessage.Contains("cannot"))
                return Color.LightCoral;

            // Предупреждения - оранжевый
            if (lowerMessage.Contains("⚠️") || lowerMessage.Contains("warning") ||
                lowerMessage.Contains("already exists") || lowerMessage.Contains("cancelled"))
                return Color.Orange;

            // Информационные сообщения - голубой
            if (lowerMessage.Contains("🔍") || lowerMessage.Contains("📍") ||
                lowerMessage.Contains("📝") || lowerMessage.Contains("📁") ||
                lowerMessage.Contains("🔄") || lowerMessage.Contains("⬆️") ||
                lowerMessage.Contains("⬇️") || lowerMessage.Contains("🔐") ||
                lowerMessage.Contains("info:") || lowerMessage.Contains("found") ||
                lowerMessage.Contains("executing:") || lowerMessage.Contains("git"))
                return Color.LightBlue;

            // Git команды - фиолетовый
            if (lowerMessage.StartsWith("executing: git") || lowerMessage.Contains("git "))
                return Color.Violet;

            // В процессе выполнения - желтый
            if (lowerMessage.Contains("🔄") || lowerMessage.Contains("processing") ||
                lowerMessage.Contains("starting") || lowerMessage.Contains("checking"))
                return Color.Yellow;

            // По умолчанию - светло-серый
            return Color.LightGray;
        }

        private void AppendOutputWithHighlight(string text)
        {
            if (txtOutput.InvokeRequired)
            {
                txtOutput.Invoke(new Action<string>(AppendOutputWithHighlight), text);
                return;
            }

            int start = txtOutput.TextLength;
            txtOutput.AppendText($"{DateTime.Now:HH:mm:ss} - ");

            // Разбиваем текст на части и подсвечиваем ключевые слова
            string[] words = text.Split(' ');
            foreach (string word in words)
            {
                Color wordColor = GetWordColor(word);
                int wordStart = txtOutput.TextLength;

                txtOutput.AppendText(word + " ");

                int wordEnd = txtOutput.TextLength;
                txtOutput.Select(wordStart, wordEnd - wordStart - 1);
                txtOutput.SelectionColor = wordColor;
            }

            txtOutput.AppendText("\n");
            txtOutput.Select(txtOutput.TextLength, 0);
            txtOutput.SelectionColor = Color.LightGray; // Сбрасываем цвет

            txtOutput.ScrollToCaret();
        }

        private Color GetWordColor(string word)
        {
            if (string.IsNullOrEmpty(word))
                return Color.LightGray;

            string lowerWord = word.ToLower();

            // Ключевые слова Git
            if (lowerWord == "git" || lowerWord == "commit" || lowerWord == "push" ||
                lowerWord == "pull" || lowerWord == "clone" || lowerWord == "branch" ||
                lowerWord == "merge" || lowerWord == "fetch" || lowerWord == "status")
                return Color.Violet;

            // Имена файлов и путей
            if (word.Contains(".git") || word.Contains("/") || word.Contains("\\") ||
                word.Contains(".cs") || word.Contains(".txt") || word.Contains(".json"))
                return Color.LightBlue;

            // Числа
            if (int.TryParse(word, out _))
                return Color.Yellow;

            // URL
            if (word.StartsWith("http") || word.Contains("github.com") || word.Contains("gitlab.com"))
                return Color.Cyan;

            return Color.LightGray;
        }
        // end color

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            SaveSettings();
            SaveRepositoriesHistory();
            base.OnFormClosing(e);
        }

        private void lblSelectedCount_Click(object sender, EventArgs e)
        {
            // Обработчик клика по метке количества выбранных файлов
        }

        // Методы для контекстного меню файлов
        private void lstFiles_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                int index = lstFiles.IndexFromPoint(e.Location);
                if (index != ListBox.NoMatches)
                {
                    lstFiles.SelectedIndex = index;
                }
            }
        }

        private void menuOpenWithDefault_Click(object sender, EventArgs e)
        {
            if (lstFiles.SelectedItem != null)
            {
                string fileName = lstFiles.SelectedItem.ToString();

                // Пропускаем папки
                if (fileName.StartsWith("[") && fileName.EndsWith("]"))
                    return;

                string filePath = GetFullPath(fileName);

                if (File.Exists(filePath))
                {
                    try
                    {
                        Process.Start(new ProcessStartInfo
                        {
                            FileName = filePath,
                            UseShellExecute = true
                        });
                        AppendOutput($"Файл открыт в редакторе по умолчанию: {fileName}");
                    }
                    catch (Exception ex)
                    {
                        AppendOutput($"Ошибка при открытии файла: {ex.Message}");
                    }
                }
                else
                {
                    AppendOutput($"Файл не найден: {filePath}");
                }
            }
        }

        private void menuOpenInEditor_Click(object sender, EventArgs e)
        {
            if (lstFiles.SelectedItem != null)
            {
                string fileName = lstFiles.SelectedItem.ToString();

                // Пропускаем папки
                if (fileName.StartsWith("[") && fileName.EndsWith("]"))
                    return;

                string filePath = GetFullPath(fileName);

                if (File.Exists(filePath))
                {
                    try
                    {
                        Process.Start("notepad.exe", filePath);
                        AppendOutput($"Файл открыт в блокноте: {fileName}");
                    }
                    catch (Exception ex)
                    {
                        AppendOutput($"Ошибка при открытии файла в блокноте: {ex.Message}");
                    }
                }
                else
                {
                    AppendOutput($"Файл не найден: {filePath}");
                }
            }
        }

        private void menuCopyFilePath_Click(object sender, EventArgs e)
        {
            if (lstFiles.SelectedItem != null)
            {
                string fileName = lstFiles.SelectedItem.ToString();

                // Пропускаем папки
                if (fileName.StartsWith("[") && fileName.EndsWith("]"))
                    return;

                string filePath = GetFullPath(fileName);
                Clipboard.SetText(filePath);
                AppendOutput($"Путь скопирован в буфер обмена: {filePath}");
            }
        }

        private void btnAddSelectedFiles_Click(object sender, EventArgs e)
        {
            string repoPath = txtRepoPath.Text;

            if (string.IsNullOrEmpty(repoPath) || !Directory.Exists(Path.Combine(repoPath, ".git")))
            {
                MessageBox.Show("Please select a valid Git repository", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (lstFiles.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select file(s) or folder(s) to add to Git", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // Получаем полный путь к текущей директории
                string currentFullPath = string.IsNullOrEmpty(currentRelativePath)
                    ? repoPath
                    : Path.Combine(repoPath, currentRelativePath);

                List<string> itemsToAdd = new List<string>();

                foreach (var selectedItem in lstFiles.SelectedItems)
                {
                    string itemName = selectedItem.ToString();
                    string fullPath = Path.Combine(currentFullPath, itemName);

                    // Проверяем, является ли элемент папкой (в квадратных скобках)
                    bool isFolder = itemName.StartsWith("[") && itemName.EndsWith("]");

                    if (isFolder)
                    {
                        // Извлекаем имя папки из квадратных скобок
                        string folderName = itemName.Trim('[', ']');

                        // Пропускаем специальный элемент ".."
                        if (folderName == "..")
                            continue;

                        // Проверяем существование папки
                        string folderFullPath = Path.Combine(currentFullPath, folderName);
                        if (Directory.Exists(folderFullPath))
                        {
                            // Для папок используем рекурсивное добавление
                            itemsToAdd.Add(folderName);
                            AppendOutput($"Folder added to staging: {folderName}");
                        }
                    }
                    else
                    {
                        // Это файл
                        if (File.Exists(fullPath))
                        {
                            itemsToAdd.Add(itemName);
                            AppendOutput($"File added to staging: {itemName}");
                        }
                    }
                }

                if (itemsToAdd.Count == 0)
                {
                    MessageBox.Show("No valid files or folders selected", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Формируем команду 'git add' для всех элементов
                // Для папок git автоматически добавляет содержимое рекурсивно
                string arguments = string.Join(" ", itemsToAdd.Select(f => $"\"{f}\"").ToArray());
                ExecuteGitCommand($"add {arguments}", currentFullPath, $"{itemsToAdd.Count} item(s) added to staging area.");
            }
            catch (Exception ex)
            {
                AppendOutput($"Error adding selected items to Git: {ex.Message}");
            }
        }

        //private void InitializeNavigationControls()
        //{
        //    var btnRoot = new Button();
        //    btnRoot.Text = "Root";
        //    btnRoot.BackColor = Color.FromArgb(70, 70, 70);
        //    btnRoot.FlatStyle = FlatStyle.Flat;
        //    btnRoot.ForeColor = Color.LightGray;
        //    btnRoot.Size = new Size(60, 23);
        //    btnRoot.Location = new Point(750, 40); // Настройте расположение
        //    btnRoot.Click += (s, e) =>
        //    {
        //        SetCurrentRelativePath("");
        //        RefreshFileList();
        //    };
        //    this.Controls.Add(btnRoot);
        //}


        private void menuDeleteFile_Click(object sender, EventArgs e)
        {
            // Используем обновленный метод удаления файлов
            btnDeleteFile_Click(sender, e);
        }

        private void btnOpenUrl_Click(object sender, EventArgs e)
        {
            string repoUrl = GetRepoUrl();

            if (string.IsNullOrEmpty(repoUrl) || repoUrl == REPO_URL_PLACEHOLDER)
            {
                MessageBox.Show("Please enter a valid repository URL", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // Добавляем https:// если отсутствует
                string url = repoUrl;
                if (!url.StartsWith("http://") && !url.StartsWith("https://"))
                {
                    url = "https://" + url;
                }

                // Проверяем, что это валидный URL
                if (Uri.IsWellFormedUriString(url, UriKind.Absolute))
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = url,
                        UseShellExecute = true
                    });
                    AppendOutput($"Opened URL: {url}");
                }
                else
                {
                    MessageBox.Show("Invalid URL format", "Error",
                                   MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                AppendOutput($"Error opening URL: {ex.Message}");
                MessageBox.Show($"Error opening URL: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // version
        private void DisplayVersion()
        {
            try
            {
                Version version = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;
                string versionString = $"v{version.Major}.{version.Minor}.{version.Build}";

                lblVersion.Text = versionString;
            }
            catch (Exception ex)
            {
                AppendOutput($"Error getting version: {ex.Message}");
            }
        }

        private void btnQuickCommitPush_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtRepoPath.Text)) return;

            // Add all changes
            ExecuteGitCommand("add .", txtRepoPath.Text, "All changes staged", false);

            // Commit with auto message
            string commitMessage = GetCommitMessageWithDateTime();
            ExecuteGitCommand($"commit -m \"{commitMessage}\"", txtRepoPath.Text, "Changes committed", false);

            // Push
            ExecuteGitCommand("push", txtRepoPath.Text, "Changes pushed");
        }

        private void btnFetch_Click(object sender, EventArgs e)
        {
            ExecuteGitCommand("fetch --all", txtRepoPath.Text, "Fetched all remotes");
        }

        private void btnStatus_Click(object sender, EventArgs e)
        {
            ExecuteGitCommand("status", txtRepoPath.Text, "Status updated", false);
        }

        private void btnSyncRepository_Click(object sender, EventArgs e)
        {
            string repoPath = txtRepoPath.Text;

            if (string.IsNullOrEmpty(repoPath) || !Directory.Exists(Path.Combine(repoPath, ".git")))
            {
                MessageBox.Show("Please select a valid Git repository.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                AppendOutput("Starting repository synchronization...");

                // Шаг 1: Получаем статус репозитория
                AppendOutput("Checking repository status...");
                ExecuteGitCommand("status", repoPath, "Status checked", false);

                // Шаг 2: Получаем последние изменения с удаленного репозитория
                AppendOutput("⬇Fetching latest changes from remote...");
                ExecuteGitCommand("fetch --all", repoPath, "Fetched all remotes", false);

                // Шаг 3: Пуллим изменения в текущую ветку
                AppendOutput("Pulling changes into current branch...");
                ExecuteGitCommand("pull", repoPath, "Changes pulled successfully", false);

                // Шаг 4: Добавляем все изменения в staging area
                AppendOutput("Staging all changes...");
                ExecuteGitCommand("add .", repoPath, "All changes staged", false);

                // Шаг 5: Проверяем, есть ли что коммитить
                AppendOutput("Checking for changes to commit...");

                // Используем фоновый worker для полной синхронизации
                worker.RunWorkerAsync(new GitCommand
                {
                    Command = "sync_operation",
                    WorkingDirectory = repoPath,
                    SuccessMessage = "Repository synchronized successfully",
                    RefreshFiles = true
                });

            }
            catch (Exception ex)
            {
                AppendOutput($"Error during synchronization: {ex.Message}");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        // Добавляем обработчик для кнопки "Add Current to History"
        private void btnAddCurrentToHistory_Click(object sender, EventArgs e)
        {
            string repoPath = txtRepoPath.Text;
            string repoUrl = GetRepoUrl();

            if (string.IsNullOrEmpty(repoPath) || !Directory.Exists(Path.Combine(repoPath, ".git")))
            {
                MessageBox.Show("Please select a valid Git repository", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string repoName = Path.GetFileName(repoPath);
            if (string.IsNullOrEmpty(repoName))
                repoName = "Unknown Repository";

            AddToRepositoryHistory(repoName, repoUrl, repoPath);
        }

        // Добавляем обработчик для удаления выбранного репозитория из истории
        private void btnRemoveFromHistory_Click(object sender, EventArgs e)
        {
            if (cmbRepositoriesHistory.SelectedIndex >= 0 && cmbRepositoriesHistory.SelectedIndex < repositoryHistory.Count)
            {
                var selectedRepo = repositoryHistory[cmbRepositoriesHistory.SelectedIndex];

                var result = MessageBox.Show($"Remove '{selectedRepo.Name}' from history?",
                    "Confirm Remove", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    repositoryHistory.RemoveAt(cmbRepositoriesHistory.SelectedIndex);
                    SaveRepositoriesHistory();
                    UpdateRepositoriesComboBox();
                    AppendOutput($"Removed '{selectedRepo.Name}' from history");
                }
            }
            else
            {
                MessageBox.Show("Please select a repository from history to remove", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnOpenCurrentFolder_Click(object sender, EventArgs e)
        {
            string currentFolderPath = txtRepoPath.Text;

            if (!string.IsNullOrEmpty(currentRelativePath))
            {
                currentFolderPath = Path.Combine(currentFolderPath, currentRelativePath);
            }

            if (Directory.Exists(currentFolderPath))
            {
                try
                {
                    Process.Start("explorer.exe", $"\"{currentFolderPath}\"");
                    AppendOutput($"Текущая папка открыта в проводнике: {currentFolderPath}");
                }
                catch (Exception ex)
                {
                    AppendOutput($"Ошибка при открытии папки в проводнике: {ex.Message}");
                }
            }
            else
            {
                AppendOutput($"Папка не найдена: {currentFolderPath}");
            }
        }

        private void chkShowToken_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTokenVisibility();
            SaveSettings();
        }

        private void UpdateTokenVisibility()
        {
            if (chkShowToken.Checked)
            {
                // Показываем символы
                txtToken.PasswordChar = '\0';
            }
            else
            {
                // Скрываем символы (только если это не placeholder)
                if (txtToken.Text != TOKEN_PLACEHOLDER)
                {
                    txtToken.PasswordChar = '*';
                }
            }
        }

        private void InitializeCommitMessageContextMenu()
        {
            var contextMenu = new ContextMenuStrip();

            // Используем темный рендерер для этого меню
            contextMenu.Renderer = new DarkToolStripRenderer();

            // Добавляем шаблоны в контекстное меню
            foreach (var template in commitTemplates)
            {
                var menuItem = new ToolStripMenuItem($"{template.Key} ({template.Value})");
                menuItem.Tag = template.Value;
                menuItem.ForeColor = Color.White; // Белый текст
                menuItem.BackColor = Color.FromArgb(51, 51, 51); // Темный фон
                menuItem.Click += (s, e) =>
                {
                    ApplyTemplateToCommitMessage(template.Value);
                };
                contextMenu.Items.Add(menuItem);
            }

            contextMenu.Items.Add(new ToolStripSeparator());

            // Добавляем опцию очистки
            var clearItem = new ToolStripMenuItem("Clear");
            clearItem.ForeColor = Color.White;
            clearItem.BackColor = Color.FromArgb(51, 51, 51);
            clearItem.Click += (s, e) => txtCommitMessage.Clear();
            contextMenu.Items.Add(clearItem);

            // Настраиваем внешний вид самого контекстного меню
            contextMenu.BackColor = Color.FromArgb(51, 51, 51);
            contextMenu.ForeColor = Color.White;

            txtCommitMessage.ContextMenuStrip = contextMenu;
        }

        private void ApplyTemplateToCommitMessage(string template)
        {
            if (string.IsNullOrEmpty(txtCommitMessage.Text) ||
                txtCommitMessage.Text == "Auto commit")
            {
                txtCommitMessage.Text = template;
            }
            else
            {
                // Удаляем существующие префиксы шаблонов
                string currentText = txtCommitMessage.Text;
                foreach (var existingTemplate in commitTemplates.Values)
                {
                    if (currentText.StartsWith(existingTemplate))
                    {
                        currentText = currentText.Substring(existingTemplate.Length);
                        break;
                    }
                }
                txtCommitMessage.Text = template + currentText.TrimStart();
            }

            txtCommitMessage.SelectionStart = template.Length;
            txtCommitMessage.Focus();
        }
        // end 1810 Меню combobox

        private void InitializeToolTips()
        {
            ToolTip toolTip = new ToolTip();

            // Подсказки для шаблонов коммитов (оставляем, но убираем ссылку на cmbCommitTemplates)
            toolTip.SetToolTip(txtCommitMessage,
                "Commit message with optional template prefix");
        }

        // Метод для получения пути к папке gitrepos
        private string GetDefaultReposPath()
        {
            string documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            return Path.Combine(documentsPath, DEFAULT_REPOS_FOLDER);
        }

        // Метод для проверки и создания папки
        private void EnsureDefaultReposFolder()
        {
            string reposPath = GetDefaultReposPath();
            if (!Directory.Exists(reposPath))
            {
                Directory.CreateDirectory(reposPath);
                AppendOutput($"Created default repos folder: {reposPath}");
            }
        }

        private bool IsValidGitUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return false;

            try
            {
                // Нормализуем URL для проверки
                string normalizedUrl = NormalizeGitUrl(url);

                // Проверяем различные форматы Git URL
                if (normalizedUrl.StartsWith("https://") || normalizedUrl.StartsWith("http://"))
                {
                    Uri uri = new Uri(normalizedUrl);

                    // Более универсальная проверка - любой URL с .git в конце или содержащий /git/ в пути
                    return normalizedUrl.EndsWith(".git") ||
                           uri.AbsolutePath.Contains("/git/") ||
                           uri.AbsolutePath.Contains(".git");
                }
                else if (url.StartsWith("git@"))
                {
                    // SSH формат: git@gitverse.ru:2222/savushkin/makegame.git
                    // Или: git@github.com:username/repo.git
                    return url.Contains(":") && (url.Contains(".git") || url.Contains("/"));
                }
                else if (url.StartsWith("ssh://"))
                {
                    // SSH формат с протоколом
                    return url.Contains(".git") || url.Contains("/");
                }
                else if (url.EndsWith(".git"))
                {
                    // Простая проверка для .git окончания
                    return true;
                }

                // Дополнительная проверка для URL без .git в конце
                if (Uri.IsWellFormedUriString(url, UriKind.Absolute) ||
                    Uri.IsWellFormedUriString("https://" + url, UriKind.Absolute))
                {
                    return true;
                }
            }
            catch
            {
                return false;
            }

            return false;
        }

        private string NormalizeGitUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return url;

            // Убираем пробелы
            url = url.Trim();

            // Если это SSH URL, преобразуем в HTTPS для единообразия
            if (url.StartsWith("git@"))
            {
                try
                {
                    // git@gitverse.ru:2222/savushkin/makegame.git -> https://gitverse.ru/savushkin/makegame.git
                    // git@github.com:username/repo.git -> https://github.com/username/repo.git

                    string withoutGit = url.Substring(4); // убираем "git@"
                    int colonIndex = withoutGit.IndexOf(':');
                    if (colonIndex > 0)
                    {
                        string host = withoutGit.Substring(0, colonIndex);
                        string path = withoutGit.Substring(colonIndex + 1);

                        // Обрабатываем случай с портом
                        if (host.Contains(':'))
                        {
                            // git@gitverse.ru:2222 -> https://gitverse.ru:2222
                            return $"https://{host}/{path}";
                        }
                        else
                        {
                            return $"https://{host}/{path}";
                        }
                    }
                }
                catch
                {
                    // В случае ошибки возвращаем оригинальный URL
                }
            }
            else if (url.StartsWith("ssh://"))
            {
                try
                {
                    // ssh://git@gitverse.ru:2222/savushkin/makegame.git -> https://gitverse.ru:2222/savushkin/makegame.git
                    Uri uri = new Uri(url);
                    string host = uri.Host;
                    if (!string.IsNullOrEmpty(uri.UserInfo))
                    {
                        host = uri.UserInfo + "@" + host;
                    }
                    if (uri.Port > 0 && uri.Port != 22 && uri.Port != 443)
                    {
                        host = host + ":" + uri.Port;
                    }
                    return $"https://{host}{uri.AbsolutePath}";
                }
                catch
                {
                    // В случае ошибки возвращаем оригинальный URL
                }
            }

            // Добавляем https:// если отсутствует и это не SSH URL
            if (!url.StartsWith("http://") &&
                !url.StartsWith("https://") &&
                !url.StartsWith("git@") &&
                !url.StartsWith("ssh://"))
            {
                // Проверяем, выглядит ли как домен
                if (url.Contains(".") && url.Contains("/"))
                {
                    url = "https://" + url;
                }
            }

            return url;
        }

        private string ExtractRepoNameFromUrl(string url)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(url))
                    return "repository";

                string repoName = "";
                string normalizedUrl = NormalizeGitUrl(url);

                if (normalizedUrl.StartsWith("https://") || normalizedUrl.StartsWith("http://"))
                {
                    Uri uri = new Uri(normalizedUrl);
                    string path = uri.AbsolutePath;

                    // Убираем начальный и конечный слеши
                    path = path.Trim('/');

                    // Берем последнюю часть пути
                    string[] pathParts = path.Split('/');
                    if (pathParts.Length > 0)
                    {
                        repoName = pathParts[pathParts.Length - 1];
                    }
                }
                else if (url.StartsWith("git@"))
                {
                    // Формат: git@gitverse.ru:2222/savushkin/makegame.git
                    string withoutGit = url.Substring(4);
                    int colonIndex = withoutGit.IndexOf(':');
                    if (colonIndex > 0)
                    {
                        string path = withoutGit.Substring(colonIndex + 1);
                        string[] pathParts = path.Split('/');
                        if (pathParts.Length > 0)
                        {
                            repoName = pathParts[pathParts.Length - 1];
                        }
                    }
                }

                // Убираем .git расширение если есть
                if (repoName.EndsWith(".git"))
                {
                    repoName = repoName.Substring(0, repoName.Length - 4);
                }

                // Если все еще пустое имя, используем fallback
                if (string.IsNullOrWhiteSpace(repoName))
                {
                    // Пробуем извлечь имя другим способом
                    int lastSlash = url.LastIndexOf('/');
                    if (lastSlash > 0)
                    {
                        string afterLastSlash = url.Substring(lastSlash + 1);
                        repoName = Path.GetFileNameWithoutExtension(afterLastSlash);
                    }
                    else
                    {
                        repoName = "repository";
                    }
                }

                // Заменим недопустимые символы в имени папки
                foreach (char invalidChar in Path.GetInvalidFileNameChars())
                {
                    repoName = repoName.Replace(invalidChar, '_');
                }

                return repoName.Trim();
            }
            catch (Exception ex)
            {
                AppendOutput($"Error extracting repo name from URL: {ex.Message}");
                return "repository";
            }
        }

        private void btnPasteAndClone_Click(object sender, EventArgs e)
        {
            try
            {
                // Получаем текст из буфера обмена
                string clipboardText = Clipboard.GetText();

                if (string.IsNullOrWhiteSpace(clipboardText))
                {
                    MessageBox.Show("Clipboard is empty or contains no text", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                AppendOutput($"🔍 Processing clipboard: {clipboardText}");

                // Проверяем валидность URL
                if (!IsValidGitUrl(clipboardText))
                {
                    MessageBox.Show("Clipboard does not contain a valid Git repository URL\n\n" +
                                  "Supported formats:\n" +
                                  "• https://github.com/username/repo.git\n" +
                                  "• git@github.com:username/repo.git\n" +
                                  "• ssh://git@host:port/username/repo.git",
                                  "Invalid URL",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Нормализуем URL
                string normalizedUrl = NormalizeGitUrl(clipboardText);

                // Извлекаем имя репозитория
                string repoName = ExtractRepoNameFromUrl(clipboardText);

                AppendOutput($"📝 Extracted repo name: '{repoName}'");

                // Создаем путь для клонирования
                EnsureDefaultReposFolder();
                string fullRepoPath = GetRepoClonePath(repoName);

                AppendOutput($"📍 Target path: {fullRepoPath}");

                // Проверяем, не существует ли уже папка
                if (Directory.Exists(fullRepoPath))
                {
                    var result = MessageBox.Show($"Repository '{repoName}' already exists.\n\n" +
                                               $"Path: {fullRepoPath}\n\n" +
                                               "Do you want to overwrite it?",
                                               "Repository Exists",
                                               MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result != DialogResult.Yes)
                    {
                        AppendOutput("Operation cancelled by user");
                        return;
                    }

                    // Пытаемся удалить существующую папку
                    try
                    {
                        AppendOutput("Removing existing directory...");
                        Directory.Delete(fullRepoPath, true);
                        AppendOutput($"✓ Removed existing directory: {fullRepoPath}");
                    }
                    catch (Exception ex)
                    {
                        AppendOutput($"Error removing existing directory: {ex.Message}");
                        MessageBox.Show($"Cannot remove existing directory: {ex.Message}",
                                       "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                // Обновляем поля формы
                txtRepoUrl.Text = normalizedUrl;
                txtRepoPath.Text = fullRepoPath;

                // Сохраняем настройки
                SaveSettings();

                // Добавляем в историю
                AddToRepositoryHistory(repoName, normalizedUrl, fullRepoPath);

                AppendOutput("✅ URL successfully processed and configured");
                AppendOutput("👉 Click 'Clone' button to start cloning repository");

                // Автоматически фокусируемся на кнопке Clone для удобства
                btnClone.Focus();

            }
            catch (Exception ex)
            {
                AppendOutput($"❌ Error processing clipboard content: {ex.Message}");
                MessageBox.Show($"Error processing clipboard: {ex.Message}",
                               "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        //2510
        private void InitializeBranchControls()
        {
            // Инициализация элементов управления для работы с ветками
            cmbBranches.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBranches.ForeColor = Color.LightGray;
            cmbBranches.BackColor = Color.FromArgb(51, 51, 51);

            txtNewBranchName.BackColor = Color.FromArgb(40, 40, 40);
            txtNewBranchName.ForeColor = Color.LightGray;
            txtNewBranchName.BorderStyle = BorderStyle.FixedSingle;
        }

        private void RefreshBranchesList()
        {
            try
            {
                string repoPath = txtRepoPath.Text;

                // Проверяем, что репозиторий существует и это git репозиторий
                if (string.IsNullOrEmpty(repoPath) || !Directory.Exists(repoPath) || !Directory.Exists(Path.Combine(repoPath, ".git")))
                {
                    cmbBranches.Items.Clear();
                    cmbBranches.Items.Add("No repository selected");
                    cmbBranches.SelectedIndex = 0;
                    return;
                }

                // Получаем список всех веток (локальных и удаленных)
                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = "git",
                    Arguments = "branch -a",
                    WorkingDirectory = repoPath,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true,
                    StandardOutputEncoding = Encoding.UTF8
                };

                using (Process process = new Process())
                {
                    process.StartInfo = startInfo;
                    process.Start();

                    string output = process.StandardOutput.ReadToEnd();
                    string error = process.StandardError.ReadToEnd();
                    process.WaitForExit();

                    if (process.ExitCode == 0 && !string.IsNullOrWhiteSpace(output))
                    {
                        cmbBranches.BeginUpdate();
                        cmbBranches.Items.Clear();

                        string[] branches = output.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
                        string currentBranch = "";

                        foreach (string branch in branches)
                        {
                            if (string.IsNullOrWhiteSpace(branch))
                                continue;

                            string branchName = branch.Trim();

                            // Определяем текущую ветку (помечена звездочкой)
                            if (branchName.StartsWith("*"))
                            {
                                branchName = branchName.Substring(1).Trim();
                                currentBranch = branchName;
                                cmbBranches.Items.Add($"{branchName} (current)");
                            }
                            else
                            {
                                // Обрабатываем удаленные ветки
                                if (branchName.StartsWith("remotes/"))
                                {
                                    branchName = branchName.Substring(8); // Убираем "remotes/"
                                                                          // Пропускаем HEAD указатель
                                    if (!branchName.EndsWith("/HEAD"))
                                    {
                                        cmbBranches.Items.Add(branchName);
                                    }
                                }
                                else
                                {
                                    // Локальные ветки
                                    cmbBranches.Items.Add(branchName);
                                }
                            }
                        }

                        // Устанавливаем текущую ветку как выбранную
                        if (!string.IsNullOrEmpty(currentBranch))
                        {
                            for (int i = 0; i < cmbBranches.Items.Count; i++)
                            {
                                if (cmbBranches.Items[i].ToString().Contains(currentBranch))
                                {
                                    cmbBranches.SelectedIndex = i;
                                    break;
                                }
                            }
                        }

                        cmbBranches.EndUpdate();

                        if (cmbBranches.Items.Count == 0)
                        {
                            cmbBranches.Items.Add("No branches found");
                            cmbBranches.SelectedIndex = 0;
                        }

                        AppendOutput($"Branches list refreshed. Found {cmbBranches.Items.Count} branches. Current: {currentBranch}");
                    }
                    else
                    {
                        cmbBranches.Items.Clear();
                        cmbBranches.Items.Add("Error loading branches");
                        cmbBranches.SelectedIndex = 0;

                        if (!string.IsNullOrEmpty(error))
                            AppendOutput($"Error refreshing branches: {error}");
                        else
                            AppendOutput("No branches found or repository is empty");
                    }
                }
            }
            catch (Exception ex)
            {
                AppendOutput($"Error refreshing branches list: {ex.Message}");
                cmbBranches.Items.Clear();
                cmbBranches.Items.Add("Error: " + ex.Message);
                cmbBranches.SelectedIndex = 0;
            }
        }

        private void btnCreateBranch_Click(object sender, EventArgs e)
        {
            string repoPath = txtRepoPath.Text;
            string newBranchName = txtNewBranchName.Text.Trim();

            if (string.IsNullOrEmpty(repoPath) || !Directory.Exists(Path.Combine(repoPath, ".git")))
            {
                MessageBox.Show("Please select a valid Git repository", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(newBranchName))
            {
                MessageBox.Show("Please enter branch name", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Проверяем валидность имени ветки
            if (!IsValidBranchName(newBranchName))
            {
                MessageBox.Show("Invalid branch name. Branch names cannot contain spaces or special characters.",
                               "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ExecuteGitCommand($"branch {newBranchName}", repoPath, $"Branch '{newBranchName}' created successfully");

            // Очищаем поле и обновляем список
            txtNewBranchName.Text = "";
            RefreshBranchesList();
        }

        private void btnDeleteBranch_Click(object sender, EventArgs e)
        {
            string repoPath = txtRepoPath.Text;

            if (string.IsNullOrEmpty(repoPath) || !Directory.Exists(Path.Combine(repoPath, ".git")))
            {
                MessageBox.Show("Please select a valid Git repository", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (cmbBranches.SelectedItem == null)
            {
                MessageBox.Show("Please select a branch to delete", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string selectedBranch = GetSelectedBranchName();
            if (string.IsNullOrEmpty(selectedBranch))
                return;

            // Не позволяем удалить текущую ветку
            if (selectedBranch.Contains("(current)"))
            {
                MessageBox.Show("Cannot delete current branch. Please switch to another branch first.",
                               "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var result = MessageBox.Show($"Are you sure you want to delete branch '{selectedBranch}'?",
                                        "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            // Для локальных веток используем -d, для удаленных - push с :refs/heads/
            if (selectedBranch.Contains("/")) // Удаленная ветка
            {
                string remoteBranch = selectedBranch;
                string[] parts = selectedBranch.Split('/');
                if (parts.Length >= 2)
                {
                    string remoteName = parts[0];
                    string branchName = string.Join("/", parts, 1, parts.Length - 1);

                    ExecuteGitCommand($"push {remoteName} --delete {branchName}", repoPath,
                                    $"Remote branch '{selectedBranch}' deleted successfully");
                }
            }
            else // Локальная ветка
            {
                ExecuteGitCommand($"branch -d {selectedBranch}", repoPath,
                                 $"Local branch '{selectedBranch}' deleted successfully");
            }

            RefreshBranchesList();
        }

        private void btnSwitchBranch_Click(object sender, EventArgs e)
        {
            string repoPath = txtRepoPath.Text;

            if (string.IsNullOrEmpty(repoPath) || !Directory.Exists(Path.Combine(repoPath, ".git")))
            {
                MessageBox.Show("Please select a valid Git repository", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (cmbBranches.SelectedItem == null)
            {
                MessageBox.Show("Please select a branch to switch to", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string selectedBranch = GetSelectedBranchName();
            if (string.IsNullOrEmpty(selectedBranch))
                return;

            // Не позволяем переключиться на текущую ветку
            if (selectedBranch.Contains("(current)"))
            {
                MessageBox.Show("This branch is already current", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Если это удаленная ветка, создаем локальную tracking branch
            if (selectedBranch.Contains("/") && !selectedBranch.Contains("(current)"))
            {
                string[] parts = selectedBranch.Split('/');
                if (parts.Length >= 2)
                {
                    string remoteName = parts[0];
                    string branchName = string.Join("/", parts, 1, parts.Length - 1);
                    string localBranchName = branchName;

                    // Проверяем, существует ли уже локальная ветка
                    ExecuteGitCommand($"checkout -b {localBranchName} {selectedBranch}", repoPath,
                                    $"Switched to branch '{localBranchName}' tracking '{selectedBranch}'", true);
                }
            }
            else
            {
                // Переключаемся на локальную ветку
                ExecuteGitCommand($"checkout {selectedBranch}", repoPath,
                                 $"Switched to branch '{selectedBranch}'", true);
            }

            // Обновляем список веток после переключения
            System.Threading.Thread.Sleep(500); // Небольшая задержка
            RefreshBranchesList();
        }

        private void btnMergeBranch_Click(object sender, EventArgs e)
        {
            string repoPath = txtRepoPath.Text;

            if (string.IsNullOrEmpty(repoPath) || !Directory.Exists(Path.Combine(repoPath, ".git")))
            {
                MessageBox.Show("Please select a valid Git repository", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (cmbBranches.SelectedItem == null)
            {
                MessageBox.Show("Please select a branch to merge", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string selectedBranch = GetSelectedBranchName();
            if (string.IsNullOrEmpty(selectedBranch) || selectedBranch.Contains("(current)"))
                return;

            var result = MessageBox.Show($"Merge branch '{selectedBranch}' into current branch?",
                                        "Confirm Merge", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            ExecuteGitCommand($"merge {selectedBranch}", repoPath,
                             $"Branch '{selectedBranch}' merged successfully");
        }

        private string GetSelectedBranchName()
        {
            if (cmbBranches.SelectedItem == null)
                return "";

            string branchName = cmbBranches.SelectedItem.ToString();

            // Убираем "(current)" из названия
            if (branchName.Contains("(current)"))
            {
                branchName = branchName.Replace("(current)", "").Trim();
            }

            return branchName;
        }

        private bool IsValidBranchName(string branchName)
        {
            // Простая проверка имени ветки
            if (string.IsNullOrWhiteSpace(branchName))
                return false;

            // Не может содержать пробелы и специальные символы (кроме - и _)
            foreach (char c in branchName)
            {
                if (!char.IsLetterOrDigit(c) && c != '-' && c != '_' && c != '/')
                    return false;
            }

            return true;
        }

        private void cmbBranches_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Можно добавить дополнительную логику при изменении выбора ветки
            if (cmbBranches.SelectedItem != null)
            {
                string branchName = GetSelectedBranchName();
                // Дополнительные действия при выборе ветки
            }
        }

        private void btnPushBranch_Click(object sender, EventArgs e)
        {
            string repoPath = txtRepoPath.Text;

            if (string.IsNullOrEmpty(repoPath) || !Directory.Exists(Path.Combine(repoPath, ".git")))
            {
                MessageBox.Show("Please select a valid Git repository", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (cmbBranches.SelectedItem == null)
            {
                MessageBox.Show("Please select a branch to push", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string selectedBranch = GetSelectedBranchName();
            if (string.IsNullOrEmpty(selectedBranch))
                return;

            // Если это текущая ветка, используем простой push
            if (selectedBranch.Contains("(current)"))
            {
                selectedBranch = selectedBranch.Replace("(current)", "").Trim();
                ExecuteGitCommand($"push origin {selectedBranch}", repoPath,
                                 $"Branch '{selectedBranch}' pushed to origin");
            }
            else
            {
                // Для других веток указываем явно
                ExecuteGitCommand($"push origin {selectedBranch}", repoPath,
                                 $"Branch '{selectedBranch}' pushed to origin");
            }
        }

        private void btnSetUpstream_Click(object sender, EventArgs e)
        {
            string repoPath = txtRepoPath.Text;

            if (string.IsNullOrEmpty(repoPath) || !Directory.Exists(Path.Combine(repoPath, ".git")))
            {
                MessageBox.Show("Please select a valid Git repository", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (cmbBranches.SelectedItem == null)
            {
                MessageBox.Show("Please select a branch", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string selectedBranch = GetSelectedBranchName();
            if (string.IsNullOrEmpty(selectedBranch) || selectedBranch.Contains("(current)"))
                return;

            // Устанавливаем upstream для ветки
            ExecuteGitCommand($"push --set-upstream origin {selectedBranch}", repoPath,
                             $"Upstream set for branch '{selectedBranch}'");
        }

        // архив ветки НАЧАЛО
        private void btnBackupBranch_Click(object sender, EventArgs e)
        {
            string repoPath = txtRepoPath.Text;

            if (string.IsNullOrEmpty(repoPath) || !Directory.Exists(Path.Combine(repoPath, ".git")))
            {
                MessageBox.Show("Please select a valid Git repository", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (cmbBranches.SelectedItem == null)
            {
                MessageBox.Show("Please select a branch to backup", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string selectedBranch = GetSelectedBranchName();
            if (string.IsNullOrEmpty(selectedBranch))
                return;

            // Создаем диалог для выбора места сохранения
            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                string safeBranchName = MakeValidFileName(selectedBranch);
                string defaultFileName = $"{safeBranchName}_backup_{DateTime.Now:yyyyMMdd_HHmmss}.zip";

                saveDialog.FileName = defaultFileName;
                saveDialog.Filter = "ZIP files (*.zip)|*.zip|All files (*.*)|*.*";
                saveDialog.Title = "Save branch backup as ZIP";
                saveDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    // Показываем индикатор выполнения
                    Cursor.Current = Cursors.WaitCursor;
                    btnBackupBranch.Enabled = false;

                    try
                    {
                        CreateBranchBackupSimple(repoPath, selectedBranch, saveDialog.FileName);
                    }
                    finally
                    {
                        Cursor.Current = Cursors.Default;
                        btnBackupBranch.Enabled = true;
                    }
                }
            }
        }

        private void CreateBranchBackupSimple(string repoPath, string branchName, string zipFilePath)
        {
            try
            {
                AppendOutput($"🔄 Creating backup of branch '{branchName}'...");

                // Используем git archive для создания архива
                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = "git",
                    Arguments = $"archive --format=zip -o \"{zipFilePath}\" {branchName}",
                    WorkingDirectory = repoPath,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true,
                    StandardOutputEncoding = Encoding.UTF8,
                    StandardErrorEncoding = Encoding.UTF8
                };

                using (Process process = new Process())
                {
                    process.StartInfo = startInfo;
                    process.Start();

                    string output = process.StandardOutput.ReadToEnd();
                    string error = process.StandardError.ReadToEnd();
                    process.WaitForExit();

                    if (process.ExitCode == 0)
                    {
                        // Успешное создание архива
                        ShowBackupSuccess(zipFilePath, branchName);
                        AppendOutput($"✅ Backup created successfully: {Path.GetFileName(zipFilePath)}");
                    }
                    else
                    {
                        // Обработка ошибок git archive
                        if (error.Contains("not a valid object"))
                        {
                            throw new Exception($"Branch '{branchName}' not found in repository");
                        }
                        else if (error.Contains("Not a git repository"))
                        {
                            throw new Exception("Selected folder is not a git repository");
                        }
                        else
                        {
                            throw new Exception($"Git archive failed: {error}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppendOutput($"❌ Error creating backup: {ex.Message}");

                // Удаляем частично созданный файл, если он существует
                if (File.Exists(zipFilePath))
                {
                    try { File.Delete(zipFilePath); } catch { }
                }

                MessageBox.Show($"Error creating backup: {ex.Message}", "Backup Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowBackupSuccess(string zipFilePath, string branchName)
        {
            try
            {
                FileInfo fileInfo = new FileInfo(zipFilePath);
                string sizeInfo = fileInfo.Length > 1024 * 1024
                    ? $"{(fileInfo.Length / (1024.0 * 1024.0)):0.00} MB"
                    : $"{(fileInfo.Length / 1024.0):0.00} KB";

                string message = $"Branch '{branchName}' backed up successfully!\n\n" +
                                $"File: {Path.GetFileName(zipFilePath)}\n" +
                                $"Location: {Path.GetDirectoryName(zipFilePath)}\n" +
                                $"Size: {sizeInfo}\n\n" +
                                $"Open containing folder?";

                var result = MessageBox.Show(message, "Backup Complete",
                                           MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        Process.Start("explorer.exe", $"/select,\"{zipFilePath}\"");
                    }
                    catch (Exception ex)
                    {
                        AppendOutput($"⚠️ Could not open folder: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                AppendOutput($"⚠️ Error showing backup info: {ex.Message}");
            }
        }

        private string MakeValidFileName(string name)
        {
            if (string.IsNullOrEmpty(name))
                return "unknown_branch";

            // Убираем "(current)" из названия если есть
            if (name.Contains("(current)"))
            {
                name = name.Replace("(current)", "").Trim();
            }

            // Заменяем недопустимые символы в имени файла
            string invalidChars = new string(Path.GetInvalidFileNameChars()) + new string(Path.GetInvalidPathChars());
            foreach (char c in invalidChars)
            {
                name = name.Replace(c, '_');
            }

            // Убираем множественные подчеркивания
            while (name.Contains("__"))
            {
                name = name.Replace("__", "_");
            }

            // Убираем подчеркивания в начале и конце
            name = name.Trim('_');

            // Если имя стало пустым, используем значение по умолчанию
            if (string.IsNullOrEmpty(name))
            {
                name = "branch";
            }

            return name;
        }
        // архив ветки КОНЕЦ

        // подстветка файлов
        private void InitializeFileListStyling()
        {
            lstFiles.DrawMode = DrawMode.OwnerDrawFixed;
            lstFiles.DrawItem += LstFiles_DrawItem;
        }

        private void LstFiles_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            e.DrawBackground();

            string itemText = lstFiles.Items[e.Index].ToString();
            Color textColor = GetFileColor(itemText);
            Brush textBrush = new SolidBrush(textColor);

            // Рисуем текст
            e.Graphics.DrawString(itemText, e.Font, textBrush, e.Bounds);

            e.DrawFocusRectangle();

            textBrush.Dispose();
        }

        private Color GetFileColor(string fileName)
        {
            // Папки - голубой
            if (fileName.StartsWith("[") && fileName.EndsWith("]"))
                return Color.LightBlue;

            // Получаем расширение файла
            string extension = Path.GetExtension(fileName).ToLower();

            // Программирование - зеленый
            if (extension == ".cs" || extension == ".java" || extension == ".cpp" ||
                extension == ".c" || extension == ".h" || extension == ".py" ||
                extension == ".js" || extension == ".ts" || extension == ".php" ||
                extension == ".rb")
                return Color.LightGreen;

            // Веб-разработка - оранжевый
            if (extension == ".html" || extension == ".htm" || extension == ".css" ||
                extension == ".scss" || extension == ".sass" || extension == ".less")
                return Color.Orange;

            // Конфигурационные файлы - желтый
            if (extension == ".json" || extension == ".xml" || extension == ".yaml" ||
                extension == ".yml" || extension == ".config" || extension == ".ini")
                return Color.Yellow;

            // Документы - белый
            if (extension == ".txt" || extension == ".md" || extension == ".doc" ||
                extension == ".docx" || extension == ".pdf")
                return Color.White;

            // Изображения - розовый
            if (extension == ".jpg" || extension == ".jpeg" || extension == ".png" ||
                extension == ".gif" || extension == ".bmp" || extension == ".svg")
                return Color.LightPink;

            // Архивы - фиолетовый
            if (extension == ".zip" || extension == ".rar" || extension == ".7z" ||
                extension == ".tar" || extension == ".gz")
                return Color.Violet;

            // Исполняемые файлы - красный
            if (extension == ".exe" || extension == ".bat" || extension == ".cmd" ||
                extension == ".sh")
                return Color.Red;

            // Системные файлы Git и macOS - светло-серый
            if (fileName == ".DS_Store" || fileName == ".gitattributes" || fileName == ".gitignore" ||
                fileName == ".gitmodules" || fileName == ".gitkeep")
                return Color.Gray;

            // Системные файлы Git и macOS - светло-серый
            if (fileName == ".txt" || fileName == ".doc" || fileName == ".docx" ||
                fileName == ".odt" || fileName == ".pdf")
                return Color.Bisque;

            // По умолчанию - светло-серый
            return Color.LightGray;
        }
        // конец подстветка файлов
    }

    public class GitCommand
    {
        public string Command { get; set; }
        public string WorkingDirectory { get; set; }
        public string SuccessMessage { get; set; }
        public bool RefreshFiles { get; set; } = true;
    }

    public class GitCommandResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public bool RefreshFiles { get; set; }
    }

    // Кастомный рендерер для темного меню
    public class DarkToolStripRenderer : ToolStripProfessionalRenderer
    {
        public DarkToolStripRenderer() : base(new DarkColorTable()) { }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            // Всегда белый текст, независимо от выбора
            e.TextColor = Color.White;
            base.OnRenderItemText(e);
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            if (e.Item.Selected)
            {
                // Темно-серый фон при наведении
                e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(80, 80, 80)),
                                       new Rectangle(Point.Empty, e.Item.Size));
            }
            else
            {
                base.OnRenderMenuItemBackground(e);
            }
        }
    }

    // Цветовая схема для темного меню
    public class DarkColorTable : ProfessionalColorTable
    {
        public override Color MenuItemSelected => Color.FromArgb(65, 65, 65);
        public override Color MenuItemBorder => Color.FromArgb(80, 80, 80);
        public override Color MenuBorder => Color.FromArgb(80, 80, 80);
        public override Color MenuItemPressedGradientBegin => Color.FromArgb(65, 65, 65);
        public override Color MenuItemPressedGradientEnd => Color.FromArgb(65, 65, 65);
        public override Color MenuItemSelectedGradientBegin => Color.FromArgb(80, 80, 80);
        public override Color MenuItemSelectedGradientEnd => Color.FromArgb(80, 80, 80);
        public override Color ImageMarginGradientBegin => Color.FromArgb(51, 51, 51);
        public override Color ImageMarginGradientEnd => Color.FromArgb(51, 51, 51);
        public override Color ImageMarginGradientMiddle => Color.FromArgb(51, 51, 51);
        public override Color ToolStripDropDownBackground => Color.FromArgb(51, 51, 51);
        public override Color SeparatorDark => Color.FromArgb(80, 80, 80);
        public override Color SeparatorLight => Color.FromArgb(80, 80, 80);
    }
}