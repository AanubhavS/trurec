using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using TruHubReceiver.Model;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace TruHubReceiver
{
	/// <summary>
	/// Interaction logic for LivePage.xaml
	/// </summary>
	public partial class LivePage : Window
	{
		public static LivePage Instance { get; private set; }
		private WaveOutEvent outputDevice;
		private MediaFoundationReader mediaReader;
		private WaveInEvent waveIn;
		public LivePage()
		{
			InitializeComponent();
			Instance = this;
			if (UserSession.Instance != null)
			{
				string userName = UserSession.Instance?.UserName;
				int UserId  = UserSession.Instance.Id;
				App currentApp = (App)Application.Current;
				currentApp.StartSchudledBackgroundService(UserId);//Call the background services for scheduled

				// You can add logic here to display or use the username
			}
			MainFrame.Navigate(new MenuItem("LivePage"));
			this.Closed += CloseWindow_Click;
		}
		public async void UpdateChannelUI(ChannelApiResponse channel)
		{
			if (channel != null) {
				
				var liveButtonAnimation = (Storyboard)FindResource("LiveButtonAnimation");
				liveButtonAnimation.Begin();

				StatusLabel.Content = channel.Details.ChannelName;
				StatusLabel.Foreground = Brushes.SkyBlue;
				StatusLabel.Visibility = Visibility.Visible;

				var scriptTextPulse = (Storyboard)FindResource("ScriptTextPulse");
				scriptTextPulse.Begin();
				if (!string.IsNullOrEmpty(channel.Details.Link))
				{
					PlayAudio(channel.Details.Link);
				}
				else
				{
					StopAudio();
					StopAnimations();
					ScriptTextBlock.Text = "No audio available.";
				}
			}
			else
			{
				StopAudio();
				await UpdateNoResponse();
				
			}
				
		}
		public async Task UpdateNoResponse()
		{
			StopAnimations();
			StopAudio();
			StatusLabel.Content = "No channel scheduled right now.";
			StatusLabel.Foreground = Brushes.Wheat;
		}
		public void StopAnimations()
		{
			var liveButtonAnimation = (Storyboard)FindResource("LiveButtonAnimation");
			liveButtonAnimation.Stop(); // Stop the animation

			var scriptTextPulse = (Storyboard)FindResource("ScriptTextPulse");
			scriptTextPulse.Stop(); // Stop the animation
		}

		public void PlayAudio(string url)
		{
			try
			{
				StopAudio(); // Stop any existing audio before playing a new one

				if (!Uri.IsWellFormedUriString(url, UriKind.Absolute))
				{
					StopAnimations();
					ScriptTextBlock.Text = "No audio available.";
				}

				mediaReader = new MediaFoundationReader(url);
				outputDevice = new WaveOutEvent();
				outputDevice.Init(mediaReader);
				outputDevice.Play();
			}
			catch (Exception ex)
			{
				StopAnimations();
				ScriptTextBlock.Text = "No audio available.";
//				MessageBox.Show("Error playing audio: " + ex.Message);
			}
		}
		private void CloseWindow_Click(object sender, EventArgs e)
		{
			StopAudio();
			Close();
		}
		public void StopAudio()
		{
			if (outputDevice != null)
			{
				outputDevice.Stop();
				outputDevice.Dispose();
				outputDevice = null;
			}

			if (mediaReader != null)
			{
				mediaReader.Dispose();
				mediaReader = null;
			}
		}

	}
}
