namespace SerialReader
{
    partial class FrmInicial
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            GBPort = new GroupBox();
            label2 = new Label();
            CBBauldRate = new ComboBox();
            btnConnect = new Button();
            CBPort = new ComboBox();
            label1 = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            GBPort.SuspendLayout();
            SuspendLayout();
            // 
            // GBPort
            // 
            GBPort.Controls.Add(label2);
            GBPort.Controls.Add(CBBauldRate);
            GBPort.Controls.Add(btnConnect);
            GBPort.Controls.Add(CBPort);
            GBPort.Controls.Add(label1);
            GBPort.Location = new Point(20, 10);
            GBPort.Name = "GBPort";
            GBPort.Size = new Size(365, 145);
            GBPort.TabIndex = 0;
            GBPort.TabStop = false;
            GBPort.Text = "Configurar porta";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 79);
            label2.Name = "label2";
            label2.Size = new Size(73, 20);
            label2.TabIndex = 4;
            label2.Text = "Bauldrate";
            // 
            // CBBauldRate
            // 
            CBBauldRate.FormattingEnabled = true;
            CBBauldRate.Location = new Point(6, 102);
            CBBauldRate.Name = "CBBauldRate";
            CBBauldRate.Size = new Size(219, 28);
            CBBauldRate.TabIndex = 3;
            // 
            // btnConnect
            // 
            btnConnect.Location = new Point(250, 100);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(94, 30);
            btnConnect.TabIndex = 2;
            btnConnect.Text = "Conectar";
            btnConnect.UseVisualStyleBackColor = true;
            btnConnect.Click += btnConnect_Click;
            // 
            // CBPort
            // 
            CBPort.FormattingEnabled = true;
            CBPort.Location = new Point(6, 46);
            CBPort.Name = "CBPort";
            CBPort.Size = new Size(339, 28);
            CBPort.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 23);
            label1.Name = "label1";
            label1.Size = new Size(43, 20);
            label1.TabIndex = 0;
            label1.Text = "Porta";
            // 
            // button1
            // 
            button1.Location = new Point(26, 178);
            button1.Name = "button1";
            button1.Size = new Size(100, 35);
            button1.TabIndex = 1;
            button1.Text = "Refresh";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(264, 178);
            button2.Name = "button2";
            button2.Size = new Size(100, 35);
            button2.TabIndex = 2;
            button2.Text = "Gráfico";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(145, 178);
            button3.Name = "button3";
            button3.Size = new Size(100, 35);
            button3.TabIndex = 2;
            button3.Text = "Dados";
            button3.UseVisualStyleBackColor = true;
            // 
            // FrmInicial
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(403, 268);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(GBPort);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FrmInicial";
            Text = "Tela Inicial";
            Load += FrmInicial_Load;
            GBPort.ResumeLayout(false);
            GBPort.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox GBPort;
        private ComboBox CBPort;
        private Label label1;
        private ComboBox CBBauldRate;
        private Button btnConnect;
        private Button button1;
        private Button button2;
        private Button button3;
        private Label label2;
    }
}
