namespace Teorema_Bayes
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            pPrincipal = new Panel();
            btnClear = new Button();
            txbResult = new TextBox();
            txtDetalles = new TextBox();
            label4 = new Label();
            statusStrip1 = new StatusStrip();
            proBarra = new ProgressBar();
            label2 = new Label();
            imgIcono = new PictureBox();
            button1 = new Button();
            label1 = new Label();
            lblTitulo = new Label();
            txtMessage = new TextBox();
            contextMenuStrip1 = new ContextMenuStrip(components);
            timer1 = new System.Windows.Forms.Timer(components);
            pPrincipal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)imgIcono).BeginInit();
            SuspendLayout();
            // 
            // pPrincipal
            // 
            pPrincipal.BackColor = Color.FromArgb(192, 255, 255);
            pPrincipal.Controls.Add(btnClear);
            pPrincipal.Controls.Add(txbResult);
            pPrincipal.Controls.Add(txtDetalles);
            pPrincipal.Controls.Add(label4);
            pPrincipal.Controls.Add(statusStrip1);
            pPrincipal.Controls.Add(proBarra);
            pPrincipal.Controls.Add(label2);
            pPrincipal.Controls.Add(imgIcono);
            pPrincipal.Controls.Add(button1);
            pPrincipal.Controls.Add(label1);
            pPrincipal.Controls.Add(lblTitulo);
            pPrincipal.Controls.Add(txtMessage);
            pPrincipal.Dock = DockStyle.Fill;
            pPrincipal.Location = new Point(0, 0);
            pPrincipal.Margin = new Padding(1, 4, 4, 4);
            pPrincipal.Name = "pPrincipal";
            pPrincipal.Size = new Size(1545, 921);
            pPrincipal.TabIndex = 0;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(255, 192, 128);
            btnClear.Font = new Font("Yu Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.Location = new Point(155, 789);
            btnClear.Margin = new Padding(4);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(280, 64);
            btnClear.TabIndex = 13;
            btnClear.Text = "Limpiar";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // txbResult
            // 
            txbResult.Enabled = false;
            txbResult.Font = new Font("Mongolian Baiti", 11F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            txbResult.Location = new Point(1006, 449);
            txbResult.Margin = new Padding(4);
            txbResult.Name = "txbResult";
            txbResult.Size = new Size(465, 33);
            txbResult.TabIndex = 12;
            // 
            // txtDetalles
            // 
            txtDetalles.BackColor = Color.Honeydew;
            txtDetalles.Enabled = false;
            txtDetalles.Font = new Font("Mongolian Baiti", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtDetalles.Location = new Point(962, 569);
            txtDetalles.Margin = new Padding(4);
            txtDetalles.Multiline = true;
            txtDetalles.Name = "txtDetalles";
            txtDetalles.Size = new Size(560, 256);
            txtDetalles.TabIndex = 11;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Mongolian Baiti", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(962, 512);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(300, 35);
            label4.TabIndex = 10;
            label4.Text = "Detalles del mensaje:";
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Location = new Point(0, 899);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Padding = new Padding(1, 0, 18, 0);
            statusStrip1.Size = new Size(1545, 22);
            statusStrip1.TabIndex = 8;
            statusStrip1.Text = "statusStrip1";
            // 
            // proBarra
            // 
            proBarra.Location = new Point(1092, 391);
            proBarra.Margin = new Padding(4);
            proBarra.Name = "proBarra";
            proBarra.Size = new Size(297, 36);
            proBarra.TabIndex = 7;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Yu Gothic UI Semibold", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(1092, 349);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(284, 38);
            label2.TabIndex = 5;
            label2.Text = "Analizando el texto...";
            // 
            // imgIcono
            // 
            imgIcono.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            imgIcono.ErrorImage = (Image)resources.GetObject("imgIcono.ErrorImage");
            imgIcono.Image = (Image)resources.GetObject("imgIcono.Image");
            imgIcono.InitialImage = (Image)resources.GetObject("imgIcono.InitialImage");
            imgIcono.Location = new Point(1079, 144);
            imgIcono.Margin = new Padding(4);
            imgIcono.Name = "imgIcono";
            imgIcono.Size = new Size(320, 172);
            imgIcono.SizeMode = PictureBoxSizeMode.StretchImage;
            imgIcono.TabIndex = 4;
            imgIcono.TabStop = false;
            imgIcono.WaitOnLoad = true;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(182, 225, 172);
            button1.Font = new Font("Yu Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(525, 789);
            button1.Margin = new Padding(4);
            button1.Name = "button1";
            button1.Size = new Size(280, 64);
            button1.TabIndex = 3;
            button1.Text = "Comprobar si es spam";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Mongolian Baiti", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(95, 84);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(340, 43);
            label1.TabIndex = 2;
            label1.Text = "Ingresa un mensaje:";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Stencil", 28.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(559, 9);
            lblTitulo.Margin = new Padding(4, 0, 4, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(555, 68);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Teorema de Bayes";
            // 
            // txtMessage
            // 
            txtMessage.Font = new Font("Mongolian Baiti", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMessage.Location = new Point(95, 144);
            txtMessage.Margin = new Padding(1, 4, 4, 4);
            txtMessage.Multiline = true;
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(799, 614);
            txtMessage.TabIndex = 0;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // timer1
            // 
            timer1.Interval = 50;
            timer1.Tick += timer1_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1545, 921);
            Controls.Add(pPrincipal);
            Margin = new Padding(2);
            Name = "Form1";
            Text = "Form1";
            pPrincipal.ResumeLayout(false);
            pPrincipal.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)imgIcono).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pPrincipal;
        private TextBox txtMessage;
        private Label label1;
        private Label lblTitulo;
        private Button button1;
        private PictureBox imgIcono;
        private Label label2;
        private ProgressBar proBarra;
        private StatusStrip statusStrip1;
        private ContextMenuStrip contextMenuStrip1;
        private TextBox txtDetalles;
        private Label label4;
        private TextBox txbResult;
        private Button btnClear;
        private System.Windows.Forms.Timer timer1;
    }
}
