using NAudio.Wave;
using System.ComponentModel;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;
using System.Windows.Shell;

namespace TruHubApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private DispatcherTimer _timer;
        private TimeSpan _timeElapsed;
        private bool _isPaused = false;
        private bool _isRecording = false;
        private WaveInEvent waveSource;
        private MemoryStream audioStream;
        new Dictionary<string, string> parameters = new Dictionary<string, string>();
        new Dictionary<string, int> intParameters = new Dictionary<string, int>();
        private bool _isPlayBack = false;
        int count = 1;
        public string filePath = "";
        public string reloadPath = "";
        private WaveOutEvent waveOut;

        private AudioFileReader audioFile;
        private bool isSelecting = false;
        private Point selectionStart;
        private Rectangle selectionRectangle;
        private double selectionStartTime;
        private double selectionEndTime;

        // Moving line for current position
        private Line currentPositionLine;
        private System.Timers.Timer resizeTimer;
        // Default constructor
        public MainWindow()
        {
            InitializeComponent();
            InitializeTimer();


            LivePage livePage = new();
            livePage.Show();


            //StartButton.IsEnabled = false;
            //MessageBox.Show("Please login with web app");
            ////MainWindow(this);
            //Application.Current.Shutdown();
            //LiveButton.Visibility = Visibility.Collapsed;
            //var liveTextBlock = FindName("LiveButtonTextBlock") as TextBlock;
            //if (liveTextBlock != null) liveTextBlock.Visibility = Visibility.Collapsed;


            //this.Show();

        }

        // Constructor that takes StartupEventArgs to process command line arguments
        public MainWindow(string[] args)
        {

            InitializeComponent();
            InitializeTimer();
            ProcessArguments(args); // Process the command line arguments
            string param2 = parameters.ContainsKey("UserName") ? parameters["UserName"] : "";
            MainFrame.Navigate(new test("MainWindow", param2));
            string param7 = parameters.ContainsKey("ScriptFileName") ? parameters["ScriptFileName"] : "";
            string param8 = parameters.ContainsKey("Type") ? parameters["Type"] : "";
            if (param8 == "Live")
            {
                StartButton.Visibility = Visibility.Collapsed;
                StopButton.Visibility = Visibility.Collapsed;
                ResetButton.Visibility = Visibility.Collapsed;
                var startTextBlock = FindName("StartButtonTextBlock") as TextBlock;
                var stopTextBlock = FindName("StopButtonTextBlock") as TextBlock;
                var resetTextBlock = FindName("ResetButtonTextBlock") as TextBlock;
                if (startTextBlock != null) startTextBlock.Visibility = Visibility.Collapsed;
                if (stopTextBlock != null) stopTextBlock.Visibility = Visibility.Collapsed;
                if (resetTextBlock != null) resetTextBlock.Visibility = Visibility.Collapsed;
                LiveButton.IsEnabled = true;
                var liveButtonAnimation = (Storyboard)FindResource("LiveButtonAnimation");
                liveButtonAnimation.Begin();
                //StatusLabel.Visibility = Visibility.Collapsed;
                StatusLabel.Content = new TextBlock
                {
                    Text = "Live...",
                    Foreground = Brushes.SkyBlue,
                    FontSize = 18,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Name = "ScriptTextBlock"
                };
                StatusLabel.Foreground = Brushes.SkyBlue;
                //ScriptTextBlock.Text = "Live...";
                var scriptTextPulse = (Storyboard)FindResource("ScriptTextPulse");
                scriptTextPulse.Begin();
                TimerDisplay.Visibility = Visibility.Collapsed;
            }
            else if (param8 == "Record")
            {
                LiveButton.Visibility = Visibility.Collapsed;
                var liveTextBlock = FindName("LiveButtonTextBlock") as TextBlock;
                if (liveTextBlock != null) liveTextBlock.Visibility = Visibility.Collapsed;
                //GrdWave.Visibility = Visibility.Collapsed;


            }
            ScriptTitle.Content = new TextBlock
            {
                Text = param7,
                FontSize = 16,
                HorizontalAlignment = HorizontalAlignment.Center
            };
            selectionRectangle = new Rectangle
            {
                Fill = new SolidColorBrush(Color.FromArgb(80, 0, 0, 255)),
                Stroke = Brushes.DarkBlue,
                StrokeThickness = 1,
                Visibility = Visibility.Hidden
            };
            WaveformCanvas.Children.Add(selectionRectangle);
            WaveformCanvas.SizeChanged += WaveformCanvas_SizeChanged;

            this.Show();
        }

        #region TimerRegion
        private void InitializeTimer()
        {
            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            _timer.Tick += Timer_Tick;
        }
        /// <summary>
        /// Manage Timer clicking
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Timer_Tick(object sender, EventArgs e)
        {
            _timeElapsed = _timeElapsed.Add(TimeSpan.FromSeconds(1));
            TimerDisplay.Text = _timeElapsed.ToString(@"hh\:mm\:ss");


            // Update count for the next tick
            count = (count % 3) + 1;

        }
        #endregion

        protected override void OnClosing(CancelEventArgs e)
        {
            if (_isRecording)
            {
                // Cancel the close event if recording is in progress
                e.Cancel = true;
                //MessageBox.Show("Please stop the recording before closing the window.");
            }
            else
            {
                base.OnClosing(e); // Allow closing if recording is not in progress
            }
        }
        /// <summary>
        /// Processing arguments
        /// </summary>
        /// <param name="args"></param>
        private void ProcessArguments(string[] args)
        {
            try
            {
                if (args.Length > 0)
                {
                    // The first argument will be the full URL
                    string fullArg = args[0];

                    // Parse the URL to extract parameters
                    Uri uri = new Uri(fullArg);
                    string query = uri.Query;

                    // Initialize a dictionary to hold the parameters
                    // Remove the leading '?' and split the query string
                    if (!string.IsNullOrEmpty(query))
                    {
                        query = query.TrimStart('?'); // Remove the '?'
                        var pairs = query.Split('&'); // Split by '&'

                        foreach (var pair in pairs)
                        {
                            var keyValue = pair.Split('=');
                            if (keyValue.Length == 2)
                            {
                                // Decode the key and value and add them to the dictionary
                                var key = Uri.UnescapeDataString(keyValue[0]);
                                var value = Uri.UnescapeDataString(keyValue[1]);
                                if (key == "UserId" || key == "FolderName" || key == "FileName" || key == "UserName" || key == "ScriptFileName" || key == "Type")
                                    parameters[key] = value;
                                else
                                    intParameters[key] = Convert.ToInt32(value);
                            }
                        }
                    }

                    // Extract specific parameters
                    string param1 = parameters.ContainsKey("UserId") ? parameters["UserId"] : null;
                    string param2 = parameters.ContainsKey("FolderName") ? parameters["FolderName"] : null;
                    string param3 = parameters.ContainsKey("FileName") ? parameters["FileName"] : null;
                    int param4 = intParameters.ContainsKey("FolderId") ? intParameters["FolderId"] : 0;
                    int param5 = intParameters.ContainsKey("FileId") ? intParameters["FileId"] : 0;
                    string param6 = parameters.ContainsKey("UserName") ? parameters["UserName"] : null;
                    string param7 = parameters.ContainsKey("ScriptFileName") ? parameters["ScriptFileName"] : null;
                    string param8 = parameters.ContainsKey("Type") ? parameters["Type"] : null;
                    // Display the parameters
                    string abc = $"UserId: {param1}\nFolderName: {param2}\nFileName:{param3}\nFolderId: {param4}\nFileId: {param5}\nUserName: {param6}";
                    //MessageBox.Show(abc);
                    // Display the arguments in a label or text block
                    // lbl1.Content = abc; // Make sure to define lblArguments in your XAML
                }
                else
                {
                    //lbl1.Content = "No arguments received."; // Handle no arguments
                }
            }
            catch (Exception Ex)
            {

                MessageBox.Show(Ex.Message);
                Application.Current.Shutdown();
            }
        }
        #region Record Controls Click Events
        //No use
        private void PauseButton_Click(object sender, RoutedEventArgs e)
        {
            _isPaused = true;
            _timer.Stop();
            StartButton.IsEnabled = true;
            //PauseButton.IsEnabled = false;
            StopButton.IsEnabled = true;
        }
        /// <summary>
        /// Start Button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_isPaused)
                {
                    // Resume the timer if it was paused
                    _isPaused = false;
                }
                else
                {
                    // Start from zero if it's a new recording session
                    _timeElapsed = TimeSpan.Zero;
                    TimerDisplay.Text = _timeElapsed.ToString(@"hh\:mm\:ss");
                }

                RemoveResources();
                borderPrev.Visibility = Visibility.Collapsed;
                GrdWave.Visibility = Visibility.Collapsed;
                //bgvideo.Stop();
                //bgvideo.Source = null;

                StatusLabel.Foreground = Brushes.GreenYellow;
                //RecordingText.Text = "Recording";
                //DotsRun.Text = "...";
                StatusLabel.Content = new TextBlock
                {
                    Text = "Recording...",
                    Foreground = Brushes.Blue,
                    FontSize = 18,
                    HorizontalAlignment = HorizontalAlignment.Center
                };
                var scriptTextPulse = (Storyboard)FindResource("ScriptTextPulse");
                scriptTextPulse.Begin();
                StartRecording();
                _timer.Start();
                StopButton.IsEnabled = true;
                StopButton.Cursor = Cursors.Hand;
                //PauseButton.IsEnabled = true;
                ResetButton.IsEnabled = true;
                ResetButton.Cursor = Cursors.Hand;
                StartButton.IsEnabled = false;
                StartButton.Cursor = Cursors.Arrow;
                _isRecording = true;
            }
            catch (Exception Ex)
            {
                string directoryPath = "C:/TrueRec";
                _timer.Stop();
                _timeElapsed = TimeSpan.Zero;
                TimerDisplay.Text = _timeElapsed.ToString(@"hh\:mm\:ss");
                StopButton.IsEnabled = false;
                StopButton.Cursor = Cursors.Arrow;
                //PauseButton.IsEnabled = true;
                ResetButton.IsEnabled = false;
                ResetButton.Cursor = Cursors.Arrow;
                StartButton.IsEnabled = true;
                StartButton.Cursor = Cursors.Hand;
                StatusLabel.Content = new TextBlock
                {
                    Text = "Press 'Start Recording' for capturing your script",
                    Foreground = Brushes.GreenYellow,
                    FontSize = 18,
                    HorizontalAlignment = HorizontalAlignment.Center
                };
                var pulseAnimation = (Storyboard)Resources["ScriptTextPulse"];
                pulseAnimation.Stop();
                // Check if the directory exists, if not, create it
                if (!Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                }
                MessageBox.Show($"Please insert input device like mic.");
                //StatusLabel.Content = $"Please insert input device like mic.";
                // Log the exception into a text file
                string logFilePath = System.IO.Path.Combine(directoryPath, "Ex.txt");
                File.AppendAllText(logFilePath, DateTime.Now.ToString() + " - " + Ex.ToString() + Environment.NewLine);
            }

        }
        /// <summary>
        /// Stop Button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void StopButton_Click(object sender, RoutedEventArgs e)
        {

            try
            {
                _timer.Stop();
                StopRecording();

                _isPaused = false;

                // Enable/Disable buttons appropriately
                StartButton.IsEnabled = true;
                StartButton.Cursor = Cursors.Hand;
                StopButton.IsEnabled = false;
                StopButton.Cursor = Cursors.Arrow;
                ResetButton.IsEnabled = true;
                ResetButton.Cursor = Cursors.Hand;
                // Display file save status
                string fileName = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string param1 = parameters.ContainsKey("UserId") ? parameters["UserId"] : null;
                string param3 = parameters.ContainsKey("FileName") ? parameters["FileName"] : null;

                int fileId = intParameters.ContainsKey("FileId") ? intParameters["FileId"] : 0;
                fileName = param3 != null ? param3 + ".wav" : fileName + ".wav";
                StatusLabel.Content = new TextBlock
                {
                    Text = "Saving File...",
                    Foreground = Brushes.GreenYellow

                };
                var scriptTextPulse = (Storyboard)FindResource("ScriptTextPulse");
                scriptTextPulse.Begin();
                await Task.Delay(10000);
                filePath = $"C:/TrueRec/{fileName}";

                if (!Directory.Exists("C:/TrueRec"))
                {
                    Directory.CreateDirectory("C:/TrueRec");
                }
                if (File.Exists(filePath))
                {
                    FileInfo file = new FileInfo(filePath);
                    file.Delete();

                }
                // Console.WriteLine("Saving to: " + filePath);
                string strSuccess = "Recording saved to " + filePath;



                await SaveRecordingToFileAsync(filePath).ContinueWith(t =>
                {
                    if (t.Exception != null)
                    {
                        Dispatcher.Invoke(() =>
                        {
                            StatusLabel.Content = new TextBlock
                            {
                                Text = "Error saving recording.",
                                Foreground = Brushes.Red
                            };
                            var pulseAnimation = (Storyboard)Resources["ScriptTextPulse"];
                            pulseAnimation.Stop();
                        });
                    }
                    else
                    {
                        Dispatcher.Invoke(() =>
                        {
                            StatusLabel.Content = new TextBlock
                            {
                                Text = strSuccess,
                                Foreground = Brushes.GreenYellow,
                                FontSize = 18,
                                HorizontalAlignment = HorizontalAlignment.Center
                            };
                            var pulseAnimation = (Storyboard)Resources["ScriptTextPulse"];
                            pulseAnimation.Stop();
                            borderPrev.Visibility = Visibility.Visible;
                            GrdWave.Visibility = Visibility.Visible;
                            //bgvideo.Source = new Uri(filePath);
                            var peaks = PrecomputeWaveform(filePath, 1000);
                            RenderWaveform(peaks);
                            DyanamicText.Text = fileName;
                        });
                    }
                });
            }
            catch (Exception Ex)
            {
                string directoryPath = "c:/TrueRec";

                // Check if the directory exists, if not, create it
                if (!Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                }

                // Log the exception into a text file
                string logFilePath = System.IO.Path.Combine(directoryPath, "Ex.txt");
                File.AppendAllText(logFilePath, DateTime.Now.ToString() + " - " + Ex.ToString() + Environment.NewLine);
            }
            finally
            {
                // Re-enable close button after recording is saved
                _isRecording = false;

            }

        }
        /// <summary>
        /// Resest button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            //DotsTextBlock.Text = "";
            _timeElapsed = TimeSpan.Zero;
            _timer.Stop();
            TimerDisplay.Text = _timeElapsed.ToString(@"hh\:mm\:ss");
            StatusLabel.Foreground = Brushes.GreenYellow;
            //RecordingText.Text = "Press 'Start Recording' for capturing your script";
            StatusLabel.Content = new TextBlock
            {
                Text = "Press 'Start Recording' for capturing your script",
                Foreground = Brushes.GreenYellow,
                FontSize = 18,
                HorizontalAlignment = HorizontalAlignment.Center
            };
            var pulseAnimation = (Storyboard)Resources["ScriptTextPulse"];
            pulseAnimation.Stop();
            StartButton.IsEnabled = true;
            StartButton.Cursor = Cursors.Hand;
            _isRecording = false;
            //PauseButton.IsEnabled = false;
            StopButton.IsEnabled = false;
            StopButton.Cursor = Cursors.Arrow;
            ResetButton.IsEnabled = false;
            ResetButton.Cursor = Cursors.Arrow;
        }
        #endregion
        #region ApiCall
        /// <summary>
        /// Upload file to serve
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="userId"></param>
        /// <param name="fileName"></param>
        /// <param name="fileId"></param>
        /// <returns></returns>
        private async Task UploadFileAsync(string filePath, string userId, string fileName, int fileId)
        {
            try
            {
                using (HttpClient _httpClient = new HttpClient())
                {
                    StatusLabel.Content = new TextBlock
                    {
                        Text = "Uploading File...",
                        Foreground = Brushes.GreenYellow,
                        FontSize = 18,
                        HorizontalAlignment = HorizontalAlignment.Center
                    };
                    var pulseAnimation = (Storyboard)Resources["ScriptTextPulse"];
                    pulseAnimation.Begin();
                    // Create the form data content for multipart upload
                    var formData = new MultipartFormDataContent();

                    // Create a file content (stream) and add it to the form data
                    var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
                    var fileContent = new StreamContent(fileStream);
                    fileContent.Headers.Add("Content-Type", "application/octet-stream");

                    // Add the file content as the 'recFile' field in the form data
                    formData.Add(fileContent, "RecFile", System.IO.Path.GetFileName(filePath));

                    // Add UserId and FileName as string form fields
                    formData.Add(new StringContent(userId), "UserId");
                    formData.Add(new StringContent(fileName), "FileName");
                    formData.Add(new StringContent(fileId.ToString()), "FileId");

                    var url = "https://pro.trucastserver.com/api/TruRec/UploadTruRecFiles"; // Your API URL here
                    var response = await _httpClient.PostAsync(url, formData);
                    //var responseContent = await response.Content.ReadAsStringAsync();
                    string directoryPath = "C:/TrueRec";

                    // Check if the directory exists, if not, create it
                    if (!Directory.Exists(directoryPath))
                    {
                        Directory.CreateDirectory(directoryPath);
                    }
                    string logFilePath = System.IO.Path.Combine(directoryPath, "Ex.txt");
                    File.AppendAllText(logFilePath, userId + Environment.NewLine);
                    File.AppendAllText(logFilePath, fileName + Environment.NewLine);
                    File.AppendAllText(logFilePath, fileId.ToString() + Environment.NewLine);
                    File.AppendAllText(logFilePath, fileId.ToString() + Environment.NewLine);
                    // Parse the response content to get the message
                    string responseContent = await response.Content.ReadAsStringAsync();
                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        StatusLabel.Content = new TextBlock
                        {
                            Text = "File uploaded successfully to server",
                            Foreground = Brushes.GreenYellow
                        };
                        pulseAnimation.Stop();
                        borderPrev.Visibility = Visibility.Collapsed;
                        GrdWave.Visibility = Visibility.Collapsed;
                    }
                    else
                    {
                        StatusLabel.Content = new TextBlock
                        {
                            Text = "Error uploading file. Invalid User",
                            Foreground = Brushes.Red
                        };
                        pulseAnimation.Stop();
                    }
                    File.AppendAllText(logFilePath, responseContent);


                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}. Please contact Administrator");
            }
            finally
            {


            }
        }
        #endregion

        #region Record Function
        /// <summary>
        /// Funtion when record button clicke
        /// </summary>
        /// <param name="sampleRate"></param>
        /// <param name="channels"></param>
        private void StartRecording(int sampleRate = 44100, int channels = 1)
        {
            // Initialize audio stream
            audioStream = new MemoryStream();

            // Set up the wave input (microphone)
            waveSource = new WaveInEvent
            {
                WaveFormat = new WaveFormat(sampleRate, channels)
            };

            // Define what to do with the audio data
            waveSource.DataAvailable += (s, a) =>
            {
                audioStream.Write(a.Buffer, 0, a.BytesRecorded);
            };

            // Start recording
            waveSource.StartRecording();
        }

        /// <summary>
        /// Saving file to local
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        private async Task SaveRecordingToFileAsync(string filePath)
        {
            // Ensure recording is stopped before saving


            // Reset stream position to start saving
            audioStream.Position = 0;

            using (var waveFileWriter = new WaveFileWriter(filePath, new WaveFormat(44100, 1)))
            {
                await audioStream.CopyToAsync(waveFileWriter);
                //	waveFileWriter.Flush(); // Ensure all data is written to the file

            }

            audioStream.Dispose();
            if (audioStream != null)
            { audioStream = null; }
        }

        private void StopRecording()
        {
            waveSource?.StopRecording();
            waveSource?.Dispose();
            if (waveSource != null)
            { waveSource = null; }
        }
        #endregion

        #region PlayBack 
        private void PlayButton_Click(object sender, RoutedEventArgs e)
        {
            if (!_isPlayBack)
            {
                PlayButtonImage.Source = new BitmapImage(new Uri("pack://application:,,,/pauseF.png"));
                PlayButton.ToolTip = "Pause Recording";
                PlayBlock.Text = "Pause";
                //bgvideo.Play();

                if (audioFile == null)
                {
                    audioFile = new AudioFileReader(filePath);
                    waveOut = new WaveOutEvent();
                    waveOut.Init(audioFile);

                }
                else if (waveOut == null)
                {
                    waveOut = new WaveOutEvent();
                    waveOut.Init(audioFile);
                }
                waveOut.Play();
                currentPositionLine.Visibility = Visibility.Visible;

                // Start a timer to update the position and time
                StartPlaybackUpdates();


                _isPlayBack = true;
            }
            else
            {
                PlayButtonImage.Source = new BitmapImage(new Uri("pack://application:,,,/playF.png"));
                PlayButton.ToolTip = "Start Playing";
                PlayBlock.Text = "Play";
                waveOut?.Pause();
                _isPlayBack = false;
            }
        }

        private async void ExportButton_Click(object sender, RoutedEventArgs e)
        {
            string param1 = parameters.ContainsKey("UserId") ? parameters["UserId"] : null;
            string param3 = parameters.ContainsKey("FileName") ? parameters["FileName"] : null;
            RemoveResources();
            int fileId = intParameters.ContainsKey("FileId") ? intParameters["FileId"] : 0;
            await UploadFileAsync(filePath, param1, param3, fileId);
        }
        private async void CrossButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ReinitializePlayButton();
                RemoveResources();
                if (File.Exists(filePath))
                {
                    FileInfo file = new FileInfo(filePath);
                    file.Delete();
                    StatusLabel.Content = new TextBlock
                    {
                        Text = "Recording Discarded. You can record again.",
                        Foreground = Brushes.DeepSkyBlue
                    };
                    var pulseAnimation = (Storyboard)Resources["ScriptTextPulse"];
                    pulseAnimation.Stop();
                    borderPrev.Visibility = Visibility.Collapsed;
                    GrdWave.Visibility = Visibility.Collapsed;
                }

            }
            catch (Exception Ex)
            {

                StatusLabel.Content = new TextBlock
                {
                    Text = "File in use. Please try again.",
                    Foreground = Brushes.Red
                };
                var pulseAnimation = (Storyboard)Resources["ScriptTextPulse"];
                pulseAnimation.Stop();
            }

        }
        #region CropSection 
        private void CropButton_Click(object sender, RoutedEventArgs e)
        {
            if (audioFile == null || selectionStartTime >= selectionEndTime)
            {
                MessageBox.Show("No valid selection to delete.");
                return;
            }
            string fileName = "Temp_" + System.IO.Path.GetFileName(filePath);
            string tempPath = "C:\\TrueRec\\" + fileName;
            DeleteHighlightedAudio(selectionStartTime, selectionEndTime, tempPath);

            ReinitializePlayButton();
            RemoveResources();
            reloadPath = filePath;
            filePath = tempPath;
            elapsedTimeText.Text = "00:00";
            remainingTimeText.Text = "00:00";
            // Precompute and render the new waveform
            var peaks = PrecomputeWaveform(tempPath, 1000);
            RenderWaveform(peaks);
            PlayButton.Visibility = Visibility.Visible;
            CrossButton.Visibility = Visibility.Collapsed;
            ExportButton.Visibility = Visibility.Collapsed;
            ReloadButton.Visibility = Visibility.Visible;
            SaveSelected.Visibility = Visibility.Visible;
            DeleteSelected.Visibility = Visibility.Collapsed;
            CancelButton.Visibility = Visibility.Collapsed;

            MessageBox.Show("Highlighted section deleted. Please play to review");
        }
        private void ReloadButton_Click(object sender, RoutedEventArgs e)
        {
            filePath = reloadPath;
            reloadPath = "";
            DeleteText.Text = "";
            ReinitializePlayButton();
            RemoveResources();
            elapsedTimeText.Text = "00:00";
            remainingTimeText.Text = "00:00";
            var peaks = PrecomputeWaveform(filePath, 1000);
            RenderWaveform(peaks);
            PlayButton.Visibility = Visibility.Visible;
            CrossButton.Visibility = Visibility.Visible;
            ExportButton.Visibility = Visibility.Visible;
            ReloadButton.Visibility = Visibility.Collapsed;
            SaveSelected.Visibility = Visibility.Collapsed;
            DeleteSelected.Visibility = Visibility.Collapsed;
            CancelButton.Visibility = Visibility.Collapsed;
        }
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {

            DeleteText.Text = "";
            var peaks = PrecomputeWaveform(filePath, 1000);
            RenderWaveform(peaks);
            ReinitializePlayButton();
            PlayButton.Visibility = Visibility.Visible;
            CrossButton.Visibility = Visibility.Visible;
            ExportButton.Visibility = Visibility.Visible;
            ReloadButton.Visibility = Visibility.Collapsed;
            SaveSelected.Visibility = Visibility.Collapsed;
            DeleteSelected.Visibility = Visibility.Collapsed;
            CancelButton.Visibility = Visibility.Collapsed;

        }
        private void SaveSelected_Click(object sender, RoutedEventArgs e)
        {

            if (audioFile == null)
            {
                audioFile = new AudioFileReader(filePath);
            }
            System.IO.File.Copy(audioFile.FileName, reloadPath, true);
            filePath = reloadPath;
            reloadPath = "";
            DeleteText.Text = "";
            ReinitializePlayButton();
            RemoveResources();
            elapsedTimeText.Text = "00:00";
            remainingTimeText.Text = "00:00";
            var peaks = PrecomputeWaveform(filePath, 1000);
            RenderWaveform(peaks);
            PlayButton.Visibility = Visibility.Visible;
            CrossButton.Visibility = Visibility.Visible;
            ExportButton.Visibility = Visibility.Visible;
            ReloadButton.Visibility = Visibility.Collapsed;
            SaveSelected.Visibility = Visibility.Collapsed;
            DeleteSelected.Visibility = Visibility.Collapsed;
            CancelButton.Visibility = Visibility.Collapsed;
            MessageBox.Show("Cropped file updated");

        }
        #endregion


        #endregion

        /// <summary>
        /// Managing wave and audio output
        /// </summary>
        private void RemoveResources()
        {
            if (waveOut != null)
            {
                waveOut.Stop();
                waveOut?.Dispose(); ;
                waveOut = null;
            }
            if (audioFile != null)
            {
                audioFile.Dispose();
                audioFile = null;
            }
        }
        /// <summary>
        /// Resetting play button of playback region
        /// </summary>
        private void ReinitializePlayButton()
        {
            PlayButtonImage.Source = new BitmapImage(new Uri("pack://application:,,,/playF.png"));
            PlayBlock.Text = "Play";
            PlayButton.ToolTip = "Start Playing";
            _isPlayBack = false;
        } 
        
        #region CanvasDraw
        /// <summary>
        /// WaveForm draw function
        /// </summary>
        /// <param name="peaks"></param>
        private void RenderWaveform(List<(float Min, float Max)> peaks)
        {
            double canvasWidth = WaveformCanvas.ActualWidth;
            double canvasHeight = WaveformCanvas.ActualHeight;

            if (canvasWidth == 0 || canvasHeight == 0)
                return;

            // Clear previous lines
            WaveformCanvas.Children.OfType<Line>().ToList().ForEach(line => WaveformCanvas.Children.Remove(line));
            WaveformCanvas.Children.OfType<Rectangle>().ToList().ForEach(rect => WaveformCanvas.Children.Remove(rect)); ;
            // Calculate scaling factors
            double xScale = canvasWidth / peaks.Count;  // Scale X-axis based on the number of peaks
            double centerY = canvasHeight / 2;         // Center Y coordinate of the Canvas
            double amplitude = canvasHeight / 2;       // Half the height for scaling waveform

            // Draw the waveform
            for (int i = 0; i < peaks.Count; i++)
            {
                double xPos = i * xScale;              // X position for the current peak
                double yMin = centerY - (peaks[i].Min * amplitude); // Scale and center the Min value
                double yMax = centerY - (peaks[i].Max * amplitude); // Scale and center the Max value

                var line = new Line
                {
                    X1 = xPos,
                    Y1 = yMin,
                    X2 = xPos,
                    Y2 = yMax,
                    Stroke = Brushes.White,
                    StrokeThickness = 1
                };

                WaveformCanvas.Children.Add(line);
            }

            // Optionally, draw a horizontal center line for debugging
            var centerLine = new Line
            {
                X1 = 0,
                Y1 = centerY,
                X2 = canvasWidth,
                Y2 = centerY,
                Stroke = Brushes.Red,
                StrokeThickness = 0.5,
                StrokeDashArray = new DoubleCollection { 2, 2 }
            };
            WaveformCanvas.Children.Add(centerLine);
            currentPositionLine = new Line
            {

                Stroke = Brushes.Blue,

                StrokeThickness = 2,

                Visibility = Visibility.Hidden

            };

            WaveformCanvas.Children.Add(currentPositionLine);
            selectionRectangle = new Rectangle
            {
                Fill = new SolidColorBrush(Color.FromArgb(80, 0, 0, 255)),
                Stroke = Brushes.DarkBlue,
                StrokeThickness = 1,
                Visibility = Visibility.Hidden
            };
            WaveformCanvas.Children.Add(selectionRectangle);
        }
        /// <summary>
        /// Computing waveform from audio input
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="segmentCount"></param>
        /// <returns></returns>
        private List<(float Min, float Max)> PrecomputeWaveform(string filePath, int segmentCount)
        {
            using var reader = new AudioFileReader(filePath);
            int bytesPerSample = reader.WaveFormat.BitsPerSample / 8;
            int samplesPerChannel = (int)(reader.Length / bytesPerSample / reader.WaveFormat.Channels);

            int segmentSize = samplesPerChannel / segmentCount;
            if (segmentSize < 1) segmentSize = 1;

            var peaks = new List<(float Min, float Max)>();
            float[] buffer = new float[segmentSize * reader.WaveFormat.Channels];

            while (reader.Read(buffer, 0, buffer.Length) > 0)
            {
                float min = 0, max = 0;
                for (int i = 0; i < buffer.Length; i += reader.WaveFormat.Channels)
                {
                    float sample = buffer[i];
                    if (sample < min) min = sample;
                    if (sample > max) max = sample;
                }
                peaks.Add((min, max));
            }

            return peaks;
        }
        /// <summary>
        /// Updating progress line, Updating timer
        /// </summary>
        private async void StartPlaybackUpdates()
        {
            try
            {
                await Task.Run(() =>
                {
                    while (waveOut != null && waveOut.PlaybackState == PlaybackState.Playing)
                    {
                        var currentPosition = audioFile.CurrentTime.TotalSeconds;
                        var elapsedTime = TimeSpan.FromSeconds(currentPosition);
                        var remainingTime = TimeSpan.FromSeconds(audioFile.TotalTime.TotalSeconds - currentPosition);

                        Dispatcher.Invoke(() =>
                        {
                            UpdatePositionLine(currentPosition);

                            // Update elapsed and remaining time accurately
                            elapsedTimeText.Text = $"{elapsedTime:hh\\:mm\\:ss}";
                            remainingTimeText.Text = $"{remainingTime:hh\\:mm\\:ss}";

                            // If the remaining time is less than 0, set it to 00:00
                            if (remainingTime.TotalSeconds <= 0)
                            {
                                remainingTimeText.Text = "00:00:00";
                                ReinitializePlayButton();
                                RemoveResources();

                            }
                        });

                        Task.Delay(50).Wait(); // Update every 50ms
                    }
                });
            }
            catch (Exception Ex)
            {


            }
        }
        /// <summary>
        /// Position line moving update
        /// </summary>
        /// <param name="currentPosition"></param>
        private void UpdatePositionLine(double currentPosition)
        {
            if (audioFile != null)
            {
                double canvasWidth = WaveformCanvas.ActualWidth;
                double canvasHeight = WaveformCanvas.ActualHeight;

                // Calculate the position of the moving line based on audio position
                double xPos = (currentPosition / audioFile.TotalTime.TotalSeconds) * canvasWidth;

                // Set the X position of the moving line
                currentPositionLine.X1 = xPos;
                currentPositionLine.Y1 = 0; // Top of the canvas
                currentPositionLine.X2 = xPos;
                currentPositionLine.Y2 = canvasHeight; // Bottom of the canvas 
            }
        }
        #endregion
        #region CanvasCrop
        private void WaveformCanvas_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (resizeTimer != null)
            {
                resizeTimer.Stop();
            }

            resizeTimer = new System.Timers.Timer(200); // 200ms debounce delay
            resizeTimer.Elapsed += async (s, args) =>
            {
                resizeTimer.Stop();

                if (audioFile == null) return;

                var peaks = await Task.Run(() => PrecomputeWaveform(audioFile.FileName, 1000));
                Dispatcher.Invoke(() => RenderWaveform(peaks));
            };
            resizeTimer.Start();
        }
        private void Waveform_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (audioFile == null || audioFile.TotalTime.TotalSeconds == 0)
            {
                MessageBox.Show("No audio to select. Please load an audio file.");
                return;
            }

            isSelecting = true;
            selectionStart = e.GetPosition(WaveformCanvas);
            selectionRectangle.Visibility = Visibility.Visible;

            // Reset dimensions and position
            selectionRectangle.Width = 0;
            selectionRectangle.Height = WaveformCanvas.ActualHeight; // Full height
            Canvas.SetLeft(selectionRectangle, selectionStart.X);
            Canvas.SetTop(selectionRectangle, 0); // Always start at the top of the canvas
        }

        private void Waveform_MouseMove(object sender, MouseEventArgs e)
        {
            if (isSelecting)
            {
                var currentPosition = e.GetPosition(WaveformCanvas);

                // Calculate selection dimensions
                double startX = Math.Min(selectionStart.X, currentPosition.X);
                double width = Math.Abs(selectionStart.X - currentPosition.X);

                // Update rectangle position and size
                selectionRectangle.Width = width;
                selectionRectangle.Height = WaveformCanvas.ActualHeight;
                Canvas.SetLeft(selectionRectangle, startX);
            }
        }

        private void Waveform_MouseUp(object sender, MouseButtonEventArgs e)
        {
            try
            {
                isSelecting = false;

                // Ensure there is a valid selection (start time < end time)
                if (selectionRectangle.Width == 0)
                {
                    Point clickPosition = e.GetPosition(WaveformCanvas);

                    // Calculate the corresponding time in the audio
                    double clickedTime = (clickPosition.X / WaveformCanvas.ActualWidth) * audioFile.TotalTime.TotalSeconds;

                    // Set the audio playback position to the clicked time
                    audioFile.CurrentTime = TimeSpan.FromSeconds(clickedTime);

                    // Play the audio from the clicked position
                    waveOut.Play();
                    currentPositionLine.Visibility = Visibility.Visible;

                    // Update time and position of the moving line during playback
                    StartPlaybackUpdates();
                    return;
                }

                // Calculate selection start and end times
                selectionStartTime = (Canvas.GetLeft(selectionRectangle) / WaveformCanvas.ActualWidth) * audioFile.TotalTime.TotalSeconds;
                selectionEndTime = ((Canvas.GetLeft(selectionRectangle) + selectionRectangle.Width) / WaveformCanvas.ActualWidth) * audioFile.TotalTime.TotalSeconds;

                // Ensure the selection is valid (start time must be less than end time)
                if (selectionStartTime >= selectionEndTime)
                {
                    Point clickPosition = e.GetPosition(WaveformCanvas);

                    // Calculate the corresponding time in the audio
                    double clickedTime = (clickPosition.X / WaveformCanvas.ActualWidth) * audioFile.TotalTime.TotalSeconds;

                    // Set the audio playback position to the clicked time
                    audioFile.CurrentTime = TimeSpan.FromSeconds(clickedTime);

                    // Play the audio from the clicked position
                    waveOut.Play();
                    currentPositionLine.Visibility = Visibility.Visible;

                    // Update time and position of the moving line during playback
                    StartPlaybackUpdates();
                    return;
                }
                waveOut.Pause();
                currentPositionLine.Visibility = Visibility.Visible;
                PlayButton.Visibility = Visibility.Collapsed;
                CrossButton.Visibility = Visibility.Collapsed;
                ExportButton.Visibility = Visibility.Collapsed;
                ReloadButton.Visibility = Visibility.Collapsed;
                SaveSelected.Visibility = Visibility.Collapsed;
                DeleteSelected.Visibility = Visibility.Visible;
                CancelButton.Visibility = Visibility.Visible;

                DeleteText.Text = $"Selected Time Range: {selectionStartTime:F2}s to {selectionEndTime:F2}s";
            }
            catch (Exception)
            {

                MessageBox.Show($"Please play the audio to select");
            }
            //MessageBox.Show($"Selected Time Range: {selectionStartTime:F2}s to {selectionEndTime:F2}s");
        }
        private void DeleteHighlightedAudio(double startTime, double endTime, string outputPath)
        {
            var reader = new AudioFileReader(audioFile.FileName);
            var writer = new WaveFileWriter(outputPath, reader.WaveFormat);

            int startSample = (int)(startTime * reader.WaveFormat.SampleRate * reader.WaveFormat.Channels);
            int endSample = (int)(endTime * reader.WaveFormat.SampleRate * reader.WaveFormat.Channels);

            float[] buffer = new float[1024];
            int sampleIndex = 0;

            while (reader.Read(buffer, 0, buffer.Length) > 0)
            {
                if (sampleIndex < startSample || sampleIndex >= endSample)
                {
                    writer.WriteSamples(buffer, 0, buffer.Length);
                }
                sampleIndex += buffer.Length;
            }

            writer.Dispose();
            reader.Dispose();

            //MessageBox.Show("Highlighted section deleted and saved.");
        } 
        #endregion
        /// <summary>
        /// Play button stopped event not using managed on playback update 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void audioOutput_PlaybackStopped(object sender, StoppedEventArgs e)
        {
            // Reset button to Play when the media finishes
            ReinitializePlayButton();
            RemoveResources();
            currentPositionLine.X1 = 0;
            currentPositionLine.Y1 = 0;
            currentPositionLine.X2 = 0;
            currentPositionLine.Y2 = WaveformCanvas.ActualHeight;

            // Hide the line when stopped (optional)
            currentPositionLine.Visibility = Visibility.Hidden;

            // Reset the time display
            elapsedTimeText.Text = "00:00";
            remainingTimeText.Text = "00:00";
        }
        public class ApiResponse
        {
            public int StatusCode { get; set; }
            public string Id { get; set; }
            public string Message { get; set; }
            public string Entity { get; set; }
            public string Token { get; set; }
            public int TotalCount { get; set; }
        }
    }

}