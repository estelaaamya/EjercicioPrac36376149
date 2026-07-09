namespace EjercicioPrac36376149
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
            txtCliente = new TextBox();
            txtTotal = new TextBox();
            txtMetros = new TextBox();
            txtPrecio = new TextBox();
            dgvPresupuestos = new DataGridView();
            btnAgregar = new Button();
            btnModificar = new Button();
            btnEliminar = new Button();
            btnCalcular = new Button();
            btnGuardar = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPresupuestos).BeginInit();
            SuspendLayout();
            // 
            // txtCliente
            // 
            txtCliente.BackColor = Color.DarkSlateGray;
            txtCliente.ForeColor = Color.FromArgb(255, 128, 0);
            txtCliente.Location = new Point(68, 106);
            txtCliente.Name = "txtCliente";
            txtCliente.Size = new Size(125, 27);
            txtCliente.TabIndex = 0;
            // 
            // txtTotal
            // 
            txtTotal.BackColor = Color.DarkSlateGray;
            txtTotal.ForeColor = Color.FromArgb(255, 128, 0);
            txtTotal.Location = new Point(375, 106);
            txtTotal.Name = "txtTotal";
            txtTotal.Size = new Size(125, 27);
            txtTotal.TabIndex = 1;
            // 
            // txtMetros
            // 
            txtMetros.BackColor = Color.DarkSlateGray;
            txtMetros.ForeColor = Color.FromArgb(255, 128, 0);
            txtMetros.Location = new Point(526, 106);
            txtMetros.Name = "txtMetros";
            txtMetros.Size = new Size(125, 27);
            txtMetros.TabIndex = 2;
            // 
            // txtPrecio
            // 
            txtPrecio.BackColor = Color.DarkSlateGray;
            txtPrecio.ForeColor = Color.FromArgb(255, 128, 0);
            txtPrecio.Location = new Point(218, 106);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(125, 27);
            txtPrecio.TabIndex = 3;
            // 
            // dgvPresupuestos
            // 
            dgvPresupuestos.BackgroundColor = Color.DarkSlateGray;
            dgvPresupuestos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPresupuestos.Location = new Point(46, 164);
            dgvPresupuestos.Name = "dgvPresupuestos";
            dgvPresupuestos.RowHeadersWidth = 51;
            dgvPresupuestos.Size = new Size(689, 222);
            dgvPresupuestos.TabIndex = 4;
            dgvPresupuestos.CellContentClick += dgvPresupuestos_CellContentClick;
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.FromArgb(255, 128, 0);
            btnAgregar.Font = new Font("MV Boli", 9F, FontStyle.Bold);
            btnAgregar.ForeColor = SystemColors.ActiveCaptionText;
            btnAgregar.Location = new Point(294, 392);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(94, 46);
            btnAgregar.TabIndex = 5;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnModificar
            // 
            btnModificar.BackColor = Color.FromArgb(255, 128, 0);
            btnModificar.Font = new Font("MV Boli", 9F, FontStyle.Bold);
            btnModificar.ForeColor = SystemColors.ActiveCaptionText;
            btnModificar.Location = new Point(161, 392);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(94, 46);
            btnModificar.TabIndex = 6;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = false;
            btnModificar.Click += btnModificar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(255, 128, 0);
            btnEliminar.Font = new Font("MV Boli", 9F, FontStyle.Bold);
            btnEliminar.ForeColor = SystemColors.ActiveCaptionText;
            btnEliminar.Location = new Point(557, 392);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(94, 46);
            btnEliminar.TabIndex = 7;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnCalcular
            // 
            btnCalcular.BackColor = Color.FromArgb(255, 128, 0);
            btnCalcular.Font = new Font("MV Boli", 9F, FontStyle.Bold);
            btnCalcular.ForeColor = SystemColors.ActiveCaptionText;
            btnCalcular.Location = new Point(46, 392);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(94, 46);
            btnCalcular.TabIndex = 8;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = false;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(255, 128, 0);
            btnGuardar.Font = new Font("MV Boli", 9F, FontStyle.Bold);
            btnGuardar.ForeColor = SystemColors.ActiveCaptionText;
            btnGuardar.Location = new Point(427, 392);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(94, 46);
            btnGuardar.TabIndex = 9;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Showcard Gothic", 9F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(255, 128, 0);
            label1.Location = new Point(99, 65);
            label1.Name = "label1";
            label1.Size = new Size(74, 18);
            label1.TabIndex = 10;
            label1.Text = "Cliente";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Showcard Gothic", 9F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(255, 128, 0);
            label2.Location = new Point(417, 65);
            label2.Name = "label2";
            label2.Size = new Size(59, 18);
            label2.TabIndex = 11;
            label2.Text = "Total";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Showcard Gothic", 9F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(255, 128, 0);
            label3.Location = new Point(569, 65);
            label3.Name = "label3";
            label3.Size = new Size(74, 18);
            label3.TabIndex = 12;
            label3.Text = "Metros";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Showcard Gothic", 9F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(255, 128, 0);
            label4.Location = new Point(251, 65);
            label4.Name = "label4";
            label4.Size = new Size(68, 18);
            label4.TabIndex = 13;
            label4.Text = "Precio";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Snap ITC", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(255, 128, 0);
            label5.Location = new Point(251, 9);
            label5.Name = "label5";
            label5.Size = new Size(295, 36);
            label5.TabIndex = 14;
            label5.Text = "La Brocha Gorda";
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(255, 128, 0);
            button1.Font = new Font("MV Boli", 9F, FontStyle.Bold);
            button1.ForeColor = SystemColors.ActiveCaptionText;
            button1.Location = new Point(352, 483);
            button1.Name = "button1";
            button1.Size = new Size(94, 38);
            button1.TabIndex = 15;
            button1.Text = "Salir";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSlateGray;
            ClientSize = new Size(800, 627);
            Controls.Add(button1);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnGuardar);
            Controls.Add(btnCalcular);
            Controls.Add(btnEliminar);
            Controls.Add(btnModificar);
            Controls.Add(btnAgregar);
            Controls.Add(dgvPresupuestos);
            Controls.Add(txtPrecio);
            Controls.Add(txtMetros);
            Controls.Add(txtTotal);
            Controls.Add(txtCliente);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPresupuestos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCliente;
        private TextBox txtTotal;
        private TextBox txtMetros;
        private TextBox txtPrecio;
        private DataGridView dgvPresupuestos;
        private Button btnAgregar;
        private Button btnModificar;
        private Button btnEliminar;
        private Button btnCalcular;
        private Button btnGuardar;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button button1;
    }
}
