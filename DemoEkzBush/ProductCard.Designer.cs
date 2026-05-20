namespace DemoEkzBush
{
    partial class ProductCard
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.lblName = new System.Windows.Forms.Label();
            this.lblOpis = new System.Windows.Forms.Label();
            this.labelName = new System.Windows.Forms.Label();
            this.labelOpis = new System.Windows.Forms.Label();
            this.lblProizvod = new System.Windows.Forms.Label();
            this.labelProizvod = new System.Windows.Forms.Label();
            this.lblPostav = new System.Windows.Forms.Label();
            this.labelPostav = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.labelPrice = new System.Windows.Forms.Label();
            this.lblEdiz = new System.Windows.Forms.Label();
            this.labelEdiz = new System.Windows.Forms.Label();
            this.lblColvo = new System.Windows.Forms.Label();
            this.labelColvo = new System.Windows.Forms.Label();
            this.pictureBoxPicture = new System.Windows.Forms.PictureBox();
            this.labelSale = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPicture)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.pictureBoxPicture);
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(137, 164);
            this.panel1.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.tableLayoutPanel1);
            this.panel2.Location = new System.Drawing.Point(146, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(271, 164);
            this.panel2.TabIndex = 1;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.labelSale);
            this.panel3.Location = new System.Drawing.Point(420, 6);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(121, 161);
            this.panel3.TabIndex = 1;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.labelColvo, 1, 6);
            this.tableLayoutPanel1.Controls.Add(this.lblColvo, 0, 6);
            this.tableLayoutPanel1.Controls.Add(this.labelEdiz, 1, 5);
            this.tableLayoutPanel1.Controls.Add(this.lblEdiz, 0, 5);
            this.tableLayoutPanel1.Controls.Add(this.labelPrice, 1, 4);
            this.tableLayoutPanel1.Controls.Add(this.lblPrice, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.labelPostav, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.lblPostav, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.labelProizvod, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.lblProizvod, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.labelOpis, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.labelName, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.lblName, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.lblOpis, 0, 1);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 1);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 7;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(268, 160);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(3, 0);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(115, 13);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Наменование товара";
            // 
            // lblOpis
            // 
            this.lblOpis.AutoSize = true;
            this.lblOpis.Location = new System.Drawing.Point(3, 30);
            this.lblOpis.Name = "lblOpis";
            this.lblOpis.Size = new System.Drawing.Size(95, 13);
            this.lblOpis.TabIndex = 1;
            this.lblOpis.Text = "Описание товара";
            // 
            // labelName
            // 
            this.labelName.AutoSize = true;
            this.labelName.Location = new System.Drawing.Point(137, 0);
            this.labelName.Name = "labelName";
            this.labelName.Size = new System.Drawing.Size(115, 13);
            this.labelName.TabIndex = 2;
            this.labelName.Text = "Наменование товара";
            // 
            // labelOpis
            // 
            this.labelOpis.AutoSize = true;
            this.labelOpis.Location = new System.Drawing.Point(137, 30);
            this.labelOpis.Name = "labelOpis";
            this.labelOpis.Size = new System.Drawing.Size(95, 13);
            this.labelOpis.TabIndex = 3;
            this.labelOpis.Text = "Описание товара";
            // 
            // lblProizvod
            // 
            this.lblProizvod.AutoSize = true;
            this.lblProizvod.Location = new System.Drawing.Point(3, 60);
            this.lblProizvod.Name = "lblProizvod";
            this.lblProizvod.Size = new System.Drawing.Size(86, 13);
            this.lblProizvod.TabIndex = 4;
            this.lblProizvod.Text = "Производитель";
            // 
            // labelProizvod
            // 
            this.labelProizvod.AutoSize = true;
            this.labelProizvod.Location = new System.Drawing.Point(137, 60);
            this.labelProizvod.Name = "labelProizvod";
            this.labelProizvod.Size = new System.Drawing.Size(86, 13);
            this.labelProizvod.TabIndex = 5;
            this.labelProizvod.Text = "Производитель";
            // 
            // lblPostav
            // 
            this.lblPostav.AutoSize = true;
            this.lblPostav.Location = new System.Drawing.Point(3, 80);
            this.lblPostav.Name = "lblPostav";
            this.lblPostav.Size = new System.Drawing.Size(65, 13);
            this.lblPostav.TabIndex = 6;
            this.lblPostav.Text = "Поставщик";
            // 
            // labelPostav
            // 
            this.labelPostav.AutoSize = true;
            this.labelPostav.Location = new System.Drawing.Point(137, 80);
            this.labelPostav.Name = "labelPostav";
            this.labelPostav.Size = new System.Drawing.Size(65, 13);
            this.labelPostav.TabIndex = 7;
            this.labelPostav.Text = "Поставщик";
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new System.Drawing.Point(3, 100);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(33, 13);
            this.lblPrice.TabIndex = 8;
            this.lblPrice.Text = "Цена";
            // 
            // labelPrice
            // 
            this.labelPrice.AutoSize = true;
            this.labelPrice.Location = new System.Drawing.Point(137, 100);
            this.labelPrice.Name = "labelPrice";
            this.labelPrice.Size = new System.Drawing.Size(33, 13);
            this.labelPrice.TabIndex = 9;
            this.labelPrice.Text = "Цена";
            // 
            // lblEdiz
            // 
            this.lblEdiz.AutoSize = true;
            this.lblEdiz.Location = new System.Drawing.Point(3, 120);
            this.lblEdiz.Name = "lblEdiz";
            this.lblEdiz.Size = new System.Drawing.Size(109, 13);
            this.lblEdiz.TabIndex = 10;
            this.lblEdiz.Text = "Единица измерения";
            // 
            // labelEdiz
            // 
            this.labelEdiz.AutoSize = true;
            this.labelEdiz.Location = new System.Drawing.Point(137, 120);
            this.labelEdiz.Name = "labelEdiz";
            this.labelEdiz.Size = new System.Drawing.Size(109, 13);
            this.labelEdiz.TabIndex = 11;
            this.labelEdiz.Text = "Единица измерения";
            // 
            // lblColvo
            // 
            this.lblColvo.AutoSize = true;
            this.lblColvo.Location = new System.Drawing.Point(3, 140);
            this.lblColvo.Name = "lblColvo";
            this.lblColvo.Size = new System.Drawing.Size(120, 13);
            this.lblColvo.TabIndex = 12;
            this.lblColvo.Text = "Количество на складе";
            // 
            // labelColvo
            // 
            this.labelColvo.AutoSize = true;
            this.labelColvo.Location = new System.Drawing.Point(137, 140);
            this.labelColvo.Name = "labelColvo";
            this.labelColvo.Size = new System.Drawing.Size(120, 13);
            this.labelColvo.TabIndex = 13;
            this.labelColvo.Text = "Количество на складе";
            // 
            // pictureBoxPicture
            // 
            this.pictureBoxPicture.Image = global::DemoEkzBush.Properties.Resources.picture;
            this.pictureBoxPicture.Location = new System.Drawing.Point(3, 3);
            this.pictureBoxPicture.Name = "pictureBoxPicture";
            this.pictureBoxPicture.Size = new System.Drawing.Size(131, 158);
            this.pictureBoxPicture.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxPicture.TabIndex = 0;
            this.pictureBoxPicture.TabStop = false;
            // 
            // labelSale
            // 
            this.labelSale.AutoSize = true;
            this.labelSale.Location = new System.Drawing.Point(0, 58);
            this.labelSale.Name = "labelSale";
            this.labelSale.Size = new System.Drawing.Size(118, 13);
            this.labelSale.TabIndex = 0;
            this.labelSale.Text = "Действующая скидка";
            // 
            // ProductCard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "ProductCard";
            this.Size = new System.Drawing.Size(547, 170);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPicture)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.PictureBox pictureBoxPicture;
        private System.Windows.Forms.Label labelColvo;
        private System.Windows.Forms.Label lblColvo;
        private System.Windows.Forms.Label labelEdiz;
        private System.Windows.Forms.Label lblEdiz;
        private System.Windows.Forms.Label labelPrice;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label labelPostav;
        private System.Windows.Forms.Label lblPostav;
        private System.Windows.Forms.Label labelProizvod;
        private System.Windows.Forms.Label lblProizvod;
        private System.Windows.Forms.Label labelOpis;
        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblOpis;
        private System.Windows.Forms.Label labelSale;
    }
}
