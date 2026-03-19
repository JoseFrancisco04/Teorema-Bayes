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
            txbResult = new TextBox();
            textBox1 = new TextBox();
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
            pPrincipal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)imgIcono).BeginInit();
            SuspendLayout();
            // 
            // pPrincipal
            // 
            pPrincipal.BackColor = Color.FromArgb(192, 255, 255);
            pPrincipal.Controls.Add(txbResult);
            pPrincipal.Controls.Add(textBox1);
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
            pPrincipal.Margin = new Padding(1, 3, 3, 3);
            pPrincipal.Name = "pPrincipal";
            pPrincipal.Size = new Size(1236, 737);
            pPrincipal.TabIndex = 0;
            pPrincipal.Paint += pPrincipal_Paint;
            // 
            // txbResult
            // 
            txbResult.Font = new Font("Yu Gothic UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txbResult.Location = new Point(842, 359);
            txbResult.Name = "txbResult";
            txbResult.Size = new Size(336, 31);
            txbResult.TabIndex = 12;
            txbResult.Text = "Texto con 60% de probabilidad de SPAM";
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.Honeydew;
            textBox1.Location = new Point(809, 455);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(369, 152);
            textBox1.TabIndex = 11;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Mongolian Baiti", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(810, 411);
            label4.Name = "label4";
            label4.Size = new Size(251, 30);
            label4.TabIndex = 10;
            label4.Text = "Detalles del mensaje:";
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Location = new Point(0, 715);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1236, 22);
            statusStrip1.TabIndex = 8;
            statusStrip1.Text = "statusStrip1";
            // 
            // proBarra
            // 
            proBarra.Location = new Point(894, 313);
            proBarra.Name = "proBarra";
            proBarra.Size = new Size(203, 29);
            proBarra.TabIndex = 7;
            proBarra.Click += proBarra_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Yu Gothic UI Semibold", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(874, 279);
            label2.Name = "label2";
            label2.Size = new Size(232, 31);
            label2.TabIndex = 5;
            label2.Text = "Analizando el texto...";
            // 
            // imgIcono
            // 
            imgIcono.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            imgIcono.ErrorImage = (Image)resources.GetObject("imgIcono.ErrorImage");
            imgIcono.Image = (Image)resources.GetObject("imgIcono.Image");
            imgIcono.InitialImage = (Image)resources.GetObject("imgIcono.InitialImage");
            imgIcono.Location = new Point(863, 115);
            imgIcono.Name = "imgIcono";
            imgIcono.Size = new Size(256, 138);
            imgIcono.SizeMode = PictureBoxSizeMode.StretchImage;
            imgIcono.TabIndex = 4;
            imgIcono.TabStop = false;
            imgIcono.WaitOnLoad = true;
            imgIcono.Click += imgIcono_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(182, 225, 172);
            button1.Font = new Font("Yu Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(467, 629);
            button1.Name = "button1";
            button1.Size = new Size(224, 51);
            button1.TabIndex = 3;
            button1.Text = "Comprobar si es spam";
            button1.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Mongolian Baiti", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(76, 67);
            label1.Name = "label1";
            label1.Size = new Size(285, 36);
            label1.TabIndex = 2;
            label1.Text = "Ingresa un mensaje:";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Stencil", 28.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(376, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(461, 56);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Teorema de Bayes";
            // 
            // txtMessage
            // 
            txtMessage.Location = new Point(76, 115);
            txtMessage.Margin = new Padding(1, 3, 3, 3);
            txtMessage.Multiline = true;
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(640, 492);
            txtMessage.TabIndex = 0;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1236, 737);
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
        private TextBox textBox1;
        private Label label4;
        private TextBox txbResult;
    }
}
