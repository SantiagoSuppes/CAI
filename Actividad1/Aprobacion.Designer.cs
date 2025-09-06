namespace Actividad1
{
    partial class Aprobacion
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
            button2 = new Button();
            button1 = new Button();
            comboBox2 = new ComboBox();
            label3 = new Label();
            Items_Cantidad = new ListBox();
            label2 = new Label();
            label1 = new Label();
            comboBox1 = new ComboBox();
            textBox3 = new TextBox();
            label5 = new Label();
            textBox1 = new TextBox();
            label4 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(textBox3);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(button2);
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(comboBox2);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(Items_Cantidad);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(comboBox1);
            groupBox1.Location = new Point(300, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(488, 544);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Buscar Solicitud";
            // 
            // button2
            // 
            button2.Location = new Point(353, 435);
            button2.Name = "button2";
            button2.Size = new Size(97, 45);
            button2.TabIndex = 7;
            button2.Text = "Aprobar";
            button2.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(353, 368);
            button1.Name = "button1";
            button1.Size = new Size(94, 45);
            button1.TabIndex = 6;
            button1.Text = "Rechazar";
            button1.UseVisualStyleBackColor = true;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(178, 61);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(137, 28);
            comboBox2.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(178, 38);
            label3.Name = "label3";
            label3.Size = new Size(72, 20);
            label3.TabIndex = 4;
            label3.Text = "N. Legajo";
            // 
            // Items_Cantidad
            // 
            Items_Cantidad.FormattingEnabled = true;
            Items_Cantidad.Location = new Point(15, 129);
            Items_Cantidad.Name = "Items_Cantidad";
            Items_Cantidad.Size = new Size(299, 364);
            Items_Cantidad.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 106);
            label2.Name = "label2";
            label2.Size = new Size(157, 20);
            label2.TabIndex = 2;
            label2.Text = "Solicitud seleccionada";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 38);
            label1.Name = "label1";
            label1.Size = new Size(106, 20);
            label1.TabIndex = 1;
            label1.Text = "N. de Solicitud";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(15, 61);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(137, 28);
            comboBox1.TabIndex = 0;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(336, 224);
            textBox3.Name = "textBox3";
            textBox3.PlaceholderText = "17/08/2005";
            textBox3.ReadOnly = true;
            textBox3.Size = new Size(125, 27);
            textBox3.TabIndex = 12;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(333, 201);
            label5.Name = "label5";
            label5.Size = new Size(128, 20);
            label5.TabIndex = 11;
            label5.Text = "Fecha de solicitud";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(336, 152);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "500265";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 14;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(336, 129);
            label4.Name = "label4";
            label4.Size = new Size(72, 20);
            label4.TabIndex = 13;
            label4.Text = "N. Legajo";
            // 
            // Aprobacion
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(939, 690);
            Controls.Add(groupBox1);
            Name = "Aprobacion";
            Text = "Aprobacion";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private ComboBox comboBox1;
        private Label label1;
        private ComboBox comboBox2;
        private Label label3;
        private ListBox Items_Cantidad;
        private Label label2;
        private Button button2;
        private Button button1;
        private TextBox textBox3;
        private Label label5;
        private TextBox textBox1;
        private Label label4;
    }
}