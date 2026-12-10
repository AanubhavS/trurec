using NAudio.Wave;

namespace TruHubReceiver.Services
{
	public interface IAudioPlayer
	{
		/// <summary>URL se audio stream chalata hai. Fail hone par exception deta hai.</summary>
		void Play(string url);

		void Stop();
	}

	public sealed class AudioPlayerService : IAudioPlayer
	{
		private WaveOutEvent? _outputDevice;
		private MediaFoundationReader? _mediaReader;

		public void Play(string url)
		{
			Stop();
			_mediaReader = new MediaFoundationReader(url);
			_outputDevice = new WaveOutEvent();
			_outputDevice.Init(_mediaReader);
			_outputDevice.Play();
		}

		public void Stop()
		{
			if (_outputDevice != null)
			{
				_outputDevice.Stop();
				_outputDevice.Dispose();
				_outputDevice = null;
			}

			if (_mediaReader != null)
			{
				_mediaReader.Dispose();
				_mediaReader = null;
			}
		}
	}
}
