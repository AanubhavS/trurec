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
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace TruHubReceiver
{
	/// <summary>
	/// Interaction logic for WinFormTrigger.xaml
	/// </summary>
	public partial class WinFormTrigger : Window
	{
		public WinFormTrigger()
		{
			InitializeComponent();
		}
		private void WinFormTrigger_Load(object sender, EventArgs e)
		{

			int id = int.Parse(lblPresetId.Content.ToString());

			var preset = PresetConfigManager.presetConfigs.First(i => i.PresetId == id);

			cmbComPort.Items.Add(preset.ComPort);
			texton.Text = preset.TriggerOn;
			textoff.Text = preset.TriggerOFF;
			textduration.Text = preset.duration.ToString();
			textpreset.Text = preset.Preset;



		}
	}
	
}
