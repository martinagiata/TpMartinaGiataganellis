namespace TpMartinaGiataganellis
{
    partial class _5_administracion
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
            label1 = new Label();
            button2 = new Button();
            dataGridView1 = new DataGridView();
            pedido = new DataGridViewCheckBoxColumn();
            numped = new DataGridViewTextBoxColumn();
            est = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(346, 99);
            label1.Name = "label1";
            label1.Size = new Size(111, 15);
            label1.TabIndex = 9;
            label1.Text = "Pedidos entregados";
            // 
            // button2
            // 
            button2.Location = new Point(280, 319);
            button2.Name = "button2";
            button2.Size = new Size(249, 33);
            button2.TabIndex = 8;
            button2.Text = "Cambiar estado a \"pedido abonado\"";
            button2.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { pedido, numped, est });
            dataGridView1.Location = new Point(235, 137);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowTemplate.Height = 25;
            dataGridView1.Size = new Size(331, 144);
            dataGridView1.TabIndex = 7;
            // 
            // pedido
            // 
            pedido.HeaderText = "Pedido";
            pedido.Name = "pedido";
            // 
            // numped
            // 
            numped.HeaderText = "Numero de pedido";
            numped.Name = "numped";
            // 
            // est
            // 
            est.HeaderText = "Estado";
            est.Name = "est";
            // 
            // _5_administracion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(button2);
            Controls.Add(dataGridView1);
            Name = "_5_administracion";
            Text = "_5_administracion";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button button2;
        private DataGridView dataGridView1;
        private DataGridViewCheckBoxColumn pedido;
        private DataGridViewTextBoxColumn numped;
        private DataGridViewTextBoxColumn est;
    }
}