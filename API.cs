using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;

namespace industREAL.HMI
{
    /// <summary>
    /// API for IPC/HMI
    /// </summary>
    /// TODO:
    /// -unique id
    /// -signature
    /// -os version
    /// -WiFi managing
    /// -Mobile internet managing
    /// -orientation
    /// -storage/sd?
    public class API
    {
        public static BrightnessApi BrightnessControl { get; } = new BrightnessApi();
        public static TemperatureApi TemperatureControl { get; } = new TemperatureApi();

        /// <summary>
        /// Blocking call that waits until a remote debugger is attached.
        /// </summary>
        public static void WaitForDebugger()
        {
            Console.WriteLine($"Waiting for debugger... PID: {Process.GetCurrentProcess().Id}");
            while (!Debugger.IsAttached)
                Thread.Sleep(500);
            Console.WriteLine("Debugger attached!");
        }
    }

    public class TemperatureApi
    {
        private const string ThermalBasePath = "/sys/class/thermal";

        /// <summary>
        /// Reads CPU temperature from thermal_zone0 in °C.
        /// </summary>
        public int ReadCpuTemperature()
        {
            var raw = File.ReadAllText(Path.Combine(ThermalBasePath, "thermal_zone0", "temp"));
            return int.Parse(raw.Trim()) / 1000;
        }

        /// <summary>
        /// Reads all thermal zones and returns a dictionary of zone name → °C.
        /// </summary>
        public Dictionary<string, int> ReadAllTemperatures()
        {
            var zones = Directory.GetDirectories(ThermalBasePath, "thermal_zone*");
            var result = new Dictionary<string, int>();

            foreach (var zone in zones)
            {
                try
                {
                    var type = File.ReadAllText(Path.Combine(zone, "type")).Trim();
                    var temp = int.Parse(File.ReadAllText(Path.Combine(zone, "temp")).Trim()) / 1000;
                    result[type] = temp;
                }
                catch
                {
                    // Skip zones that are unavailable
                }
            }

            return result;
        }
    }

    public class BrightnessApi
    {
        private const string BacklightBase = "/sys/class/backlight/backlight-verdin-dsi";
        private string BrightnessPath => Path.Combine(BacklightBase, "brightness");
        private string MaxBrightnessPath => Path.Combine(BacklightBase, "max_brightness");

        /// <summary>
        /// Sets brightness to an absolute value (0 to MaxBrightness).
        /// </summary>
        public void SetBrightness(int value)
        {

            //int max = GetMaxBrightness();
            //value = Math.Clamp(value, 0, max);
            //File.WriteAllText(BrightnessPath, value.ToString());
        }

        /// <summary>
        /// Sets brightness as a percentage (0–100%).
        /// </summary>
        public void SetBrightnessPercent(int percent)
        {
            int max = GetMaxBrightness();
            int value = (int)(Math.Clamp(percent, 0, 100) / 100.0 * max);
            SetBrightness(value);
        }

        /// <summary>
        /// Gets the current brightness value.
        /// </summary>
        public int GetBrightness()
        {
            return int.Parse(File.ReadAllText(BrightnessPath).Trim());
        }

        /// <summary>
        /// Gets the maximum allowed brightness value.
        /// </summary>
        public int GetMaxBrightness()
        {
            return 0;// int.Parse(File.ReadAllText(MaxBrightnessPath).Trim());
        }
    }
}