namespace TpMartinaGiataganellis
{
    partial class _4_reparto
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
            button2 = new Button();
            dataGridView1 = new DataGridView();
            pedido = new DataGridViewCheckBoxColumn();
            numped = new DataGridViewTextBoxColumn();
            est = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // button2
            // 
            button2.Location = new Point(322, 117);
            button2.Name = "button2";
            button2.Size = new Size(137, 33);
            button2.TabIndex = 5;
            button2.Text = "Pedido entregado";
            button2.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { pedido, numped, est });
            dataGridView1.Location = new Point(235, 190);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowTemplate.Height = 25;
            dataGridView1.Size = new Size(331, 144);
            dataGridView1.TabIndex = 4;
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
            // _4_reparto
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button2);
            Controls.Add(dataGridView1);
            Name = "_4_reparto";
            Text = "_4_reparto";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button button2;
        private DataGridView dataGridView1;
        private DataGridViewCheckBoxColumn pedido;
        private DataGridViewTextBoxColumn numped;
        private DataGridViewTextBoxColumn est;
    }
}