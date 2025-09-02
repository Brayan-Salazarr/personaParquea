namespace parqueadero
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
            lbTitulo = new Label();
            tbNombre = new TextBox();
            btnGuardar = new Button();
            lbNombre = new Label();
            lbTelefono = new Label();
            tbTelefono = new TextBox();
            lbDocumento = new Label();
            tbDocumento = new TextBox();
            btnVer = new Button();
            SuspendLayout();
            // 
            // lbTitulo
            // 
            lbTitulo.AutoSize = true;
            lbTitulo.Font = new Font("Segoe UI", 20F);
            lbTitulo.Location = new Point(278, 22);
            lbTitulo.Name = "lbTitulo";
            lbTitulo.Size = new Size(211, 46);
            lbTitulo.TabIndex = 0;
            lbTitulo.Text = "Parqueadero";
            // 
            // tbNombre
            // 
            tbNombre.Location = new Point(278, 122);
            tbNombre.Multiline = true;
            tbNombre.Name = "tbNombre";
            tbNombre.Size = new Size(232, 34);
            tbNombre.TabIndex = 1;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(254, 363);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(106, 44);
            btnGuardar.TabIndex = 2;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // lbNombre
            // 
            lbNombre.AutoSize = true;
            lbNombre.Location = new Point(278, 90);
            lbNombre.Name = "lbNombre";
            lbNombre.Size = new Size(64, 20);
            lbNombre.TabIndex = 3;
            lbNombre.Text = "Nombre";
            // 
            // lbTelefono
            // 
            lbTelefono.AutoSize = true;
            lbTelefono.Location = new Point(278, 182);
            lbTelefono.Name = "lbTelefono";
            lbTelefono.Size = new Size(67, 20);
            lbTelefono.TabIndex = 5;
            lbTelefono.Text = "Telefono";
            // 
            // tbTelefono
            // 
            tbTelefono.Location = new Point(278, 217);
            tbTelefono.Multiline = true;
            tbTelefono.Name = "tbTelefono";
            tbTelefono.Size = new Size(232, 34);
            tbTelefono.TabIndex = 4;
            // 
            // lbDocumento
            // 
            lbDocumento.AutoSize = true;
            lbDocumento.Location = new Point(278, 277);
            lbDocumento.Name = "lbDocumento";
            lbDocumento.Size = new Size(87, 20);
            lbDocumento.TabIndex = 7;
            lbDocumento.Text = "Documento";
            // 
            // tbDocumento
            // 
            tbDocumento.Location = new Point(278, 309);
            tbDocumento.Multiline = true;
            tbDocumento.Name = "tbDocumento";
            tbDocumento.Size = new Size(232, 34);
            tbDocumento.TabIndex = 6;
            // 
            // btnVer
            // 
            btnVer.Location = new Point(439, 363);
            btnVer.Name = "btnVer";
            btnVer.Size = new Size(106, 44);
            btnVer.TabIndex = 8;
            btnVer.Text = "Ver";
            btnVer.UseVisualStyleBackColor = true;
            btnVer.Click += btnVer_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnVer);
            Controls.Add(lbDocumento);
            Controls.Add(tbDocumento);
            Controls.Add(lbTelefono);
            Controls.Add(tbTelefono);
            Controls.Add(lbNombre);
            Controls.Add(btnGuardar);
            Controls.Add(tbNombre);
            Controls.Add(lbTitulo);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbTitulo;
        private TextBox tbNombre;
        private Button btnGuardar;
        private Label lbNombre;
        private Label lbTelefono;
        private TextBox tbTelefono;
        private Label lbDocumento;
        private TextBox tbDocumento;
        private Button btnVer;
    }
}
