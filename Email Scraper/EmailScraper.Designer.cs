namespace Email_Scraper
{
    partial class EmailScraper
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EmailScraper));
            this.grpBxHeader = new System.Windows.Forms.GroupBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.grpBxCard = new System.Windows.Forms.GroupBox();
            this.lstEmails = new System.Windows.Forms.ListBox();
            this.btnScrape = new System.Windows.Forms.Button();
            this.txtHTML = new System.Windows.Forms.TextBox();
            this.lblEnter = new System.Windows.Forms.Label();
            this.lblMade = new System.Windows.Forms.Label();
            this.grpBxHeader.SuspendLayout();
            this.grpBxCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpBxHeader
            // 
            this.grpBxHeader.Controls.Add(this.lblTitle);
            this.grpBxHeader.Location = new System.Drawing.Point(87, 24);
            this.grpBxHeader.Name = "grpBxHeader";
            this.grpBxHeader.Size = new System.Drawing.Size(364, 94);
            this.grpBxHeader.TabIndex = 0;
            this.grpBxHeader.TabStop = false;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Modern No. 20", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(92, 34);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(177, 29);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Email Sraper";
            // 
            // grpBxCard
            // 
            this.grpBxCard.Controls.Add(this.lstEmails);
            this.grpBxCard.Controls.Add(this.btnScrape);
            this.grpBxCard.Controls.Add(this.txtHTML);
            this.grpBxCard.Controls.Add(this.lblEnter);
            this.grpBxCard.Location = new System.Drawing.Point(87, 162);
            this.grpBxCard.Name = "grpBxCard";
            this.grpBxCard.Size = new System.Drawing.Size(363, 464);
            this.grpBxCard.TabIndex = 1;
            this.grpBxCard.TabStop = false;
            // 
            // lstEmails
            // 
            this.lstEmails.FormattingEnabled = true;
            this.lstEmails.Location = new System.Drawing.Point(27, 96);
            this.lstEmails.Name = "lstEmails";
            this.lstEmails.SelectionMode = System.Windows.Forms.SelectionMode.None;
            this.lstEmails.Size = new System.Drawing.Size(306, 342);
            this.lstEmails.TabIndex = 3;
            // 
            // btnScrape
            // 
            this.btnScrape.Location = new System.Drawing.Point(258, 52);
            this.btnScrape.Name = "btnScrape";
            this.btnScrape.Size = new System.Drawing.Size(75, 23);
            this.btnScrape.TabIndex = 2;
            this.btnScrape.Text = "Scrape";
            this.btnScrape.UseVisualStyleBackColor = true;
            this.btnScrape.Click += new System.EventHandler(this.btnScrape_Click);
            // 
            // txtHTML
            // 
            this.txtHTML.Location = new System.Drawing.Point(27, 54);
            this.txtHTML.Name = "txtHTML";
            this.txtHTML.Size = new System.Drawing.Size(225, 20);
            this.txtHTML.TabIndex = 1;
            // 
            // lblEnter
            // 
            this.lblEnter.AutoSize = true;
            this.lblEnter.Location = new System.Drawing.Point(24, 27);
            this.lblEnter.Name = "lblEnter";
            this.lblEnter.Size = new System.Drawing.Size(109, 13);
            this.lblEnter.TabIndex = 0;
            this.lblEnter.Text = "Enter HTML Address:";
            // 
            // lblMade
            // 
            this.lblMade.AutoSize = true;
            this.lblMade.Location = new System.Drawing.Point(459, 656);
            this.lblMade.Name = "lblMade";
            this.lblMade.Size = new System.Drawing.Size(65, 26);
            this.lblMade.TabIndex = 2;
            this.lblMade.Text = "Made by:\r\n Austin Emig\r\n";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(536, 691);
            this.Controls.Add(this.lblMade);
            this.Controls.Add(this.grpBxCard);
            this.Controls.Add(this.grpBxHeader);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.grpBxHeader.ResumeLayout(false);
            this.grpBxHeader.PerformLayout();
            this.grpBxCard.ResumeLayout(false);
            this.grpBxCard.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpBxHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpBxCard;
        private System.Windows.Forms.Button btnScrape;
        private System.Windows.Forms.TextBox txtHTML;
        private System.Windows.Forms.Label lblEnter;
        private System.Windows.Forms.Label lblMade;
        private System.Windows.Forms.ListBox lstEmails;
    }
}

