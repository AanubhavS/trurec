using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TruHubReceiver.Services.Serial
{
    internal class PresetConfigManager
    {
        public static List<PresetConfig> presetConfigs=new List<PresetConfig>();

        public static void InitPreset()
        {
            // Har Connect par presets dobara add hote the (duplicate trigger). Ab sirf ek baar.
            if (presetConfigs.Count > 0)
                return;

            PresetConfig preset = new PresetConfig();

            presetConfigs.Add(preset);

            PresetConfig preset2 = new PresetConfig();
            preset2.PresetId = 2;
            preset2.ComPort = "COM4";
            preset2.Preset = "RLY2";
            presetConfigs.Add(preset2);
        
        }


    }


    public class PresetConfig
    {
        public string ComPort = "COM4";
        public string TriggerOn = "A00101A2";
        public string TriggerOFF = "A00100A1";
        public int duration = 500;
        public int PresetId = 1;
        public string Preset = "RLY1";


    }
}
