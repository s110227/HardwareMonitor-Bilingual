namespace HardwareMonitor
{
    partial class Form1
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lbl_cpu = new System.Windows.Forms.Label();
            this.lbl_ram = new System.Windows.Forms.Label();
            this.lbl_disk = new System.Windows.Forms.Label();
            this.pb_disk = new System.Windows.Forms.ProgressBar();
            this.timer_update = new System.Windows.Forms.Timer(this.components);
            this.pb_ram = new System.Windows.Forms.ProgressBar();
            this.pb_cpu = new System.Windows.Forms.ProgressBar();
            this.btn_lang = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbl_cpu
            // 
            this.lbl_cpu.AutoSize = true;
            this.lbl_cpu.Font = new System.Drawing.Font("微軟正黑體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lbl_cpu.Location = new System.Drawing.Point(44, 64);
            this.lbl_cpu.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_cpu.Name = "lbl_cpu";
            this.lbl_cpu.Size = new System.Drawing.Size(73, 19);
            this.lbl_cpu.TabIndex = 0;
            this.lbl_cpu.Text = "CPU 溫度";
            // 
            // lbl_ram
            // 
            this.lbl_ram.AutoSize = true;
            this.lbl_ram.Font = new System.Drawing.Font("微軟正黑體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lbl_ram.Location = new System.Drawing.Point(44, 104);
            this.lbl_ram.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_ram.Name = "lbl_ram";
            this.lbl_ram.Size = new System.Drawing.Size(91, 19);
            this.lbl_ram.TabIndex = 1;
            this.lbl_ram.Text = "RAM Usage";
            // 
            // lbl_disk
            // 
            this.lbl_disk.AutoSize = true;
            this.lbl_disk.Font = new System.Drawing.Font("微軟正黑體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lbl_disk.Location = new System.Drawing.Point(44, 144);
            this.lbl_disk.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_disk.Name = "lbl_disk";
            this.lbl_disk.Size = new System.Drawing.Size(99, 19);
            this.lbl_disk.TabIndex = 2;
            this.lbl_disk.Text = "硬碟剩餘空間";
            // 
            // pb_disk
            // 
            this.pb_disk.Location = new System.Drawing.Point(260, 144);
            this.pb_disk.Margin = new System.Windows.Forms.Padding(4);
            this.pb_disk.Name = "pb_disk";
            this.pb_disk.Size = new System.Drawing.Size(133, 29);
            this.pb_disk.TabIndex = 4;
            // 
            // timer_update
            // 
            this.timer_update.Enabled = true;
            this.timer_update.Interval = 1000;
            // 
            // pb_ram
            // 
            this.pb_ram.Location = new System.Drawing.Point(260, 104);
            this.pb_ram.Margin = new System.Windows.Forms.Padding(4);
            this.pb_ram.Name = "pb_ram";
            this.pb_ram.Size = new System.Drawing.Size(133, 29);
            this.pb_ram.TabIndex = 5;
            // 
            // pb_cpu
            // 
            this.pb_cpu.Location = new System.Drawing.Point(260, 64);
            this.pb_cpu.Margin = new System.Windows.Forms.Padding(4);
            this.pb_cpu.Name = "pb_cpu";
            this.pb_cpu.Size = new System.Drawing.Size(133, 29);
            this.pb_cpu.TabIndex = 3;
            // 
            // btn_lang
            // 
            this.btn_lang.Location = new System.Drawing.Point(42, 23);
            this.btn_lang.Name = "btn_lang";
            this.btn_lang.Size = new System.Drawing.Size(93, 23);
            this.btn_lang.TabIndex = 6;
            this.btn_lang.Text = "語言切換";
            this.btn_lang.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1067, 562);
            this.Controls.Add(this.btn_lang);
            this.Controls.Add(this.pb_ram);
            this.Controls.Add(this.pb_disk);
            this.Controls.Add(this.pb_cpu);
            this.Controls.Add(this.lbl_disk);
            this.Controls.Add(this.lbl_ram);
            this.Controls.Add(this.lbl_cpu);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_cpu;
        private System.Windows.Forms.Label lbl_ram;
        private System.Windows.Forms.Label lbl_disk;
        private System.Windows.Forms.ProgressBar pb_disk;
        private System.Windows.Forms.Timer timer_update;
        private System.Windows.Forms.ProgressBar pb_ram;
        private System.Windows.Forms.ProgressBar pb_cpu;
        private System.Windows.Forms.Button btn_lang;
    }
}

