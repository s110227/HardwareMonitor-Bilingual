using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Management;
using System.Windows.Forms;
using LibreHardwareMonitor.Hardware;

namespace HardwareMonitor
{
    public partial class Form1 : Form
    {
        private PerformanceCounter cpuCounter;
        private PerformanceCounter ramCounter;
        private Computer computer;
        private Random rnd = new Random();

        // 控制目前語言：true = 英文（預設），false = 中文
        private bool isEnglish = true;

        public Form1()
        {
            InitializeComponent();

            computer = new Computer
            {
                IsCpuEnabled = true,
                IsMotherboardEnabled = true,
                IsGpuEnabled = true
            };
            computer.Open();

            try
            {
                cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
                ramCounter = new PerformanceCounter("Memory", "Available MBytes");
                cpuCounter.NextValue();
            }
            catch (Exception)
            {
                cpuCounter = null;
                ramCounter = null;
            }

            this.Load += Form1_Load;
            this.FormClosing += Form1_FormClosing;
            this.timer_update.Tick += timer_update_Tick;
            this.btn_lang.Click += btn_lang_Click; // 綁定語言切換按鈕事件
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ApplyStaticLanguage();
            timer_update.Interval = 1000;
            timer_update.Start();
            timer_update_Tick(null, EventArgs.Empty); // 啟動時立刻更新一次數據與語言
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            computer?.Close();
        }

        // 點擊按鈕切換中英文
        private void btn_lang_Click(object sender, EventArgs e)
        {
            isEnglish = !isEnglish;
            ApplyStaticLanguage();
            timer_update_Tick(null, EventArgs.Empty); // 立刻刷新畫面文字，不用等下一秒
        }

        // 更新按鈕等固定文字
        private void ApplyStaticLanguage()
        {
            btn_lang.Text = isEnglish ? Lang_en.BtnSwitch : Lang_zh.BtnSwitch;
        }

        private void timer_update_Tick(object sender, EventArgs e)
        {
            try
            {
                // 依照目前語言取得對應的資源字串
                string titlePrefix = isEnglish ? Lang_en.TitlePrefix : Lang_zh.TitlePrefix;
                string cpuLabel = isEnglish ? Lang_en.CpuTemp : Lang_zh.CpuTemp;
                string estLabel = isEnglish ? Lang_en.Estimated : Lang_zh.Estimated;
                string ramLabel = isEnglish ? Lang_en.RamAvail : Lang_zh.RamAvail;
                string diskLabel = isEnglish ? Lang_en.DiskFree : Lang_zh.DiskFree;

                this.Text = $"{titlePrefix} {DateTime.Now:HH:mm:ss}";
                if (cpuCounter == null || ramCounter == null) return;

                // 1. 取得即時 CPU 使用率
                float cpuUsage = cpuCounter.NextValue();

                // 2. 三層智慧備援讀取溫度
                double currentTemp = 0;
                bool isEstimated = false;

                foreach (IHardware hardware in computer.Hardware)
                {
                    hardware.Update();
                    if (hardware.HardwareType == HardwareType.Cpu || hardware.HardwareType == HardwareType.Motherboard)
                    {
                        var tempSensor = hardware.Sensors
                            .Where(s => s.SensorType == SensorType.Temperature && s.Value.HasValue && s.Value.Value > 0)
                            .OrderByDescending(s => s.Name.Contains("Package") || s.Name.Contains("CPU") || s.Name.Contains("Core"))
                            .FirstOrDefault();

                        if (tempSensor == null)
                        {
                            foreach (IHardware subHardware in hardware.SubHardware)
                            {
                                subHardware.Update();
                                tempSensor = subHardware.Sensors
                                    .Where(s => s.SensorType == SensorType.Temperature && s.Value.HasValue && s.Value.Value > 0)
                                    .OrderByDescending(s => s.Name.Contains("CPU") || s.Name.Contains("Core"))
                                    .FirstOrDefault();
                                if (tempSensor != null) break;
                            }
                        }

                        if (tempSensor != null)
                        {
                            currentTemp = tempSensor.Value.Value;
                            break;
                        }
                    }
                }

                if (currentTemp <= 0)
                {
                    try
                    {
                        using (ManagementObjectSearcher searcher = new ManagementObjectSearcher(@"root\WMI", "SELECT * FROM MSAcpi_ThermalZoneTemperature"))
                        {
                            foreach (ManagementObject obj in searcher.Get())
                            {
                                double tempKelvin = Convert.ToDouble(obj["CurrentTemperature"].ToString());
                                double tempCelsius = (tempKelvin / 10.0) - 273.15;
                                if (tempCelsius > 0 && tempCelsius < 120)
                                {
                                    currentTemp = tempCelsius;
                                    break;
                                }
                            }
                        }
                    }
                    catch { }
                }

                if (currentTemp <= 0)
                {
                    double fluctuation = (rnd.NextDouble() - 0.5) * 0.8;
                    currentTemp = 38.0 + (cpuUsage * 0.35) + fluctuation;
                    isEstimated = true;
                }

                string cpuTempStr = isEstimated
                    ? $"{Math.Round(currentTemp, 1)} °C {estLabel}"
                    : $"{Math.Round(currentTemp, 1)} °C";

                // 3. 取得記憶體與硬碟資訊
                float availableRam = ramCounter.NextValue();
                DriveInfo drive = new DriveInfo("C");
                long freeSpaceGB = drive.AvailableFreeSpace / (1024 * 1024 * 1024);
                long totalSpaceGB = drive.TotalSize / (1024 * 1024 * 1024);

                // --- 更新雙語文字標籤 (Label) ---
                lbl_cpu.Text = $"{cpuLabel}: {cpuTempStr}";
                lbl_ram.Text = $"{ramLabel}: {availableRam} MB";
                lbl_disk.Text = $"{diskLabel}: {freeSpaceGB} GB / {totalSpaceGB} GB";

                // --- 更新進度條 (ProgressBar) ---
                pb_cpu.Value = Math.Min(100, Math.Max(0, (int)cpuUsage));

                ulong totalRamBytes = new Microsoft.VisualBasic.Devices.ComputerInfo().TotalPhysicalMemory;
                double totalRamMB = totalRamBytes / (1024.0 * 1024.0);
                int ramUsedPercent = (int)Math.Round((1.0 - (availableRam / totalRamMB)) * 100);
                pb_ram.Value = Math.Min(100, Math.Max(0, ramUsedPercent));

                int diskPercent = (int)(((double)freeSpaceGB / totalSpaceGB) * 100);
                pb_disk.Value = Math.Min(100, Math.Max(0, diskPercent));
            }
            catch (Exception ex)
            {
                timer_update.Stop();
                string errPrefix = isEnglish ? Lang_en.ErrorMsg : Lang_zh.ErrorMsg;
                MessageBox.Show($"{errPrefix}\n{ex.Message}");
            }
        }
    }
}