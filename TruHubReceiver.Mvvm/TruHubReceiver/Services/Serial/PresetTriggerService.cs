namespace TruHubReceiver.Services.Serial
{
	/// <summary>Preset ke hisaab se serial port par Trigger On, wait, Trigger Off bhejta hai.</summary>
	public sealed class PresetTriggerService
	{
		public void Execute(PresetConfig preset, Action<string> log)
		{
			var serialComm = new SerialComm { LogCallback = log };
			serialComm.Init();

			if (serialComm.IsOpen)
			{
				log("Port Open");
				serialComm.WriteData(preset.TriggerOn);
				log(preset.TriggerOn);
				Thread.Sleep(preset.duration);
				serialComm.WriteData(preset.TriggerOFF);
				log(preset.TriggerOFF);
			}
			else
			{
				log(string.Format("{0} Recieved. Fail to Open Com port {1}", preset.Preset, preset.ComPort));
			}
		}
	}
}
