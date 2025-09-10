namespace TpMartinaGiataganellis
{
    partial class _3_paquetes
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
            button1 = new Button();
            dataGridView1 = new DataGridView();
            pedido = new DataGridViewCheckBoxColumn();
            numped = new DataGridViewTextBoxColumn();
            est = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(322, 117);
            button1.Name = "button1";
            button1.Size = new Size(137, 33);
            button1.TabIndex = 3;
            button1.Text = "Pedido preparado";
            button1.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { pedido, numped, est });
            dataGridView1.Location = new Point(235, 190);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowTemplate.Height = 25;
            dataGridView1.Size = new Size(331, 144);
            dataGridView1.TabIndex = 2;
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
            // _3_paquetes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(dataGridView1);
            Name = "_3_paquetes";
            Text = "_3_paquetes";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button button1;
        private DataGridView dataGridView1;
        private DataGridViewCheckBoxColumn pedido;
        private DataGridViewTextBoxColumn numped;
        private DataGridViewTextBoxColumn est;
    }
}