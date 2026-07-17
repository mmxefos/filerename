
namespace FileRename
{
    partial class FileRename
    {
        /// <summary>
        /// 必要なデザイナー変数です。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 使用中のリソースをすべてクリーンアップします。
        /// </summary>
        /// <param name="disposing">マネージド リソースを破棄する場合は true を指定し、その他の場合は false を指定します。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows フォーム デザイナーで生成されたコード

        /// <summary>
        /// デザイナー サポートに必要なメソッドです。このメソッドの内容を
        /// コード エディターで変更しないでください。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuMain = new System.Windows.Forms.MenuStrip();
            this.MenuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuEnd = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuEdit = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuTitle = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuOption = new System.Windows.Forms.ToolStripMenuItem();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtFolder = new System.Windows.Forms.TextBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.txtReplace = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rdoSortDt = new System.Windows.Forms.RadioButton();
            this.rdoSortName = new System.Windows.Forms.RadioButton();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.ckModeSubtitle = new System.Windows.Forms.CheckBox();
            this.ckModeReplace = new System.Windows.Forms.CheckBox();
            this.btnFolderDialog = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.dgDisp = new System.Windows.Forms.DataGridView();
            this.clmCheck = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.clmBefore = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmAfter = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnExec = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.menuMain.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDisp)).BeginInit();
            this.SuspendLayout();
            // 
            // menuMain
            // 
            this.menuMain.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuMain.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenuFile,
            this.MenuEdit});
            this.menuMain.Location = new System.Drawing.Point(0, 0);
            this.menuMain.Name = "menuMain";
            this.menuMain.Padding = new System.Windows.Forms.Padding(10, 3, 0, 3);
            this.menuMain.Size = new System.Drawing.Size(1148, 35);
            this.menuMain.TabIndex = 0;
            this.menuMain.Text = "menuStrip1";
            // 
            // MenuFile
            // 
            this.MenuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenuEnd});
            this.MenuFile.Name = "MenuFile";
            this.MenuFile.Size = new System.Drawing.Size(79, 29);
            this.MenuFile.Text = "ファイル";
            // 
            // MenuEnd
            // 
            this.MenuEnd.Name = "MenuEnd";
            this.MenuEnd.Size = new System.Drawing.Size(150, 34);
            this.MenuEnd.Text = "終了";
            this.MenuEnd.Click += new System.EventHandler(this.MenuEnd_Click);
            // 
            // MenuEdit
            // 
            this.MenuEdit.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenuTitle,
            this.MenuOption});
            this.MenuEdit.Name = "MenuEdit";
            this.MenuEdit.Size = new System.Drawing.Size(64, 29);
            this.MenuEdit.Text = "編集";
            // 
            // MenuTitle
            // 
            this.MenuTitle.Name = "MenuTitle";
            this.MenuTitle.Size = new System.Drawing.Size(216, 34);
            this.MenuTitle.Text = "タイトル入力...";
            this.MenuTitle.Click += new System.EventHandler(this.MenuTitle_Click);
            // 
            // MenuOption
            // 
            this.MenuOption.Name = "MenuOption";
            this.MenuOption.Size = new System.Drawing.Size(216, 34);
            this.MenuOption.Text = "オプション...";
            this.MenuOption.Click += new System.EventHandler(this.MenuOption_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(57, 57);
            this.label1.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 18);
            this.label1.TabIndex = 1;
            this.label1.Text = "フォルダ：";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(15, 93);
            this.label2.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(107, 18);
            this.label2.TabIndex = 2;
            this.label2.Text = "検索文字列：";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(15, 129);
            this.label3.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(107, 18);
            this.label3.TabIndex = 3;
            this.label3.Text = "置換文字列：";
            // 
            // txtFolder
            // 
            this.txtFolder.AllowDrop = true;
            this.txtFolder.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFolder.Location = new System.Drawing.Point(147, 53);
            this.txtFolder.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.txtFolder.Name = "txtFolder";
            this.txtFolder.Size = new System.Drawing.Size(886, 25);
            this.txtFolder.TabIndex = 4;
            this.txtFolder.DragDrop += new System.Windows.Forms.DragEventHandler(this.txtFolder_DragDrop);
            this.txtFolder.DragEnter += new System.Windows.Forms.DragEventHandler(this.txtFolder_DragEnter);
            // 
            // txtSearch
            // 
            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearch.Location = new System.Drawing.Point(147, 89);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(672, 25);
            this.txtSearch.TabIndex = 5;
            this.toolTip1.SetToolTip(this.txtSearch, "正規表現が使用可能\r\n.(ピリオド)\t任意の一文字(ただし [] 内ではピリオド文字)\r\n[ ]\t[]内のどれか1文字\r\n[ - ]\t連続した文字範囲の1文字\r\n" +
        "^\t文字列の先頭\r\n$\t文字列の末尾\r\n*\t直前の文字が0回以上繰り返す\r\n+\t直前の文字が1回以上繰り返す\r\n?\t直前の文字が0回または1回繰り返す");
            // 
            // txtReplace
            // 
            this.txtReplace.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtReplace.Location = new System.Drawing.Point(147, 125);
            this.txtReplace.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.txtReplace.Name = "txtReplace";
            this.txtReplace.Size = new System.Drawing.Size(672, 25);
            this.txtReplace.TabIndex = 6;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rdoSortDt);
            this.groupBox1.Controls.Add(this.rdoSortName);
            this.groupBox1.Location = new System.Drawing.Point(147, 161);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.groupBox1.Size = new System.Drawing.Size(270, 53);
            this.groupBox1.TabIndex = 7;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "ソート";
            // 
            // rdoSortDt
            // 
            this.rdoSortDt.AutoSize = true;
            this.rdoSortDt.Location = new System.Drawing.Point(160, 21);
            this.rdoSortDt.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.rdoSortDt.Name = "rdoSortDt";
            this.rdoSortDt.Size = new System.Drawing.Size(69, 22);
            this.rdoSortDt.TabIndex = 1;
            this.rdoSortDt.Text = "日時";
            this.rdoSortDt.UseVisualStyleBackColor = true;
            // 
            // rdoSortName
            // 
            this.rdoSortName.AutoSize = true;
            this.rdoSortName.Checked = true;
            this.rdoSortName.Location = new System.Drawing.Point(68, 21);
            this.rdoSortName.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.rdoSortName.Name = "rdoSortName";
            this.rdoSortName.Size = new System.Drawing.Size(69, 22);
            this.rdoSortName.TabIndex = 0;
            this.rdoSortName.TabStop = true;
            this.rdoSortName.Text = "名前";
            this.rdoSortName.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.ckModeSubtitle);
            this.groupBox2.Controls.Add(this.ckModeReplace);
            this.groupBox2.Location = new System.Drawing.Point(458, 161);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.groupBox2.Size = new System.Drawing.Size(313, 53);
            this.groupBox2.TabIndex = 8;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "モード";
            // 
            // ckModeSubtitle
            // 
            this.ckModeSubtitle.AutoSize = true;
            this.ckModeSubtitle.Location = new System.Drawing.Point(158, 21);
            this.ckModeSubtitle.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.ckModeSubtitle.Name = "ckModeSubtitle";
            this.ckModeSubtitle.Size = new System.Drawing.Size(116, 22);
            this.ckModeSubtitle.TabIndex = 1;
            this.ckModeSubtitle.Text = "サブタイトル";
            this.ckModeSubtitle.UseVisualStyleBackColor = true;
            // 
            // ckModeReplace
            // 
            this.ckModeReplace.AutoSize = true;
            this.ckModeReplace.Checked = true;
            this.ckModeReplace.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ckModeReplace.Location = new System.Drawing.Point(65, 21);
            this.ckModeReplace.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.ckModeReplace.Name = "ckModeReplace";
            this.ckModeReplace.Size = new System.Drawing.Size(70, 22);
            this.ckModeReplace.TabIndex = 0;
            this.ckModeReplace.Text = "置換";
            this.ckModeReplace.UseVisualStyleBackColor = true;
            // 
            // btnFolderDialog
            // 
            this.btnFolderDialog.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFolderDialog.Location = new System.Drawing.Point(1045, 53);
            this.btnFolderDialog.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnFolderDialog.Name = "btnFolderDialog";
            this.btnFolderDialog.Size = new System.Drawing.Size(83, 28);
            this.btnFolderDialog.TabIndex = 9;
            this.btnFolderDialog.Text = "...";
            this.btnFolderDialog.UseVisualStyleBackColor = true;
            this.btnFolderDialog.Click += new System.EventHandler(this.btnFolderDialog_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnUpdate.Location = new System.Drawing.Point(832, 89);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(297, 69);
            this.btnUpdate.TabIndex = 10;
            this.btnUpdate.Text = "更新";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // dgDisp
            // 
            this.dgDisp.AllowUserToAddRows = false;
            this.dgDisp.AllowUserToDeleteRows = false;
            this.dgDisp.AllowUserToResizeRows = false;
            this.dgDisp.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgDisp.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgDisp.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.clmCheck,
            this.clmBefore,
            this.clmAfter});
            this.dgDisp.Location = new System.Drawing.Point(20, 222);
            this.dgDisp.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.dgDisp.Name = "dgDisp";
            this.dgDisp.RowHeadersWidth = 62;
            this.dgDisp.Size = new System.Drawing.Size(1108, 213);
            this.dgDisp.TabIndex = 11;
            // 
            // clmCheck
            // 
            this.clmCheck.Frozen = true;
            this.clmCheck.HeaderText = "チェック";
            this.clmCheck.MinimumWidth = 8;
            this.clmCheck.Name = "clmCheck";
            this.clmCheck.Width = 50;
            // 
            // clmBefore
            // 
            this.clmBefore.HeaderText = "変換前";
            this.clmBefore.MinimumWidth = 8;
            this.clmBefore.Name = "clmBefore";
            this.clmBefore.ReadOnly = true;
            this.clmBefore.Width = 150;
            // 
            // clmAfter
            // 
            this.clmAfter.HeaderText = "変換後";
            this.clmAfter.MinimumWidth = 8;
            this.clmAfter.Name = "clmAfter";
            this.clmAfter.ReadOnly = true;
            this.clmAfter.Width = 150;
            // 
            // btnExec
            // 
            this.btnExec.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExec.Location = new System.Drawing.Point(832, 161);
            this.btnExec.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnExec.Name = "btnExec";
            this.btnExec.Size = new System.Drawing.Size(297, 53);
            this.btnExec.TabIndex = 12;
            this.btnExec.Text = "実行";
            this.btnExec.UseVisualStyleBackColor = true;
            this.btnExec.Click += new System.EventHandler(this.btnExec_Click);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Location = new System.Drawing.Point(832, 443);
            this.btnClose.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(297, 53);
            this.btnClose.TabIndex = 13;
            this.btnClose.Text = "閉じる";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // FileRename
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1148, 512);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnExec);
            this.Controls.Add(this.dgDisp);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnFolderDialog);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.txtReplace);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.txtFolder);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.menuMain);
            this.MainMenuStrip = this.menuMain;
            this.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.Name = "FileRename";
            this.Text = "FileRename";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FileRename_FormClosed);
            this.Load += new System.EventHandler(this.FileRename_Load);
            this.menuMain.ResumeLayout(false);
            this.menuMain.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDisp)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuMain;
        private System.Windows.Forms.ToolStripMenuItem MenuFile;
        private System.Windows.Forms.ToolStripMenuItem MenuEnd;
        private System.Windows.Forms.ToolStripMenuItem MenuEdit;
        private System.Windows.Forms.ToolStripMenuItem MenuTitle;
        private System.Windows.Forms.ToolStripMenuItem MenuOption;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtFolder;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.TextBox txtReplace;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rdoSortDt;
        private System.Windows.Forms.RadioButton rdoSortName;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.CheckBox ckModeSubtitle;
        private System.Windows.Forms.CheckBox ckModeReplace;
        private System.Windows.Forms.Button btnFolderDialog;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.DataGridView dgDisp;
        private System.Windows.Forms.Button btnExec;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.DataGridViewCheckBoxColumn clmCheck;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmBefore;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmAfter;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}

