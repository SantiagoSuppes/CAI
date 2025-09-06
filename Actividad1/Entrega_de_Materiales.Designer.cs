namespace Actividad1
{
    partial class Entrega_de_Materiales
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
            groupBox1 = new GroupBox();
            label1 = new Label();
            comboBox1 = new ComboBox();
            N_Solicitud = new ListBox();
            label2 = new Label();
            label3 = new Label();
            textBox1 = new TextBox();
            label4 = new Label();
            textBox2 = new TextBox();
            button1 = new Button();
            label5 = new Label();
            textBox3 = new TextBox();
            label6 = new Label();
            Items_Cantidad = new ListBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(Items_Cantidad);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(textBox3);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(textBox2);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(N_Solicitud);
            groupBox1.Controls.Add(comboBox1);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(50, 36);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(482, 626);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Ordenes recibidas";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 46);
            label1.Name = "label1";
            label1.Size = new Size(128, 20);
            label1.TabIndex = 0;
            label1.Text = "Orden de Compra";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(26, 69);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(151, 28);
            comboBox1.TabIndex = 1;
            // 
            // N_Solicitud
            // 
            N_Solicitud.FormattingEnabled = true;
            N_Solicitud.Location = new Point(26, 162);
            N_Solicitud.Name = "N_Solicitud";
            N_Solicitud.Size = new Size(246, 204);
            N_Solicitud.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(26, 139);
            label2.Name = "label2";
            label2.Size = new Size(153, 20);
            label2.TabIndex = 3;
            label2.Text = "Solicitudes a entregar";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(308, 162);
            label3.Name = "label3";
            label3.Size = new Size(72, 20);
            label3.TabIndex = 4;
            label3.Text = "N. Legajo";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(308, 185);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "500265";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(305, 406);
            label4.Name = "label4";
            label4.Size = new Size(123, 20);
            label4.TabIndex = 6;
            label4.Text = "Fecha de entrega";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(308, 429);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(125, 27);
            textBox2.TabIndex = 7;
            // 
            // button1
            // 
            button1.Location = new Point(320, 500);
            button1.Name = "button1";
            button1.Size = new Size(94, 66);
            button1.TabIndex = 8;
            button1.Text = "Entregar";
            button1.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(305, 228);
            label5.Name = "label5";
            label5.Size = new Size(128, 20);
            label5.TabIndex = 9;
            label5.Text = "Fecha de solicitud";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(308, 251);
            textBox3.Name = "textBox3";
            textBox3.PlaceholderText = "17/08/2005";
            textBox3.ReadOnly = true;
            textBox3.Size = new Size(125, 27);
            textBox3.TabIndex = 10;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(26, 382);
            label6.Name = "label6";
            label6.Size = new Size(157, 20);
            label6.TabIndex = 11;
            label6.Text = "Solicitud seleccionada";
            // 
            // Items_Cantidad
            // 
            Items_Cantidad.FormattingEnabled = true;
            Items_Cantidad.Location = new Point(26, 406);
            Items_Cantidad.Name = "Items_Cantidad";
            Items_Cantidad.Size = new Size(246, 204);
            Items_Cantidad.TabIndex = 12;
            // 
            // Entrega_de_Materiales
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(829, 707);
            Controls.Add(groupBox1);
            Name = "Entrega_de_Materiales";
            Text = "Entrega_de_Materiales";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label3;
        private Label label2;
        private ListBox N_Solicitud;
        private ComboBox comboBox1;
        private Label label1;
        private ListBox Items_Cantidad;
        private Label label6;
        private TextBox textBox3;
        private Label label5;
        private Button button1;
        private TextBox textBox2;
        private Label label4;
        private TextBox textBox1;
    }
}