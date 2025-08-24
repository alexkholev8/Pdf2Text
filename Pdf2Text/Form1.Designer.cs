namespace Pdf2Text
{
    partial class Form1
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
            this.cmbFilesList = new System.Windows.Forms.ComboBox();
            this.btnShow = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.txtRichContent = new System.Windows.Forms.RichTextBox();
            this.chkBoxRtl = new System.Windows.Forms.CheckBox();
            this.chkBoxSize = new System.Windows.Forms.CheckBox();
            this.lblFileList = new System.Windows.Forms.Label();
            this.btnTest = new System.Windows.Forms.Button();
            this.lblUserName = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // cmbFilesList
            // 
            this.cmbFilesList.BackColor = System.Drawing.Color.Azure;
            this.cmbFilesList.DropDownHeight = 560;
            this.cmbFilesList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilesList.FormattingEnabled = true;
            this.cmbFilesList.IntegralHeight = false;
            this.cmbFilesList.Location = new System.Drawing.Point(10, 27);
            this.cmbFilesList.Name = "cmbFilesList";
            this.cmbFilesList.Size = new System.Drawing.Size(570, 21);
            this.cmbFilesList.TabIndex = 2;
            this.cmbFilesList.SelectedIndexChanged += new System.EventHandler(this.cmbFilesList_SelectedIndexChanged);
            // 
            // btnShow
            // 
            this.btnShow.Location = new System.Drawing.Point(298, 625);
            this.btnShow.Name = "btnShow";
            this.btnShow.Size = new System.Drawing.Size(75, 23);
            this.btnShow.TabIndex = 2;
            this.btnShow.Text = "Show Text";
            this.btnShow.UseVisualStyleBackColor = true;
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(504, 625);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // txtRichContent
            // 
            this.txtRichContent.Location = new System.Drawing.Point(10, 54);
            this.txtRichContent.Name = "txtRichContent";
            this.txtRichContent.Size = new System.Drawing.Size(570, 555);
            this.txtRichContent.TabIndex = 4;
            this.txtRichContent.Text = "";
            // 
            // chkBoxRtl
            // 
            this.chkBoxRtl.AutoSize = true;
            this.chkBoxRtl.Location = new System.Drawing.Point(12, 626);
            this.chkBoxRtl.Name = "chkBoxRtl";
            this.chkBoxRtl.Size = new System.Drawing.Size(88, 17);
            this.chkBoxRtl.TabIndex = 1;
            this.chkBoxRtl.Text = "Right To Left";
            this.chkBoxRtl.UseVisualStyleBackColor = true;
            this.chkBoxRtl.CheckedChanged += new System.EventHandler(this.chkBoxRtl_CheckedChanged);
            // 
            // chkBoxSize
            // 
            this.chkBoxSize.AutoSize = true;
            this.chkBoxSize.Location = new System.Drawing.Point(154, 626);
            this.chkBoxSize.Name = "chkBoxSize";
            this.chkBoxSize.Size = new System.Drawing.Size(87, 17);
            this.chkBoxSize.TabIndex = 5;
            this.chkBoxSize.Text = "Text Size x 2";
            this.chkBoxSize.UseVisualStyleBackColor = true;
            this.chkBoxSize.CheckedChanged += new System.EventHandler(this.chkBoxSize_CheckedChanged);
            // 
            // lblFileList
            // 
            this.lblFileList.AutoSize = true;
            this.lblFileList.Location = new System.Drawing.Point(12, 8);
            this.lblFileList.Name = "lblFileList";
            this.lblFileList.Size = new System.Drawing.Size(77, 13);
            this.lblFileList.TabIndex = 6;
            this.lblFileList.Text = "PDF Files List :";
            // 
            // btnTest
            // 
            this.btnTest.Location = new System.Drawing.Point(404, 626);
            this.btnTest.Name = "btnTest";
            this.btnTest.Size = new System.Drawing.Size(75, 23);
            this.btnTest.TabIndex = 7;
            this.btnTest.Text = "Test";
            this.btnTest.UseVisualStyleBackColor = true;
            this.btnTest.Click += new System.EventHandler(this.btnTest_Click);
            // 
            // lblUserName
            // 
            this.lblUserName.AutoSize = true;
            this.lblUserName.Location = new System.Drawing.Point(374, 8);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(16, 13);
            this.lblUserName.TabIndex = 8;
            this.lblUserName.Text = "---";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(591, 660);
            this.Controls.Add(this.lblUserName);
            this.Controls.Add(this.btnTest);
            this.Controls.Add(this.lblFileList);
            this.Controls.Add(this.chkBoxSize);
            this.Controls.Add(this.chkBoxRtl);
            this.Controls.Add(this.txtRichContent);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnShow);
            this.Controls.Add(this.cmbFilesList);
            this.Name = "Form1";
            this.Text = "PDF2TEXT";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbFilesList;
        private System.Windows.Forms.Button btnShow;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.RichTextBox txtRichContent;
        private System.Windows.Forms.CheckBox chkBoxRtl;
        private System.Windows.Forms.CheckBox chkBoxSize;
        private System.Windows.Forms.Label lblFileList;
        private System.Windows.Forms.Button btnTest;
        private System.Windows.Forms.Label lblUserName;
    }
}

