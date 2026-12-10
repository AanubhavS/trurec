using System.Collections.ObjectModel;
using TruHubReceiver.Mvvm;
using TruHubReceiver.Services.Serial;

namespace TruHubReceiver.ViewModels
{
	/// <summary>Ek preset ki trigger settings dikhata hai (pehle WinFormTrigger window).</summary>
	public sealed class TriggerConfigViewModel : ViewModelBase
	{
		private string? _selectedComPort;
		private string _triggerOn;
		private string _triggerOff;
		private string _duration;
		private string _preset;

		public TriggerConfigViewModel(int presetId = 1)
		{
			PresetConfigManager.InitPreset();
			var preset = PresetConfigManager.presetConfigs.First(p => p.PresetId == presetId);

			PresetId = presetId;
			ComPorts = new ObservableCollection<string>(Enumerable.Range(1, 8).Select(i => i.ToString()));
			ComPorts.Add(preset.ComPort);
			_triggerOn = preset.TriggerOn;
			_triggerOff = preset.TriggerOFF;
			_duration = preset.duration.ToString();
			_preset = preset.Preset;
		}

		public int PresetId { get; }

		public ObservableCollection<string> ComPorts { get; }

		public string? SelectedComPort
		{
			get => _selectedComPort;
			set => SetProperty(ref _selectedComPort, value);
		}

		public string TriggerOn
		{
			get => _triggerOn;
			set => SetProperty(ref _triggerOn, value);
		}

		public string TriggerOff
		{
			get => _triggerOff;
			set => SetProperty(ref _triggerOff, value);
		}

		public string Duration
		{
			get => _duration;
			set => SetProperty(ref _duration, value);
		}

		public string Preset
		{
			get => _preset;
			set => SetProperty(ref _preset, value);
		}
	}
}
