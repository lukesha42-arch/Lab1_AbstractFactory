namespace Lab1_AbstractFactory
{
    partial class MainForm
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Clean up any resources being used.</summary>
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
            this.lbLog = new System.Windows.Forms.ListBox();
            this.panelTop = new System.Windows.Forms.FlowLayoutPanel();
            this.lblRegion = new System.Windows.Forms.Label();
            this.cbRegion = new System.Windows.Forms.ComboBox();
            this.btnCreate = new System.Windows.Forms.Button();
            this.btnDay = new System.Windows.Forms.Button();
            this.panelTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbLog
            // 
            this.lbLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbLog.FormattingEnabled = true;
            this.lbLog.HorizontalScrollbar = true;
            this.lbLog.ItemHeight = 15;
            this.lbLog.Name = "lbLog";
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.lblRegion);
            this.panelTop.Controls.Add(this.cbRegion);
            this.panelTop.Controls.Add(this.btnCreate);
            this.panelTop.Controls.Add(this.btnDay);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Name = "panelTop";
            this.panelTop.Padding = new System.Windows.Forms.Padding(6);
            this.panelTop.Size = new System.Drawing.Size(800, 40);
            // 
            // lblRegion
            // 
            this.lblRegion.AutoSize = true;
            this.lblRegion.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this.lblRegion.Name = "lblRegion";
            this.lblRegion.Text = "Регіон (фабрика):";
            // 
            // cbRegion
            // 
            this.cbRegion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbRegion.FormattingEnabled = true;
            this.cbRegion.Name = "cbRegion";
            this.cbRegion.Size = new System.Drawing.Size(200, 23);
            // 
            // btnCreate
            // 
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(150, 27);
            this.btnCreate.Text = "Створити тварин";
            this.btnCreate.UseVisualStyleBackColor = true;
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // 
            // btnDay
            // 
            this.btnDay.Enabled = false;
            this.btnDay.Name = "btnDay";
            this.btnDay.Size = new System.Drawing.Size(150, 27);
            this.btnDay.Text = "Прожити день";
            this.btnDay.UseVisualStyleBackColor = true;
            this.btnDay.Click += new System.EventHandler(this.btnDay_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(700, 420);
            this.Controls.Add(this.lbLog);
            this.Controls.Add(this.panelTop);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Лаб. 1 — Абстрактна фабрика тварин";
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ListBox lbLog;
        private System.Windows.Forms.FlowLayoutPanel panelTop;
        private System.Windows.Forms.Label lblRegion;
        private System.Windows.Forms.ComboBox cbRegion;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.Button btnDay;
    }
}
