using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using Microsoft.Win32;

namespace RebornDefender
{
    public partial class MainWindow : Window
    {
        private string scannerPath = "";
        public MainWindow() { InitializeComponent(); }

        private void ChooseEngine_Click(object sender, RoutedEventArgs e)
        {
            var d = new OpenFileDialog { Title = "Выбери clamscan.exe", Filter = "ClamAV scanner (clamscan.exe)|clamscan.exe|Executable files (*.exe)|*.exe" };
            if (d.ShowDialog() == true)
            {
                scannerPath = d.FileName;
                EngineText.Text = "Выбран движок: " + scannerPath;
                StatusText.Text = "Движок выбран. Нажми «Проверить движок».";
            }
        }

        private async void TestEngine_Click(object sender, RoutedEventArgs e)
        {
            if (!File.Exists(scannerPath)) { MessageBox.Show("Сначала выбери настоящий clamscan.exe из официальной установки ClamAV."); return; }
            StatusText.Text = "Проверяем запуск движка…";
            try
            {
                var result = await RunScanner("--version");
                EngineText.Text = result.Output.Trim();
                StatusText.Text = result.ExitCode == 0 ? "Движок запускается." : "Движок вернул код " + result.ExitCode;
            }
            catch (Exception ex) { StatusText.Text = "Ошибка запуска: " + ex.Message; }
        }

        private async void ScanFolder_Click(object sender, RoutedEventArgs e)
        {
            if (!File.Exists(scannerPath)) { MessageBox.Show("Сначала выбери clamscan.exe и проверь его запуск."); return; }
            using (var d = new System.Windows.Forms.FolderBrowserDialog())
            {
                if (d.ShowDialog() != System.Windows.Forms.DialogResult.OK) return;
                ScanButton.IsEnabled = false;
                ScanProgress.IsIndeterminate = true;
                ResultsList.Items.Clear();
                StatusText.Text = "ClamAV проверяет выбранную папку…";
                try
                {
                    var args = "--recursive --infected --no-summary " + Quote(d.SelectedPath);
                    var result = await RunScanner(args);
                    foreach (var line in result.Output.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries))
                        ResultsList.Items.Add(line);
                    if (result.ExitCode == 0) StatusText.Text = "Проверка завершена: ClamAV не сообщил об обнаружениях.";
                    else if (result.ExitCode == 1) StatusText.Text = "ClamAV сообщил об обнаружениях. Не открывай найденные файлы.";
                    else StatusText.Text = "Проверка завершилась с ошибкой. Код: " + result.ExitCode;
                }
                catch (Exception ex) { StatusText.Text = "Ошибка проверки: " + ex.Message; }
                finally { ScanProgress.IsIndeterminate = false; ScanButton.IsEnabled = true; }
            }
        }

        private Task<ScanResult> RunScanner(string arguments)
        {
            return Task.Run(() =>
            {
                var psi = new ProcessStartInfo
                {
                    FileName = scannerPath, Arguments = arguments,
                    UseShellExecute = false, CreateNoWindow = true,
                    RedirectStandardOutput = true, RedirectStandardError = true,
                    WorkingDirectory = Path.GetDirectoryName(scannerPath)
                };
                using (var p = Process.Start(psi))
                {
                    string stdout = p.StandardOutput.ReadToEnd();
                    string stderr = p.StandardError.ReadToEnd();
                    p.WaitForExit();
                    return new ScanResult { ExitCode = p.ExitCode, Output = stdout + Environment.NewLine + stderr };
                }
            });
        }

        private static string Quote(string value) { return "\"" + value.Replace("\"", "\\\"") + "\""; }
        private void ClearLog_Click(object sender, RoutedEventArgs e) { ResultsList.Items.Clear(); StatusText.Text = "Журнал очищен."; }
        private class ScanResult { public int ExitCode; public string Output; }
    }
}