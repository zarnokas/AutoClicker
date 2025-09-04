namespace AutoClicker
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.btnSet = new System.Windows.Forms.Button();
            this.btnGet = new System.Windows.Forms.Button();
            this.numInterval = new System.Windows.Forms.NumericUpDown();
            this.btnStart = new System.Windows.Forms.Button();
            this.lblInterval = new System.Windows.Forms.Label();
            this.btnStop = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblPos = new System.Windows.Forms.Label();
            this.timerClick = new System.Windows.Forms.Timer(this.components);
            this.lblDuration = new System.Windows.Forms.Label();
            this.numDuration = new System.Windows.Forms.NumericUpDown();
            this.btnDuration = new System.Windows.Forms.Button();
            this.timerDuration = new System.Windows.Forms.Timer(this.components);
            this.numClickTimes = new System.Windows.Forms.NumericUpDown();
            this.lblClick = new System.Windows.Forms.Label();
            this.btnSetClickCap = new System.Windows.Forms.Button();
            this.btnRemoveDuration = new System.Windows.Forms.Button();
            this.btnRemoveCap = new System.Windows.Forms.Button();
            this.timerFailsafe = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.numInterval)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDuration)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numClickTimes)).BeginInit();
            this.SuspendLayout();
            // 
            // btnSet
            // 
            this.btnSet.Location = new System.Drawing.Point(175, 22);
            this.btnSet.Name = "btnSet";
            this.btnSet.Size = new System.Drawing.Size(75, 23);
            this.btnSet.TabIndex = 0;
            this.btnSet.Text = "Set";
            this.btnSet.UseVisualStyleBackColor = true;
            this.btnSet.Click += new System.EventHandler(this.btnSet_Click);
            // 
            // btnGet
            // 
            this.btnGet.Location = new System.Drawing.Point(12, 70);
            this.btnGet.Name = "btnGet";
            this.btnGet.Size = new System.Drawing.Size(75, 23);
            this.btnGet.TabIndex = 1;
            this.btnGet.Text = "F9";
            this.btnGet.UseVisualStyleBackColor = true;
            this.btnGet.Click += new System.EventHandler(this.btnGet_Click);
            // 
            // numInterval
            // 
            this.numInterval.Location = new System.Drawing.Point(12, 25);
            this.numInterval.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numInterval.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numInterval.Name = "numInterval";
            this.numInterval.Size = new System.Drawing.Size(156, 20);
            this.numInterval.TabIndex = 2;
            this.numInterval.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(93, 70);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(75, 23);
            this.btnStart.TabIndex = 3;
            this.btnStart.Text = "F10";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // lblInterval
            // 
            this.lblInterval.AutoSize = true;
            this.lblInterval.Location = new System.Drawing.Point(12, 9);
            this.lblInterval.Name = "lblInterval";
            this.lblInterval.Size = new System.Drawing.Size(66, 13);
            this.lblInterval.TabIndex = 4;
            this.lblInterval.Text = "Set  interval:";
            // 
            // btnStop
            // 
            this.btnStop.Location = new System.Drawing.Point(174, 70);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(75, 23);
            this.btnStop.TabIndex = 5;
            this.btnStop.Text = "F11";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 54);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 13);
            this.label1.TabIndex = 6;
            this.label1.Text = "Get Position:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(90, 54);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(72, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "Start Clicking:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(171, 54);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(71, 13);
            this.label3.TabIndex = 8;
            this.label3.Text = "Stop clicking:";
            // 
            // lblPos
            // 
            this.lblPos.AutoSize = true;
            this.lblPos.Location = new System.Drawing.Point(12, 96);
            this.lblPos.Name = "lblPos";
            this.lblPos.Size = new System.Drawing.Size(50, 13);
            this.lblPos.TabIndex = 9;
            this.lblPos.Text = "Position: ";
            // 
            // timerClick
            // 
            this.timerClick.Interval = 10;
            this.timerClick.Tick += new System.EventHandler(this.timerClick_Tick);
            // 
            // lblDuration
            // 
            this.lblDuration.AutoSize = true;
            this.lblDuration.Location = new System.Drawing.Point(12, 119);
            this.lblDuration.Name = "lblDuration";
            this.lblDuration.Size = new System.Drawing.Size(53, 13);
            this.lblDuration.TabIndex = 10;
            this.lblDuration.Text = "Duration: ";
            // 
            // numDuration
            // 
            this.numDuration.Location = new System.Drawing.Point(12, 135);
            this.numDuration.Maximum = new decimal(new int[] {
            120,
            0,
            0,
            0});
            this.numDuration.Name = "numDuration";
            this.numDuration.Size = new System.Drawing.Size(120, 20);
            this.numDuration.TabIndex = 11;
            // 
            // btnDuration
            // 
            this.btnDuration.Location = new System.Drawing.Point(138, 132);
            this.btnDuration.Name = "btnDuration";
            this.btnDuration.Size = new System.Drawing.Size(75, 23);
            this.btnDuration.TabIndex = 12;
            this.btnDuration.Text = "Set";
            this.btnDuration.UseVisualStyleBackColor = true;
            this.btnDuration.Click += new System.EventHandler(this.btnDuration_Click);
            // 
            // timerDuration
            // 
            this.timerDuration.Interval = 1000;
            this.timerDuration.Tick += new System.EventHandler(this.timerDuration_Tick);
            // 
            // numClickTimes
            // 
            this.numClickTimes.Location = new System.Drawing.Point(12, 179);
            this.numClickTimes.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.numClickTimes.Name = "numClickTimes";
            this.numClickTimes.Size = new System.Drawing.Size(120, 20);
            this.numClickTimes.TabIndex = 13;
            // 
            // lblClick
            // 
            this.lblClick.AutoSize = true;
            this.lblClick.Location = new System.Drawing.Point(12, 163);
            this.lblClick.Name = "lblClick";
            this.lblClick.Size = new System.Drawing.Size(54, 13);
            this.lblClick.TabIndex = 14;
            this.lblClick.Text = "Click cap:";
            // 
            // btnSetClickCap
            // 
            this.btnSetClickCap.Location = new System.Drawing.Point(138, 176);
            this.btnSetClickCap.Name = "btnSetClickCap";
            this.btnSetClickCap.Size = new System.Drawing.Size(75, 23);
            this.btnSetClickCap.TabIndex = 15;
            this.btnSetClickCap.Text = "Set";
            this.btnSetClickCap.UseVisualStyleBackColor = true;
            this.btnSetClickCap.Click += new System.EventHandler(this.btnSetClickCap_Click);
            // 
            // btnRemoveDuration
            // 
            this.btnRemoveDuration.Location = new System.Drawing.Point(219, 132);
            this.btnRemoveDuration.Name = "btnRemoveDuration";
            this.btnRemoveDuration.Size = new System.Drawing.Size(75, 23);
            this.btnRemoveDuration.TabIndex = 16;
            this.btnRemoveDuration.Text = "Remove";
            this.btnRemoveDuration.UseVisualStyleBackColor = true;
            this.btnRemoveDuration.Click += new System.EventHandler(this.btnRemoveDuration_Click);
            // 
            // btnRemoveCap
            // 
            this.btnRemoveCap.Location = new System.Drawing.Point(219, 176);
            this.btnRemoveCap.Name = "btnRemoveCap";
            this.btnRemoveCap.Size = new System.Drawing.Size(75, 23);
            this.btnRemoveCap.TabIndex = 17;
            this.btnRemoveCap.Text = "Remove";
            this.btnRemoveCap.UseVisualStyleBackColor = true;
            this.btnRemoveCap.Click += new System.EventHandler(this.btnRemoveCap_Click);
            // 
            // timerFailsafe
            // 
            this.timerFailsafe.Interval = 1000;
            this.timerFailsafe.Tick += new System.EventHandler(this.timerFailsafe_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(310, 209);
            this.Controls.Add(this.btnRemoveCap);
            this.Controls.Add(this.btnRemoveDuration);
            this.Controls.Add(this.btnSetClickCap);
            this.Controls.Add(this.lblClick);
            this.Controls.Add(this.numClickTimes);
            this.Controls.Add(this.btnDuration);
            this.Controls.Add(this.numDuration);
            this.Controls.Add(this.lblDuration);
            this.Controls.Add(this.lblPos);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnStop);
            this.Controls.Add(this.lblInterval);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.numInterval);
            this.Controls.Add(this.btnGet);
            this.Controls.Add(this.btnSet);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Name = "Form1";
            this.Text = "AutoClicker";
            ((System.ComponentModel.ISupportInitialize)(this.numInterval)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDuration)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numClickTimes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnSet;
        private System.Windows.Forms.Button btnGet;
        private System.Windows.Forms.NumericUpDown numInterval;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Label lblInterval;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblPos;
        private System.Windows.Forms.Timer timerClick;
        private System.Windows.Forms.Label lblDuration;
        private System.Windows.Forms.NumericUpDown numDuration;
        private System.Windows.Forms.Button btnDuration;
        private System.Windows.Forms.Timer timerDuration;
        private System.Windows.Forms.NumericUpDown numClickTimes;
        private System.Windows.Forms.Label lblClick;
        private System.Windows.Forms.Button btnSetClickCap;
        private System.Windows.Forms.Button btnRemoveDuration;
        private System.Windows.Forms.Button btnRemoveCap;
        private System.Windows.Forms.Timer timerFailsafe;
    }
}

