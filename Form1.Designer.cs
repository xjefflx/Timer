namespace TIMER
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
            components = new System.ComponentModel.Container();
            btnIniciar = new Button();
            btnDetener = new Button();
            lblTiempo = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            btnReiniciar = new Button();
            label1 = new Label();
            txtSegundos = new TextBox();
            SuspendLayout();
            // 
            // btnIniciar
            // 
            btnIniciar.BackColor = Color.ForestGreen;
            btnIniciar.FlatStyle = FlatStyle.Flat;
            btnIniciar.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnIniciar.ForeColor = Color.White;
            btnIniciar.Location = new Point(50, 175);
            btnIniciar.Name = "btnIniciar";
            btnIniciar.Size = new Size(120, 40);
            btnIniciar.TabIndex = 0;
            btnIniciar.Text = "Iniciar";
            btnIniciar.UseVisualStyleBackColor = false;
            btnIniciar.Click += btnIniciar_Click;
            // 
            // btnDetener
            // 
            btnDetener.BackColor = Color.LightGray;
            btnDetener.FlatStyle = FlatStyle.Flat;
            btnDetener.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDetener.Location = new Point(190, 175);
            btnDetener.Name = "btnDetener";
            btnDetener.Size = new Size(120, 40);
            btnDetener.TabIndex = 1;
            btnDetener.Text = "Detener";
            btnDetener.UseVisualStyleBackColor = false;
            btnDetener.Click += btnDetener_Click;
            // 
            // lblTiempo
            // 
            lblTiempo.Font = new Font("Segoe UI", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTiempo.ForeColor = Color.ForestGreen;
            lblTiempo.Location = new Point(20, 40);
            lblTiempo.Name = "lblTiempo";
            lblTiempo.Size = new Size(320, 100);
            lblTiempo.TabIndex = 2;
            lblTiempo.Text = "10";
            lblTiempo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // timer1
            // 
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // btnReiniciar
            // 
            btnReiniciar.BackColor = Color.ForestGreen;
            btnReiniciar.FlatStyle = FlatStyle.Flat;
            btnReiniciar.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReiniciar.ForeColor = Color.White;
            btnReiniciar.Location = new Point(50, 259);
            btnReiniciar.Name = "btnReiniciar";
            btnReiniciar.Size = new Size(260, 40);
            btnReiniciar.TabIndex = 3;
            btnReiniciar.Text = "Reiniciar";
            btnReiniciar.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(50, 229);
            label1.Name = "label1";
            label1.Size = new Size(70, 15);
            label1.TabIndex = 4;
            label1.Text = "SEGUNDOS:";
            // 
            // txtSegundos
            // 
            txtSegundos.Location = new Point(140, 226);
            txtSegundos.Name = "txtSegundos";
            txtSegundos.Size = new Size(95, 23);
            txtSegundos.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(373, 340);
            Controls.Add(txtSegundos);
            Controls.Add(label1);
            Controls.Add(btnReiniciar);
            Controls.Add(lblTiempo);
            Controls.Add(btnDetener);
            Controls.Add(btnIniciar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cuenta regresiva";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnIniciar;
        private Button btnDetener;
        private Label lblTiempo;
        private System.Windows.Forms.Timer timer1;
        private Button btnReiniciar;
        private Label label1;
        private TextBox txtSegundos;
    }
}