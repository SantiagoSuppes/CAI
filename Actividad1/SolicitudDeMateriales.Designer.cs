namespace Actividad1
{
    partial class SolicitudDeMateriales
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
            label1 = new Label();
            groupBox1 = new GroupBox();
            button1 = new Button();
            label3 = new Label();
            comboBox2 = new ComboBox();
            comboBox1 = new ComboBox();
            label2 = new Label();
            Items_Cantidad = new ListBox();
            label4 = new Label();
            button2 = new Button();
            button3 = new Button();
            textBox2 = new TextBox();
            label5 = new Label();
            label6 = new Label();
            textBox3 = new TextBox();
            textBox1 = new TextBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(316, 52);
            label1.Name = "label1";
            label1.Size = new Size(104, 20);
            label1.TabIndex = 0;
            label1.Text = "N. de solicitud";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(comboBox2);
            groupBox1.Controls.Add(comboBox1);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(320, 126);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(427, 171);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Agregar Item";
            // 
            // button1
            // 
            button1.Location = new Point(99, 108);
            button1.Name = "button1";
            button1.Size = new Size(242, 32);
            button1.TabIndex = 4;
            button1.Text = "Agregar";
            button1.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(249, 35);
            label3.Name = "label3";
            label3.Size = new Size(69, 20);
            label3.TabIndex = 3;
            label3.Text = "Cantidad";
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Items.AddRange(new object[] { "1", "2", "3", "4", "5", "6" });
            comboBox2.Location = new Point(249, 58);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(151, 28);
            comboBox2.TabIndex = 2;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Lapiz", "Tijera", "Birome", "Cuaderno", "Otro" });
            comboBox1.Location = new Point(31, 58);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(151, 28);
            comboBox1.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(31, 35);
            label2.Name = "label2";
            label2.Size = new Size(39, 20);
            label2.TabIndex = 0;
            label2.Text = "Item";
            // 
            // Items_Cantidad
            // 
            Items_Cantidad.AccessibleDescription = "Lista que contiene los Items de la solicitud";
            Items_Cantidad.AccessibleName = "Lista de Items";
            Items_Cantidad.FormattingEnabled = true;
            Items_Cantidad.Location = new Point(320, 352);
            Items_Cantidad.Name = "Items_Cantidad";
            Items_Cantidad.Size = new Size(427, 284);
            Items_Cantidad.TabIndex = 3;
            Items_Cantidad.Tag = "";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(321, 324);
            label4.Name = "label4";
            label4.Size = new Size(100, 20);
            label4.TabIndex = 4;
            label4.Text = "Lista de Items";
            // 
            // button2
            // 
            button2.Location = new Point(324, 642);
            button2.Name = "button2";
            button2.Size = new Size(117, 29);
            button2.TabIndex = 5;
            button2.Text = "Eliminar Item";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(609, 642);
            button3.Name = "button3";
            button3.Size = new Size(138, 46);
            button3.TabIndex = 6;
            button3.Text = "Enviar Solicitud";
            button3.UseVisualStyleBackColor = true;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(622, 75);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(125, 27);
            textBox2.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(622, 52);
            label5.Name = "label5";
            label5.Size = new Size(90, 20);
            label5.TabIndex = 8;
            label5.Text = "Destinatario";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(465, 52);
            label6.Name = "label6";
            label6.Size = new Size(72, 20);
            label6.TabIndex = 9;
            label6.Text = "N. Legajo";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(465, 75);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(125, 27);
            textBox3.TabIndex = 10;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(316, 75);
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 11;
            textBox1.Text = "123456";
            // 
            // SolicitudDeMateriales
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1070, 792);
            Controls.Add(textBox1);
            Controls.Add(textBox3);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(textBox2);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(label4);
            Controls.Add(Items_Cantidad);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Name = "SolicitudDeMateriales";
            Text = "Solicitud de Materiales";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox groupBox1;
        private Button button1;
        private Label label3;
        private ComboBox comboBox2;
        private ComboBox comboBox1;
        private Label label2;
        public ListBox Items_Cantidad;
        private Label label4;
        private Button button2;
        private Button button3;
        private TextBox textBox2;
        private Label label5;
        private Label label6;
        private TextBox textBox3;
        private TextBox textBox1;
    }
}
