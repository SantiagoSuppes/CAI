namespace Actividad1
{
    partial class ConfirmacionDeRecepcion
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
            textBox3 = new TextBox();
            label5 = new Label();
            textBox1 = new TextBox();
            label3 = new Label();
            label2 = new Label();
            Items_Cantidad = new ListBox();
            textBox2 = new TextBox();
            label1 = new Label();
            button1 = new Button();
            groupBox1 = new GroupBox();
            button2 = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // textBox3
            // 
            textBox3.Location = new Point(347, 167);
            textBox3.Name = "textBox3";
            textBox3.PlaceholderText = "17/08/2005";
            textBox3.ReadOnly = true;
            textBox3.Size = new Size(125, 27);
            textBox3.TabIndex = 16;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(344, 144);
            label5.Name = "label5";
            label5.Size = new Size(128, 20);
            label5.TabIndex = 15;
            label5.Text = "Fecha de solicitud";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(347, 101);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "500265";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 14;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(347, 78);
            label3.Name = "label3";
            label3.Size = new Size(72, 20);
            label3.TabIndex = 13;
            label3.Text = "N. Legajo";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(43, 55);
            label2.Name = "label2";
            label2.Size = new Size(106, 20);
            label2.TabIndex = 12;
            label2.Text = "N. de Solicitud";
            // 
            // Items_Cantidad
            // 
            Items_Cantidad.FormattingEnabled = true;
            Items_Cantidad.Location = new Point(43, 78);
            Items_Cantidad.Name = "Items_Cantidad";
            Items_Cantidad.Size = new Size(246, 264);
            Items_Cantidad.TabIndex = 11;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(347, 242);
            textBox2.Name = "textBox2";
            textBox2.PlaceholderText = "02/09/2005";
            textBox2.ReadOnly = true;
            textBox2.Size = new Size(125, 27);
            textBox2.TabIndex = 18;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(344, 219);
            label1.Name = "label1";
            label1.Size = new Size(123, 20);
            label1.TabIndex = 17;
            label1.Text = "Fecha de entrega";
            // 
            // button1
            // 
            button1.Location = new Point(97, 368);
            button1.Name = "button1";
            button1.Size = new Size(123, 59);
            button1.TabIndex = 19;
            button1.Text = "Confirmar recepcion";
            button1.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button2);
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(textBox2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(textBox3);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(Items_Cantidad);
            groupBox1.Location = new Point(132, 57);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(520, 463);
            groupBox1.TabIndex = 20;
            groupBox1.TabStop = false;
            groupBox1.Text = "Recepcion de Solicitud";
            // 
            // button2
            // 
            button2.Location = new Point(344, 298);
            button2.Name = "button2";
            button2.Size = new Size(131, 29);
            button2.TabIndex = 20;
            button2.Text = "Reportar error";
            button2.UseVisualStyleBackColor = true;
            // 
            // ConfirmacionDeRecepcion
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 635);
            Controls.Add(groupBox1);
            Name = "ConfirmacionDeRecepcion";
            Text = "ConfirmacionDeRecepcion";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox textBox3;
        private Label label5;
        private TextBox textBox1;
        private Label label3;
        private Label label2;
        private ListBox Items_Cantidad;
        private TextBox textBox2;
        private Label label1;
        private Button button1;
        private GroupBox groupBox1;
        private Button button2;
    }
}