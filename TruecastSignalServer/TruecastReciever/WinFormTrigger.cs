using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TruecastReciever
{
    public partial class WinFormTrigger : Form
    {
        public WinFormTrigger()
        {
            InitializeComponent();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        public void SetPreset(string id)
        {
            lblPresetId.Text = id;
        }

        private void WinFormTrigger_Load(object sender, EventArgs e)
        {
            int id = int.Parse(lblPresetId.Text);

            var preset=PresetConfigManager.presetConfigs.First(i => i.PresetId == id);

            cmbComPort.Items.Add(preset.ComPort);
            texton.Text=preset.TriggerOn;
            textoff.Text = preset.TriggerOFF;
            textduration.Text=preset.duration.ToString();
            textpreset.Text = preset.Preset;
            


        }
    }
}
