namespace TpMartinaGiataganellis
{
    partial class _2_Pedido_confirmar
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
            dataGridView1 = new DataGridView();
            Numeropedido = new DataGridViewTextBoxColumn();
            Productos = new DataGridViewTextBoxColumn();
            precio = new DataGridViewTextBoxColumn();
            Pedido = new DataGridViewCheckBoxColumn();
            button2 = new Button();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Numeropedido, Productos, precio, Pedido });
            dataGridView1.Location = new Point(187, 170);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowTemplate.Height = 25;
            dataGridView1.Size = new Size(427, 178);
            dataGridView1.TabIndex = 5;
            // 
            // Numeropedido
            // 
            Numeropedido.HeaderText = "Numero de pedido";
            Numeropedido.Name = "Numeropedido";
            // 
            // Productos
            // 
            Productos.HeaderText = "Productos";
            Productos.Name = "Productos";
            // 
            // precio
            // 
            precio.HeaderText = "Valor final del pedido";
            precio.Name = "precio";
            // 
            // Pedido
            // 
            Pedido.HeaderText = "Pedido";
            Pedido.Name = "Pedido";
            // 
            // button2
            // 
            button2.Location = new Point(187, 103);
            button2.Name = "button2";
            button2.Size = new Size(182, 23);
            button2.TabIndex = 4;
            button2.Text = "Aceptar el pedido";
            button2.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(446, 103);
            button1.Name = "button1";
            button1.Size = new Size(168, 23);
            button1.TabIndex = 3;
            button1.Text = "Eliminar pedido";
            button1.UseVisualStyleBackColor = true;
            // 
            // _2_Pedido_confirmar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridView1);
            Controls.Add(button2);
            Controls.Add(button1);
            Name = "_2_Pedido_confirmar";
            Text = "_2_Pedido_confirmar";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Numeropedido;
        private DataGridViewTextBoxColumn Productos;
        private DataGridViewTextBoxColumn precio;
        private DataGridViewCheckBoxColumn Pedido;
        private Button button2;
        private Button button1;
    }
}