namespace TpMartinaGiataganellis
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
            button3 = new Button();
            button2 = new Button();
            label2 = new Label();
            cuadro = new DataGridView();
            Column1 = new DataGridViewCheckBoxColumn();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            textBox1 = new TextBox();
            dataGridView1 = new DataGridView();
            tp = new DataGridViewTextBoxColumn();
            Cant = new DataGridViewTextBoxColumn();
            Preciop = new DataGridViewTextBoxColumn();
            button1 = new Button();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)cuadro).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // button3
            // 
            button3.Location = new Point(153, 431);
            button3.Name = "button3";
            button3.Size = new Size(136, 29);
            button3.TabIndex = 15;
            button3.Text = "Eliminar item";
            button3.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(153, 494);
            button2.Name = "button2";
            button2.Size = new Size(134, 23);
            button2.TabIndex = 14;
            button2.Text = "Confirmar el pedido";
            button2.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(164, 365);
            label2.Name = "label2";
            label2.Size = new Size(108, 15);
            label2.TabIndex = 13;
            label2.Text = "Carrito de compras";
            // 
            // cuadro
            // 
            cuadro.BackgroundColor = SystemColors.ScrollBar;
            cuadro.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            cuadro.Columns.AddRange(new DataGridViewColumn[] { Column1, dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3 });
            cuadro.Location = new Point(390, 365);
            cuadro.Name = "cuadro";
            cuadro.RowTemplate.Height = 25;
            cuadro.Size = new Size(445, 150);
            cuadro.TabIndex = 12;
            // 
            // Column1
            // 
            Column1.HeaderText = "Item";
            Column1.Name = "Column1";
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "Tipo Producto";
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "Cantidad";
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.HeaderText = "Precio del producto";
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(172, 118);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 11;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { tp, Cant, Preciop });
            dataGridView1.GridColor = SystemColors.ScrollBar;
            dataGridView1.Location = new Point(390, 65);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowTemplate.Height = 25;
            dataGridView1.Size = new Size(343, 150);
            dataGridView1.TabIndex = 10;
            // 
            // tp
            // 
            tp.HeaderText = "Tipo Producto";
            tp.Name = "tp";
            // 
            // Cant
            // 
            Cant.HeaderText = "Cantidad";
            Cant.Name = "Cant";
            // 
            // Preciop
            // 
            Preciop.HeaderText = "Precio del producto";
            Preciop.Name = "Preciop";
            // 
            // button1
            // 
            button1.Location = new Point(183, 166);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 9;
            button1.Text = "Busqueda";
            button1.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(160, 80);
            label1.Name = "label1";
            label1.Size = new Size(127, 15);
            label1.TabIndex = 8;
            label1.Text = "Busqueda de producto";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(965, 625);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(label2);
            Controls.Add(cuadro);
            Controls.Add(textBox1);
            Controls.Add(dataGridView1);
            Controls.Add(button1);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)cuadro).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button3;
        private Button button2;
        private Label label2;
        private DataGridView cuadro;
        private DataGridViewCheckBoxColumn Column1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private TextBox textBox1;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn tp;
        private DataGridViewTextBoxColumn Cant;
        private DataGridViewTextBoxColumn Preciop;
        private Button button1;
        private Label label1;
    }
}