namespace otomasyon3
{
    partial class ReportForm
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
            this.labelBook = new System.Windows.Forms.Label();
            this.labelMember = new System.Windows.Forms.Label();
            this.labelBorrow = new System.Windows.Forms.Label();
            this.btnRaport = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // labelBook
            // 
            this.labelBook.AutoSize = true;
            this.labelBook.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelBook.Location = new System.Drawing.Point(62, 45);
            this.labelBook.Name = "labelBook";
            this.labelBook.Size = new System.Drawing.Size(151, 29);
            this.labelBook.TabIndex = 0;
            this.labelBook.Text = "ToplamKitap";
            // 
            // labelMember
            // 
            this.labelMember.AutoSize = true;
            this.labelMember.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelMember.Location = new System.Drawing.Point(75, 135);
            this.labelMember.Name = "labelMember";
            this.labelMember.Size = new System.Drawing.Size(138, 29);
            this.labelMember.TabIndex = 1;
            this.labelMember.Text = "ToplamUye";
            // 
            // labelBorrow
            // 
            this.labelBorrow.AutoSize = true;
            this.labelBorrow.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelBorrow.Location = new System.Drawing.Point(46, 214);
            this.labelBorrow.Name = "labelBorrow";
            this.labelBorrow.Size = new System.Drawing.Size(167, 29);
            this.labelBorrow.TabIndex = 2;
            this.labelBorrow.Text = "ToplamOdunc";
            // 
            // btnRaport
            // 
            this.btnRaport.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnRaport.Location = new System.Drawing.Point(249, 294);
            this.btnRaport.Name = "btnRaport";
            this.btnRaport.Size = new System.Drawing.Size(169, 68);
            this.btnRaport.TabIndex = 6;
            this.btnRaport.Text = "RaporuGetir";
            this.btnRaport.UseVisualStyleBackColor = true;
            this.btnRaport.Click += new System.EventHandler(this.btnRaport_Click);
            // 
            // ReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnRaport);
            this.Controls.Add(this.labelBorrow);
            this.Controls.Add(this.labelMember);
            this.Controls.Add(this.labelBook);
            this.Name = "ReportForm";
            this.Text = "ReportForm";
           
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelBook;
        private System.Windows.Forms.Label labelMember;
        private System.Windows.Forms.Label labelBorrow;
        private System.Windows.Forms.Button btnRaport;
    }
}