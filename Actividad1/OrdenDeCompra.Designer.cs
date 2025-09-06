namespace Actividad1
{
    partial class OrdenDeCompra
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
            button3 = new Button();
            N_Solicitud = new ListBox();
            button2 = new Button();
            Items_Cantidad = new ListBox();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            textBox1 = new TextBox();
            label4 = new Label();
            button1 = new Button();
            label3 = new Label();
            Items_Cantidad_Precio = new ListBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button3);
            groupBox1.Controls.Add(N_Solicitud);
            groupBox1.Controls.Add(button2);
            groupBox1.Controls.Add(Items_Cantidad);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(70, 41);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(642, 492);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Seleccionar Solicitudes";
            // 
            // button3
            // 
            button3.Location = new Point(322, 429);
            button3.Name = "button3";
            button3.Size = new Size(124, 29);
            button3.TabIndex = 17;
            button3.Text = "Enviar a revision";
            button3.UseVisualStyleBackColor = true;
            // 
            // N_Solicitud
            // 
            N_Solicitud.FormattingEnabled = true;
            N_Solicitud.Location = new Point(39, 59);
            N_Solicitud.Name = "N_Solicitud";
            N_Solicitud.Size = new Size(240, 364);
            N_Solicitud.TabIndex = 16;
            // 
            // button2
            // 
            button2.Location = new Point(524, 429);
            button2.Name = "button2";
            button2.Size = new Size(97, 45);
            button2.TabIndex = 15;
            button2.Text = "Agregar";
            button2.UseVisualStyleBackColor = true;
            // 
            // Items_Cantidad
            // 
            Items_Cantidad.FormattingEnabled = true;
            Items_Cantidad.Location = new Point(322, 59);
            Items_Cantidad.Name = "Items_Cantidad";
            Items_Cantidad.Size = new Size(299, 364);
            Items_Cantidad.TabIndex = 11;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(322, 36);
            label2.Name = "label2";
            label2.Size = new Size(157, 20);
            label2.TabIndex = 10;
            label2.Text = "Solicitud seleccionada";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(39, 36);
            label1.Name = "label1";
            label1.Size = new Size(158, 20);
            label1.TabIndex = 9;
            label1.Text = "Solicitudes Aprobadas";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(textBox1);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(button1);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(Items_Cantidad_Precio);
            groupBox2.Location = new Point(734, 45);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(427, 662);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Orden de Compra";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(22, 582);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "$225.314";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(22, 559);
            label4.Name = "label4";
            label4.Size = new Size(53, 20);
            label4.TabIndex = 3;
            label4.Text = "Monto";
            // 
            // button1
            // 
            button1.Location = new Point(279, 570);
            button1.Name = "button1";
            button1.Size = new Size(117, 51);
            button1.TabIndex = 2;
            button1.Text = "Generar orden";
            button1.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(22, 55);
            label3.Name = "label3";
            label3.Size = new Size(117, 20);
            label3.TabIndex = 1;
            label3.Text = "Items a comprar";
            // 
            // Items_Cantidad_Precio
            // 
            Items_Cantidad_Precio.FormattingEnabled = true;
            Items_Cantidad_Precio.Location = new Point(22, 83);
            Items_Cantidad_Precio.Name = "Items_Cantidad_Precio";
            Items_Cantidad_Precio.Size = new Size(390, 464);
            Items_Cantidad_Precio.TabIndex = 0;
            // 
            // OrdenDeCompra
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1207, 730);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "OrdenDeCompra";
            Text = "OrdenDeCompra";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Button button2;
        private ListBox Items_Cantidad;
        private Label label2;
        private Label label1;
        private ListBox N_Solicitud;
        private GroupBox groupBox2;
        private Label label3;
        private ListBox Items_Cantidad_Precio;
        private Button button3;
        private TextBox textBox1;
        private Label label4;
        private Button button1;
    }
}