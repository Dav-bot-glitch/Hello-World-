namespace WinFormsApp1
{
    partial class Form1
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
            label1 = new Label();
            label2 = new Label();
            HelloWorld = new TextBox();
            btEnviar = new Button();
            flowLayoutPanel1 = new FlowLayoutPanel();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 36F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(27, 9);
            label1.Name = "label1";
            label1.Size = new Size(155, 65);
            label1.TabIndex = 0;
            label1.Text = "name:";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Vineta BT", 72F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(171, 200);
            label2.Name = "label2";
            label2.Size = new Size(990, 129);
            label2.TabIndex = 1;
            label2.Text = "Hello World ";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            label2.UseWaitCursor = true;
            label2.Click += label2_Click;
            // 
            // HelloWorld
            // 
            HelloWorld.Location = new Point(188, 23);
            HelloWorld.Name = "HelloWorld";
            HelloWorld.Size = new Size(100, 23);
            HelloWorld.TabIndex = 2;
            HelloWorld.TextChanged += HelloWorld_TextChanged;
            // 
            // btEnviar
            // 
            btEnviar.Location = new Point(367, 23);
            btEnviar.Name = "btEnviar";
            btEnviar.Size = new Size(75, 23);
            btEnviar.TabIndex = 3;
            btEnviar.Text = "&Enviar";
            btEnviar.UseVisualStyleBackColor = true;
            btEnviar.Click += button1_Click;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Location = new Point(1028, 279);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(25, 37);
            flowLayoutPanel1.TabIndex = 4;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Aqua;
            ClientSize = new Size(1305, 677);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(btEnviar);
            Controls.Add(HelloWorld);
            Controls.Add(label2);
            Controls.Add(label1);
            ForeColor = SystemColors.HotTrack;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox HelloWorld;
        private Button btEnviar;
        private FlowLayoutPanel flowLayoutPanel1;
    }
}
