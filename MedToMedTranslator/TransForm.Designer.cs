using System;

namespace MedToMedTranslator
{
    partial class TransForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TransForm));
            this.grpConnString = new System.Windows.Forms.GroupBox();
            this.grpSource = new System.Windows.Forms.GroupBox();
            this.lblSrcCatalogError = new System.Windows.Forms.Label();
            this.lblSrcDataSourceError = new System.Windows.Forms.Label();
            this.lblSrcPasswordError = new System.Windows.Forms.Label();
            this.lblSrcUserIdError = new System.Windows.Forms.Label();
            this.lblSrcCatalog = new System.Windows.Forms.Label();
            this.lblSrcDataSource = new System.Windows.Forms.Label();
            this.txtSrcPassword = new System.Windows.Forms.TextBox();
            this.lblSrcPassword = new System.Windows.Forms.Label();
            this.txtSrcUserID = new System.Windows.Forms.TextBox();
            this.lblSrcUserId = new System.Windows.Forms.Label();
            this.txtSrcDataSource = new System.Windows.Forms.TextBox();
            this.txtSrcCatalog = new System.Windows.Forms.TextBox();
            this.grpTarget = new System.Windows.Forms.GroupBox();
            this.lblTgtCatalogError = new System.Windows.Forms.Label();
            this.lblTgtDataSourceError = new System.Windows.Forms.Label();
            this.lblTgtCatalog = new System.Windows.Forms.Label();
            this.lblTgtDataSource = new System.Windows.Forms.Label();
            this.txtTgtDataSource = new System.Windows.Forms.TextBox();
            this.txtTgtCatalog = new System.Windows.Forms.TextBox();
            this.txtStatus = new System.Windows.Forms.TextBox();
            this.btnTransfer = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblSrcLibrary = new System.Windows.Forms.Label();
            this.txtSourceDirectory = new System.Windows.Forms.TextBox();
            this.lblSourceDirectoryError = new System.Windows.Forms.Label();
            this.lblTgtDirectory = new System.Windows.Forms.Label();
            this.txtDestinationDirectory = new System.Windows.Forms.TextBox();
            this.lblDestinationDirError = new System.Windows.Forms.Label();
            this.grpFilesTransferDefinition = new System.Windows.Forms.GroupBox();
            this.grpDestinationLibrary = new System.Windows.Forms.GroupBox();
            this.btnDestinationDirectory = new System.Windows.Forms.Button();
            this.grpSourceLibrary = new System.Windows.Forms.GroupBox();
            this.txtSplitLibrary = new System.Windows.Forms.TextBox();
            this.lblSplitLibrary = new System.Windows.Forms.Label();
            this.btnSourceDirectory = new System.Windows.Forms.Button();
            this.btnTransferMode = new System.Windows.Forms.Button();
            this.lblTransferMode = new System.Windows.Forms.Label();
            this.btnTransferModeAlt = new System.Windows.Forms.Button();
            this.lblUpdateMode = new System.Windows.Forms.Label();
            this.grpConnString.SuspendLayout();
            this.grpSource.SuspendLayout();
            this.grpTarget.SuspendLayout();
            this.grpFilesTransferDefinition.SuspendLayout();
            this.grpDestinationLibrary.SuspendLayout();
            this.grpSourceLibrary.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpConnString
            // 
            this.grpConnString.Controls.Add(this.grpSource);
            this.grpConnString.Controls.Add(this.grpTarget);
            this.grpConnString.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpConnString.Location = new System.Drawing.Point(11, 7);
            this.grpConnString.Name = "grpConnString";
            this.grpConnString.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.grpConnString.Size = new System.Drawing.Size(456, 323);
            this.grpConnString.TabIndex = 1;
            this.grpConnString.TabStop = false;
            this.grpConnString.Text = "Connection String Definition";
            // 
            // grpSource
            // 
            this.grpSource.Controls.Add(this.lblSrcCatalogError);
            this.grpSource.Controls.Add(this.lblSrcDataSourceError);
            this.grpSource.Controls.Add(this.lblSrcPasswordError);
            this.grpSource.Controls.Add(this.lblSrcUserIdError);
            this.grpSource.Controls.Add(this.lblSrcCatalog);
            this.grpSource.Controls.Add(this.lblSrcDataSource);
            this.grpSource.Controls.Add(this.txtSrcPassword);
            this.grpSource.Controls.Add(this.lblSrcPassword);
            this.grpSource.Controls.Add(this.txtSrcUserID);
            this.grpSource.Controls.Add(this.lblSrcUserId);
            this.grpSource.Controls.Add(this.txtSrcDataSource);
            this.grpSource.Controls.Add(this.txtSrcCatalog);
            this.grpSource.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.grpSource.ForeColor = System.Drawing.Color.MediumBlue;
            this.grpSource.Location = new System.Drawing.Point(11, 30);
            this.grpSource.Name = "grpSource";
            this.grpSource.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpSource.Size = new System.Drawing.Size(430, 179);
            this.grpSource.TabIndex = 3;
            this.grpSource.TabStop = false;
            this.grpSource.Text = "מסד נתונים המקורי (Sybase)";
            // 
            // lblSrcCatalogError
            // 
            this.lblSrcCatalogError.AutoSize = true;
            this.lblSrcCatalogError.BackColor = System.Drawing.Color.White;
            this.lblSrcCatalogError.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblSrcCatalogError.ForeColor = System.Drawing.Color.Red;
            this.lblSrcCatalogError.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblSrcCatalogError.Location = new System.Drawing.Point(220, 150);
            this.lblSrcCatalogError.Name = "lblSrcCatalogError";
            this.lblSrcCatalogError.Size = new System.Drawing.Size(79, 19);
            this.lblSrcCatalogError.TabIndex = 19;
            this.lblSrcCatalogError.Text = "שדה חובה";
            this.lblSrcCatalogError.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSrcCatalogError.Visible = false;
            // 
            // lblSrcDataSourceError
            // 
            this.lblSrcDataSourceError.AutoSize = true;
            this.lblSrcDataSourceError.BackColor = System.Drawing.Color.White;
            this.lblSrcDataSourceError.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblSrcDataSourceError.ForeColor = System.Drawing.Color.Red;
            this.lblSrcDataSourceError.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblSrcDataSourceError.Location = new System.Drawing.Point(220, 109);
            this.lblSrcDataSourceError.Name = "lblSrcDataSourceError";
            this.lblSrcDataSourceError.Size = new System.Drawing.Size(79, 19);
            this.lblSrcDataSourceError.TabIndex = 18;
            this.lblSrcDataSourceError.Text = "שדה חובה";
            this.lblSrcDataSourceError.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSrcDataSourceError.Visible = false;
            // 
            // lblSrcPasswordError
            // 
            this.lblSrcPasswordError.AutoSize = true;
            this.lblSrcPasswordError.BackColor = System.Drawing.Color.White;
            this.lblSrcPasswordError.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblSrcPasswordError.ForeColor = System.Drawing.Color.Red;
            this.lblSrcPasswordError.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblSrcPasswordError.Location = new System.Drawing.Point(220, 68);
            this.lblSrcPasswordError.Name = "lblSrcPasswordError";
            this.lblSrcPasswordError.Size = new System.Drawing.Size(79, 19);
            this.lblSrcPasswordError.TabIndex = 17;
            this.lblSrcPasswordError.Text = "שדה חובה";
            this.lblSrcPasswordError.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSrcPasswordError.Visible = false;
            // 
            // lblSrcUserIdError
            // 
            this.lblSrcUserIdError.AutoSize = true;
            this.lblSrcUserIdError.BackColor = System.Drawing.Color.White;
            this.lblSrcUserIdError.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblSrcUserIdError.ForeColor = System.Drawing.Color.Red;
            this.lblSrcUserIdError.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblSrcUserIdError.Location = new System.Drawing.Point(220, 27);
            this.lblSrcUserIdError.Name = "lblSrcUserIdError";
            this.lblSrcUserIdError.Size = new System.Drawing.Size(79, 19);
            this.lblSrcUserIdError.TabIndex = 16;
            this.lblSrcUserIdError.Text = "שדה חובה";
            this.lblSrcUserIdError.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSrcUserIdError.Visible = false;
            // 
            // lblSrcCatalog
            // 
            this.lblSrcCatalog.AutoSize = true;
            this.lblSrcCatalog.Font = new System.Drawing.Font("Arial", 9.75F);
            this.lblSrcCatalog.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblSrcCatalog.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblSrcCatalog.Location = new System.Drawing.Point(6, 149);
            this.lblSrcCatalog.Name = "lblSrcCatalog";
            this.lblSrcCatalog.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblSrcCatalog.Size = new System.Drawing.Size(104, 19);
            this.lblSrcCatalog.TabIndex = 15;
            this.lblSrcCatalog.Text = "Server Name";
            this.lblSrcCatalog.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSrcDataSource
            // 
            this.lblSrcDataSource.AutoSize = true;
            this.lblSrcDataSource.Font = new System.Drawing.Font("Arial", 9.75F);
            this.lblSrcDataSource.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblSrcDataSource.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblSrcDataSource.Location = new System.Drawing.Point(6, 108);
            this.lblSrcDataSource.Name = "lblSrcDataSource";
            this.lblSrcDataSource.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblSrcDataSource.Size = new System.Drawing.Size(101, 19);
            this.lblSrcDataSource.TabIndex = 14;
            this.lblSrcDataSource.Text = "Data Source";
            this.lblSrcDataSource.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtSrcPassword
            // 
            this.txtSrcPassword.Enabled = false;
            this.txtSrcPassword.Font = new System.Drawing.Font("Arial", 9.75F);
            this.txtSrcPassword.Location = new System.Drawing.Point(129, 64);
            this.txtSrcPassword.Name = "txtSrcPassword";
            this.txtSrcPassword.ReadOnly = true;
            this.txtSrcPassword.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtSrcPassword.Size = new System.Drawing.Size(261, 26);
            this.txtSrcPassword.TabIndex = 3;
            this.txtSrcPassword.Text = "sql";
            // 
            // lblSrcPassword
            // 
            this.lblSrcPassword.AutoSize = true;
            this.lblSrcPassword.Font = new System.Drawing.Font("Arial", 9.75F);
            this.lblSrcPassword.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblSrcPassword.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblSrcPassword.Location = new System.Drawing.Point(6, 67);
            this.lblSrcPassword.Name = "lblSrcPassword";
            this.lblSrcPassword.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblSrcPassword.Size = new System.Drawing.Size(80, 19);
            this.lblSrcPassword.TabIndex = 12;
            this.lblSrcPassword.Text = "Password";
            this.lblSrcPassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtSrcUserID
            // 
            this.txtSrcUserID.Enabled = false;
            this.txtSrcUserID.Font = new System.Drawing.Font("Arial", 9.75F);
            this.txtSrcUserID.Location = new System.Drawing.Point(129, 23);
            this.txtSrcUserID.Name = "txtSrcUserID";
            this.txtSrcUserID.ReadOnly = true;
            this.txtSrcUserID.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtSrcUserID.Size = new System.Drawing.Size(261, 26);
            this.txtSrcUserID.TabIndex = 1;
            this.txtSrcUserID.Text = "dba";
            // 
            // lblSrcUserId
            // 
            this.lblSrcUserId.AutoSize = true;
            this.lblSrcUserId.Font = new System.Drawing.Font("Arial", 9.75F);
            this.lblSrcUserId.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblSrcUserId.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblSrcUserId.Location = new System.Drawing.Point(6, 26);
            this.lblSrcUserId.Name = "lblSrcUserId";
            this.lblSrcUserId.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblSrcUserId.Size = new System.Drawing.Size(62, 19);
            this.lblSrcUserId.TabIndex = 10;
            this.lblSrcUserId.Text = "User Id";
            this.lblSrcUserId.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtSrcDataSource
            // 
            this.txtSrcDataSource.Font = new System.Drawing.Font("Arial", 9.75F);
            this.txtSrcDataSource.Location = new System.Drawing.Point(129, 105);
            this.txtSrcDataSource.Name = "txtSrcDataSource";
            this.txtSrcDataSource.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtSrcDataSource.Size = new System.Drawing.Size(261, 26);
            this.txtSrcDataSource.TabIndex = 5;
            this.txtSrcDataSource.TextChanged += new System.EventHandler(this.txtSrcDataSource_TextChanged);
            this.txtSrcDataSource.Leave += new System.EventHandler(this.txtSrcDataSource_Leave);
            // 
            // txtSrcCatalog
            // 
            this.txtSrcCatalog.Font = new System.Drawing.Font("Arial", 9.75F);
            this.txtSrcCatalog.Location = new System.Drawing.Point(129, 146);
            this.txtSrcCatalog.Name = "txtSrcCatalog";
            this.txtSrcCatalog.ReadOnly = true;
            this.txtSrcCatalog.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtSrcCatalog.Size = new System.Drawing.Size(261, 26);
            this.txtSrcCatalog.TabIndex = 7;
            // 
            // grpTarget
            // 
            this.grpTarget.Controls.Add(this.lblTgtCatalogError);
            this.grpTarget.Controls.Add(this.lblTgtDataSourceError);
            this.grpTarget.Controls.Add(this.lblTgtCatalog);
            this.grpTarget.Controls.Add(this.lblTgtDataSource);
            this.grpTarget.Controls.Add(this.txtTgtDataSource);
            this.grpTarget.Controls.Add(this.txtTgtCatalog);
            this.grpTarget.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.grpTarget.ForeColor = System.Drawing.Color.DarkRed;
            this.grpTarget.Location = new System.Drawing.Point(11, 219);
            this.grpTarget.Name = "grpTarget";
            this.grpTarget.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpTarget.Size = new System.Drawing.Size(430, 96);
            this.grpTarget.TabIndex = 2;
            this.grpTarget.TabStop = false;
            this.grpTarget.Text = " מסד נתונים היעדי (SQL Server)";
            // 
            // lblTgtCatalogError
            // 
            this.lblTgtCatalogError.AutoSize = true;
            this.lblTgtCatalogError.BackColor = System.Drawing.Color.White;
            this.lblTgtCatalogError.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblTgtCatalogError.ForeColor = System.Drawing.Color.Red;
            this.lblTgtCatalogError.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblTgtCatalogError.Location = new System.Drawing.Point(223, 67);
            this.lblTgtCatalogError.Name = "lblTgtCatalogError";
            this.lblTgtCatalogError.Size = new System.Drawing.Size(79, 19);
            this.lblTgtCatalogError.TabIndex = 20;
            this.lblTgtCatalogError.Text = "שדה חובה";
            this.lblTgtCatalogError.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTgtCatalogError.Visible = false;
            // 
            // lblTgtDataSourceError
            // 
            this.lblTgtDataSourceError.AutoSize = true;
            this.lblTgtDataSourceError.BackColor = System.Drawing.Color.White;
            this.lblTgtDataSourceError.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblTgtDataSourceError.ForeColor = System.Drawing.Color.Red;
            this.lblTgtDataSourceError.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblTgtDataSourceError.Location = new System.Drawing.Point(223, 26);
            this.lblTgtDataSourceError.Name = "lblTgtDataSourceError";
            this.lblTgtDataSourceError.Size = new System.Drawing.Size(79, 19);
            this.lblTgtDataSourceError.TabIndex = 19;
            this.lblTgtDataSourceError.Text = "שדה חובה";
            this.lblTgtDataSourceError.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTgtDataSourceError.Visible = false;
            // 
            // lblTgtCatalog
            // 
            this.lblTgtCatalog.AutoSize = true;
            this.lblTgtCatalog.Font = new System.Drawing.Font("Arial", 9.75F);
            this.lblTgtCatalog.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblTgtCatalog.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblTgtCatalog.Location = new System.Drawing.Point(6, 67);
            this.lblTgtCatalog.Name = "lblTgtCatalog";
            this.lblTgtCatalog.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblTgtCatalog.Size = new System.Drawing.Size(64, 19);
            this.lblTgtCatalog.TabIndex = 7;
            this.lblTgtCatalog.Text = "Catalog";
            this.lblTgtCatalog.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTgtDataSource
            // 
            this.lblTgtDataSource.AutoSize = true;
            this.lblTgtDataSource.Font = new System.Drawing.Font("Arial", 9.75F);
            this.lblTgtDataSource.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblTgtDataSource.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblTgtDataSource.Location = new System.Drawing.Point(6, 26);
            this.lblTgtDataSource.Name = "lblTgtDataSource";
            this.lblTgtDataSource.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblTgtDataSource.Size = new System.Drawing.Size(101, 19);
            this.lblTgtDataSource.TabIndex = 6;
            this.lblTgtDataSource.Text = "Data Source";
            this.lblTgtDataSource.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtTgtDataSource
            // 
            this.txtTgtDataSource.Font = new System.Drawing.Font("Arial", 9.75F);
            this.txtTgtDataSource.Location = new System.Drawing.Point(132, 23);
            this.txtTgtDataSource.Name = "txtTgtDataSource";
            this.txtTgtDataSource.ReadOnly = true;
            this.txtTgtDataSource.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtTgtDataSource.Size = new System.Drawing.Size(261, 26);
            this.txtTgtDataSource.TabIndex = 4;
            this.txtTgtDataSource.TextChanged += new System.EventHandler(this.txtTgtDataSource_TextChanged);
            // 
            // txtTgtCatalog
            // 
            this.txtTgtCatalog.Font = new System.Drawing.Font("Arial", 9.75F);
            this.txtTgtCatalog.Location = new System.Drawing.Point(132, 64);
            this.txtTgtCatalog.Name = "txtTgtCatalog";
            this.txtTgtCatalog.ReadOnly = true;
            this.txtTgtCatalog.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtTgtCatalog.Size = new System.Drawing.Size(261, 26);
            this.txtTgtCatalog.TabIndex = 6;
            this.txtTgtCatalog.TextChanged += new System.EventHandler(this.txtTgtCatalog_TextChanged);
            // 
            // txtStatus
            // 
            this.txtStatus.BackColor = System.Drawing.SystemColors.Window;
            this.txtStatus.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtStatus.Location = new System.Drawing.Point(14, 539);
            this.txtStatus.Multiline = true;
            this.txtStatus.Name = "txtStatus";
            this.txtStatus.ReadOnly = true;
            this.txtStatus.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtStatus.Size = new System.Drawing.Size(453, 62);
            this.txtStatus.TabIndex = 13;
            this.txtStatus.TabStop = false;
            // 
            // btnTransfer
            // 
            this.btnTransfer.BackColor = System.Drawing.Color.LightBlue;
            this.btnTransfer.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.btnTransfer.ForeColor = System.Drawing.Color.DarkRed;
            this.btnTransfer.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnTransfer.Location = new System.Drawing.Point(117, 615);
            this.btnTransfer.Name = "btnTransfer";
            this.btnTransfer.Size = new System.Drawing.Size(83, 30);
            this.btnTransfer.TabIndex = 15;
            this.btnTransfer.Text = "העברה";
            this.btnTransfer.UseVisualStyleBackColor = false;
            this.btnTransfer.Click += new System.EventHandler(this.btnTransfer_Click);
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.btnClose.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnClose.Location = new System.Drawing.Point(281, 615);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(83, 30);
            this.btnClose.TabIndex = 16;
            this.btnClose.Text = "סגור";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblSrcLibrary
            // 
            this.lblSrcLibrary.AutoSize = true;
            this.lblSrcLibrary.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSrcLibrary.ForeColor = System.Drawing.Color.Black;
            this.lblSrcLibrary.Location = new System.Drawing.Point(6, 28);
            this.lblSrcLibrary.Name = "lblSrcLibrary";
            this.lblSrcLibrary.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblSrcLibrary.Size = new System.Drawing.Size(77, 19);
            this.lblSrcLibrary.TabIndex = 21;
            this.lblSrcLibrary.Text = "Directory";
            this.lblSrcLibrary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtSourceDirectory
            // 
            this.txtSourceDirectory.Font = new System.Drawing.Font("Arial", 9.75F);
            this.txtSourceDirectory.Location = new System.Drawing.Point(134, 25);
            this.txtSourceDirectory.Name = "txtSourceDirectory";
            this.txtSourceDirectory.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtSourceDirectory.Size = new System.Drawing.Size(261, 26);
            this.txtSourceDirectory.TabIndex = 25;
            this.txtSourceDirectory.WordWrap = false;
            this.txtSourceDirectory.TextChanged += new System.EventHandler(this.txtSourceDirectory_TextChanged);
            // 
            // lblSourceDirectoryError
            // 
            this.lblSourceDirectoryError.AutoSize = true;
            this.lblSourceDirectoryError.BackColor = System.Drawing.Color.White;
            this.lblSourceDirectoryError.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblSourceDirectoryError.ForeColor = System.Drawing.Color.Red;
            this.lblSourceDirectoryError.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblSourceDirectoryError.Location = new System.Drawing.Point(225, 28);
            this.lblSourceDirectoryError.Name = "lblSourceDirectoryError";
            this.lblSourceDirectoryError.Size = new System.Drawing.Size(79, 19);
            this.lblSourceDirectoryError.TabIndex = 26;
            this.lblSourceDirectoryError.Text = "שדה חובה";
            this.lblSourceDirectoryError.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSourceDirectoryError.Visible = false;
            // 
            // lblTgtDirectory
            // 
            this.lblTgtDirectory.AutoSize = true;
            this.lblTgtDirectory.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTgtDirectory.ForeColor = System.Drawing.Color.Black;
            this.lblTgtDirectory.Location = new System.Drawing.Point(6, 28);
            this.lblTgtDirectory.Name = "lblTgtDirectory";
            this.lblTgtDirectory.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblTgtDirectory.Size = new System.Drawing.Size(77, 19);
            this.lblTgtDirectory.TabIndex = 22;
            this.lblTgtDirectory.Text = "Directory";
            this.lblTgtDirectory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtDestinationDirectory
            // 
            this.txtDestinationDirectory.Font = new System.Drawing.Font("Arial", 9.75F);
            this.txtDestinationDirectory.Location = new System.Drawing.Point(134, 25);
            this.txtDestinationDirectory.Name = "txtDestinationDirectory";
            this.txtDestinationDirectory.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtDestinationDirectory.Size = new System.Drawing.Size(261, 26);
            this.txtDestinationDirectory.TabIndex = 18;
            this.txtDestinationDirectory.TextChanged += new System.EventHandler(this.txtDestinationDirectory_TextChanged);
            // 
            // lblDestinationDirError
            // 
            this.lblDestinationDirError.AutoSize = true;
            this.lblDestinationDirError.BackColor = System.Drawing.Color.White;
            this.lblDestinationDirError.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblDestinationDirError.ForeColor = System.Drawing.Color.Red;
            this.lblDestinationDirError.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblDestinationDirError.Location = new System.Drawing.Point(225, 28);
            this.lblDestinationDirError.Name = "lblDestinationDirError";
            this.lblDestinationDirError.Size = new System.Drawing.Size(79, 19);
            this.lblDestinationDirError.TabIndex = 25;
            this.lblDestinationDirError.Text = "שדה חובה";
            this.lblDestinationDirError.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblDestinationDirError.Visible = false;
            // 
            // grpFilesTransferDefinition
            // 
            this.grpFilesTransferDefinition.Controls.Add(this.grpDestinationLibrary);
            this.grpFilesTransferDefinition.Controls.Add(this.grpSourceLibrary);
            this.grpFilesTransferDefinition.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpFilesTransferDefinition.Location = new System.Drawing.Point(14, 341);
            this.grpFilesTransferDefinition.Name = "grpFilesTransferDefinition";
            this.grpFilesTransferDefinition.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.grpFilesTransferDefinition.Size = new System.Drawing.Size(453, 189);
            this.grpFilesTransferDefinition.TabIndex = 27;
            this.grpFilesTransferDefinition.TabStop = false;
            this.grpFilesTransferDefinition.Text = "Document Files Transfer Definition";
            // 
            // grpDestinationLibrary
            // 
            this.grpDestinationLibrary.Controls.Add(this.btnDestinationDirectory);
            this.grpDestinationLibrary.Controls.Add(this.lblTgtDirectory);
            this.grpDestinationLibrary.Controls.Add(this.lblDestinationDirError);
            this.grpDestinationLibrary.Controls.Add(this.txtDestinationDirectory);
            this.grpDestinationLibrary.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpDestinationLibrary.ForeColor = System.Drawing.Color.DarkRed;
            this.grpDestinationLibrary.Location = new System.Drawing.Point(11, 120);
            this.grpDestinationLibrary.Name = "grpDestinationLibrary";
            this.grpDestinationLibrary.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpDestinationLibrary.Size = new System.Drawing.Size(431, 59);
            this.grpDestinationLibrary.TabIndex = 1;
            this.grpDestinationLibrary.TabStop = false;
            this.grpDestinationLibrary.Text = "ספריית היעד";
            // 
            // btnDestinationDirectory
            // 
            this.btnDestinationDirectory.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDestinationDirectory.ForeColor = System.Drawing.Color.Black;
            this.btnDestinationDirectory.Location = new System.Drawing.Point(398, 25);
            this.btnDestinationDirectory.Name = "btnDestinationDirectory";
            this.btnDestinationDirectory.Size = new System.Drawing.Size(28, 23);
            this.btnDestinationDirectory.TabIndex = 29;
            this.btnDestinationDirectory.Text = "...";
            this.btnDestinationDirectory.UseVisualStyleBackColor = true;
            this.btnDestinationDirectory.Click += new System.EventHandler(this.btnDestinationDirectory_Click);
            // 
            // grpSourceLibrary
            // 
            this.grpSourceLibrary.Controls.Add(this.txtSplitLibrary);
            this.grpSourceLibrary.Controls.Add(this.lblSplitLibrary);
            this.grpSourceLibrary.Controls.Add(this.btnSourceDirectory);
            this.grpSourceLibrary.Controls.Add(this.lblSourceDirectoryError);
            this.grpSourceLibrary.Controls.Add(this.txtSourceDirectory);
            this.grpSourceLibrary.Controls.Add(this.lblSrcLibrary);
            this.grpSourceLibrary.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpSourceLibrary.ForeColor = System.Drawing.Color.MediumBlue;
            this.grpSourceLibrary.Location = new System.Drawing.Point(11, 27);
            this.grpSourceLibrary.Name = "grpSourceLibrary";
            this.grpSourceLibrary.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpSourceLibrary.Size = new System.Drawing.Size(431, 91);
            this.grpSourceLibrary.TabIndex = 0;
            this.grpSourceLibrary.TabStop = false;
            this.grpSourceLibrary.Text = "ספריית המקור של מסמכים סרוקים";
            // 
            // txtSplitLibrary
            // 
            this.txtSplitLibrary.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSplitLibrary.Location = new System.Drawing.Point(238, 57);
            this.txtSplitLibrary.Name = "txtSplitLibrary";
            this.txtSplitLibrary.ReadOnly = true;
            this.txtSplitLibrary.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtSplitLibrary.Size = new System.Drawing.Size(50, 26);
            this.txtSplitLibrary.TabIndex = 32;
            this.txtSplitLibrary.Text = "TEST";
            this.txtSplitLibrary.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblSplitLibrary
            // 
            this.lblSplitLibrary.AutoSize = true;
            this.lblSplitLibrary.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSplitLibrary.ForeColor = System.Drawing.Color.Black;
            this.lblSplitLibrary.Location = new System.Drawing.Point(134, 61);
            this.lblSplitLibrary.Name = "lblSplitLibrary";
            this.lblSplitLibrary.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblSplitLibrary.Size = new System.Drawing.Size(97, 19);
            this.lblSplitLibrary.TabIndex = 31;
            this.lblSplitLibrary.Text = "Split Library";
            this.lblSplitLibrary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnSourceDirectory
            // 
            this.btnSourceDirectory.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSourceDirectory.ForeColor = System.Drawing.Color.Black;
            this.btnSourceDirectory.Location = new System.Drawing.Point(398, 25);
            this.btnSourceDirectory.Name = "btnSourceDirectory";
            this.btnSourceDirectory.Size = new System.Drawing.Size(28, 23);
            this.btnSourceDirectory.TabIndex = 30;
            this.btnSourceDirectory.Text = "...";
            this.btnSourceDirectory.UseVisualStyleBackColor = true;
            this.btnSourceDirectory.Click += new System.EventHandler(this.btnSourceDirectory_Click);
            // 
            // btnTransferMode
            // 
            this.btnTransferMode.BackColor = System.Drawing.Color.LimeGreen;
            this.btnTransferMode.Enabled = false;
            this.btnTransferMode.FlatAppearance.BorderSize = 0;
            this.btnTransferMode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTransferMode.Location = new System.Drawing.Point(71, 613);
            this.btnTransferMode.Name = "btnTransferMode";
            this.btnTransferMode.Size = new System.Drawing.Size(15, 15);
            this.btnTransferMode.TabIndex = 29;
            this.btnTransferMode.UseVisualStyleBackColor = false;
            this.btnTransferMode.Visible = false;
            // 
            // lblTransferMode
            // 
            this.lblTransferMode.AutoSize = true;
            this.lblTransferMode.Location = new System.Drawing.Point(9, 612);
            this.lblTransferMode.Name = "lblTransferMode";
            this.lblTransferMode.Size = new System.Drawing.Size(72, 20);
            this.lblTransferMode.TabIndex = 30;
            this.lblTransferMode.Text = "Transfer";
            this.lblTransferMode.Visible = false;
            // 
            // btnTransferModeAlt
            // 
            this.btnTransferModeAlt.BackColor = System.Drawing.Color.Orange;
            this.btnTransferModeAlt.Enabled = false;
            this.btnTransferModeAlt.FlatAppearance.BorderSize = 0;
            this.btnTransferModeAlt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTransferModeAlt.Location = new System.Drawing.Point(71, 626);
            this.btnTransferModeAlt.Name = "btnTransferModeAlt";
            this.btnTransferModeAlt.Size = new System.Drawing.Size(15, 15);
            this.btnTransferModeAlt.TabIndex = 31;
            this.btnTransferModeAlt.UseVisualStyleBackColor = false;
            this.btnTransferModeAlt.Visible = false;
            // 
            // lblUpdateMode
            // 
            this.lblUpdateMode.AutoSize = true;
            this.lblUpdateMode.Location = new System.Drawing.Point(9, 625);
            this.lblUpdateMode.Name = "lblUpdateMode";
            this.lblUpdateMode.Size = new System.Drawing.Size(71, 20);
            this.lblUpdateMode.TabIndex = 32;
            this.lblUpdateMode.Text = "AddNew";
            this.lblUpdateMode.Visible = false;
            // 
            // TransForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightCyan;
            this.ClientSize = new System.Drawing.Size(479, 651);
            this.Controls.Add(this.lblUpdateMode);
            this.Controls.Add(this.btnTransferModeAlt);
            this.Controls.Add(this.lblTransferMode);
            this.Controls.Add(this.btnTransferMode);
            this.Controls.Add(this.grpFilesTransferDefinition);
            this.Controls.Add(this.btnTransfer);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.txtStatus);
            this.Controls.Add(this.grpConnString);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TransForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = " העברת קבצים";
            this.grpConnString.ResumeLayout(false);
            this.grpSource.ResumeLayout(false);
            this.grpSource.PerformLayout();
            this.grpTarget.ResumeLayout(false);
            this.grpTarget.PerformLayout();
            this.grpFilesTransferDefinition.ResumeLayout(false);
            this.grpDestinationLibrary.ResumeLayout(false);
            this.grpDestinationLibrary.PerformLayout();
            this.grpSourceLibrary.ResumeLayout(false);
            this.grpSourceLibrary.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.GroupBox grpSource;
        private System.Windows.Forms.Label lblSrcCatalogError;
        private System.Windows.Forms.Label lblSrcDataSourceError;
        private System.Windows.Forms.Label lblSrcPasswordError;
        private System.Windows.Forms.Label lblSrcUserIdError;
        private System.Windows.Forms.Label lblSrcCatalog;
        private System.Windows.Forms.Label lblSrcDataSource;
        private System.Windows.Forms.TextBox txtSrcPassword;
        private System.Windows.Forms.Label lblSrcPassword;
        private System.Windows.Forms.TextBox txtSrcUserID;
        private System.Windows.Forms.Label lblSrcUserId;
        private System.Windows.Forms.TextBox txtSrcDataSource;
        private System.Windows.Forms.TextBox txtSrcCatalog;
        private System.Windows.Forms.GroupBox grpTarget;
        private System.Windows.Forms.Label lblTgtCatalogError;
        private System.Windows.Forms.Label lblTgtDataSourceError;
        private System.Windows.Forms.Label lblTgtCatalog;
        private System.Windows.Forms.Label lblTgtDataSource;
        private System.Windows.Forms.TextBox txtTgtDataSource;
        private System.Windows.Forms.TextBox txtTgtCatalog;
        private System.Windows.Forms.TextBox txtStatus;
        private System.Windows.Forms.Button btnTransfer;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.GroupBox grpConnString;
        private System.Windows.Forms.Label lblSrcLibrary;
        private System.Windows.Forms.TextBox txtSourceDirectory;
        private System.Windows.Forms.Label lblSourceDirectoryError;
        private System.Windows.Forms.Label lblTgtDirectory;
        private System.Windows.Forms.TextBox txtDestinationDirectory;
        private System.Windows.Forms.Label lblDestinationDirError;
        private System.Windows.Forms.GroupBox grpFilesTransferDefinition;
        private System.Windows.Forms.GroupBox grpSourceLibrary;
        private System.Windows.Forms.GroupBox grpDestinationLibrary;
        private System.Windows.Forms.Button btnTransferMode;
        private System.Windows.Forms.Label lblTransferMode;
        private System.Windows.Forms.Button btnTransferModeAlt;
        private System.Windows.Forms.Label lblUpdateMode;
        private System.Windows.Forms.Button btnDestinationDirectory;
        private System.Windows.Forms.Button btnSourceDirectory;
        private System.Windows.Forms.TextBox txtSplitLibrary;
        private System.Windows.Forms.Label lblSplitLibrary;
    }
}

