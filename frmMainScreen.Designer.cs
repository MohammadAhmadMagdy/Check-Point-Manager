namespace Check_Point_Manager
{
    partial class frmMainScreen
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMainScreen));
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblAppVersion = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnMinimize = new System.Windows.Forms.Button();
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblCurrentUser = new System.Windows.Forms.Label();
            this.lblUserName = new System.Windows.Forms.Label();
            this.pnlItemsList = new System.Windows.Forms.Panel();
            this.btnClearNewItems = new System.Windows.Forms.Button();
            this.pcbItemsSearchIcon = new System.Windows.Forms.PictureBox();
            this.btnAddToGroup = new System.Windows.Forms.Button();
            this.lblItemRecords = new System.Windows.Forms.Label();
            this.dgvAllStockList = new System.Windows.Forms.DataGridView();
            this.cmsItemOptions = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.recordItemVariationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnSelectAll = new System.Windows.Forms.Button();
            this.cmbItemsFilterBy = new System.Windows.Forms.ComboBox();
            this.txbFilterValue = new System.Windows.Forms.TextBox();
            this.pcbItemsList = new System.Windows.Forms.PictureBox();
            this.lblItemsListTitle = new System.Windows.Forms.Label();
            this.pnlAllItemsSep = new System.Windows.Forms.Panel();
            this.chbFastMode = new System.Windows.Forms.CheckBox();
            this.btnVariationList = new System.Windows.Forms.Button();
            this.btnTalabatSync = new System.Windows.Forms.Button();
            this.btnCustomers = new System.Windows.Forms.Button();
            this.btnRequests = new System.Windows.Forms.Button();
            this.btnUsers = new System.Windows.Forms.Button();
            this.pnlGroupsList = new System.Windows.Forms.Panel();
            this.btnRemoveItems = new System.Windows.Forms.Button();
            this.pcbGroupSearchIcon = new System.Windows.Forms.PictureBox();
            this.lblGroupRecord = new System.Windows.Forms.Label();
            this.btnGroupsSelectAll = new System.Windows.Forms.Button();
            this.pcbGroupsBackground = new System.Windows.Forms.PictureBox();
            this.dgvGroupItems = new System.Windows.Forms.DataGridView();
            this.cmbGroups = new System.Windows.Forms.ComboBox();
            this.cmbGroupsFilterBy = new System.Windows.Forms.ComboBox();
            this.txbGroupsFilterValue = new System.Windows.Forms.TextBox();
            this.pcbGroupsList = new System.Windows.Forms.PictureBox();
            this.pnlGroupsListSep = new System.Windows.Forms.Panel();
            this.lblGroupsListTitle = new System.Windows.Forms.Label();
            this.btnExportFile = new System.Windows.Forms.Button();
            this.btnManageGroups = new System.Windows.Forms.Button();
            this.pnlAction = new System.Windows.Forms.Panel();
            this.panelSep3 = new System.Windows.Forms.Panel();
            this.panelSep5 = new System.Windows.Forms.Panel();
            this.panelSep4 = new System.Windows.Forms.Panel();
            this.panelSep2 = new System.Windows.Forms.Panel();
            this.panelSep1 = new System.Windows.Forms.Panel();
            this.btnSettings = new System.Windows.Forms.Button();
            this.btnCheckHistory = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblLastStockUpdateTitle = new System.Windows.Forms.Label();
            this.lblLastStockUpdate = new System.Windows.Forms.Label();
            this.pcbIcon = new System.Windows.Forms.PictureBox();
            this.pnlBottomBar = new System.Windows.Forms.Panel();
            this.lblToday = new System.Windows.Forms.Label();
            this.lblLastGroupChecked = new System.Windows.Forms.Label();
            this.lblLastGroupCheckedTitle = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.pnlStatus = new System.Windows.Forms.Panel();
            this.pnlTop.SuspendLayout();
            this.pnlItemsList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pcbItemsSearchIcon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllStockList)).BeginInit();
            this.cmsItemOptions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pcbItemsList)).BeginInit();
            this.pnlGroupsList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pcbGroupSearchIcon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbGroupsBackground)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGroupItems)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbGroupsList)).BeginInit();
            this.pnlAction.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pcbIcon)).BeginInit();
            this.pnlBottomBar.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.pnlStatus.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(78)))), ((int)(((byte)(122)))));
            this.pnlTop.Controls.Add(this.lblAppVersion);
            this.pnlTop.Controls.Add(this.btnExit);
            this.pnlTop.Controls.Add(this.btnMinimize);
            this.pnlTop.Controls.Add(this.lblHeader);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1347, 35);
            this.pnlTop.TabIndex = 0;
            this.pnlTop.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pnlTop_MouseDown);
            // 
            // lblAppVersion
            // 
            this.lblAppVersion.AutoSize = true;
            this.lblAppVersion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblAppVersion.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAppVersion.ForeColor = System.Drawing.Color.White;
            this.lblAppVersion.Location = new System.Drawing.Point(250, 14);
            this.lblAppVersion.Name = "lblAppVersion";
            this.lblAppVersion.Size = new System.Drawing.Size(26, 15);
            this.lblAppVersion.TabIndex = 34;
            this.lblAppVersion.Text = "Ver.";
            this.lblAppVersion.DoubleClick += new System.EventHandler(this.lblAppVersion_DoubleClick);
            // 
            // btnExit
            // 
            this.btnExit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExit.BackgroundImage = global::Check_Point_Manager.Properties.Resources.close_60;
            this.btnExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnExit.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnExit.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(61)))), ((int)(((byte)(97)))));
            this.btnExit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(92)))), ((int)(((byte)(141)))));
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Location = new System.Drawing.Point(1315, 5);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(25, 24);
            this.btnExit.TabIndex = 3;
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnMinimize
            // 
            this.btnMinimize.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMinimize.BackgroundImage = global::Check_Point_Manager.Properties.Resources.minimize_60;
            this.btnMinimize.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(61)))), ((int)(((byte)(97)))));
            this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(92)))), ((int)(((byte)(141)))));
            this.btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMinimize.Location = new System.Drawing.Point(1284, 5);
            this.btnMinimize.Name = "btnMinimize";
            this.btnMinimize.Size = new System.Drawing.Size(25, 24);
            this.btnMinimize.TabIndex = 2;
            this.btnMinimize.UseVisualStyleBackColor = true;
            this.btnMinimize.Click += new System.EventHandler(this.btnMinimize_Click);
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Location = new System.Drawing.Point(35, 2);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(218, 30);
            this.lblHeader.TabIndex = 2;
            this.lblHeader.Text = "Checkpoint Manager";
            // 
            // lblCurrentUser
            // 
            this.lblCurrentUser.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCurrentUser.AutoSize = true;
            this.lblCurrentUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblCurrentUser.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrentUser.ForeColor = System.Drawing.Color.White;
            this.lblCurrentUser.Location = new System.Drawing.Point(1110, 6);
            this.lblCurrentUser.Name = "lblCurrentUser";
            this.lblCurrentUser.Size = new System.Drawing.Size(93, 17);
            this.lblCurrentUser.TabIndex = 35;
            this.lblCurrentUser.Text = "Current User :";
            // 
            // lblUserName
            // 
            this.lblUserName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUserName.AutoSize = true;
            this.lblUserName.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblUserName.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserName.ForeColor = System.Drawing.Color.White;
            this.lblUserName.Location = new System.Drawing.Point(1209, 6);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(44, 17);
            this.lblUserName.TabIndex = 36;
            this.lblUserName.Text = "??????";
            // 
            // pnlItemsList
            // 
            this.pnlItemsList.AutoSize = true;
            this.pnlItemsList.BackColor = System.Drawing.Color.White;
            this.pnlItemsList.Controls.Add(this.btnClearNewItems);
            this.pnlItemsList.Controls.Add(this.pcbItemsSearchIcon);
            this.pnlItemsList.Controls.Add(this.btnAddToGroup);
            this.pnlItemsList.Controls.Add(this.lblItemRecords);
            this.pnlItemsList.Controls.Add(this.dgvAllStockList);
            this.pnlItemsList.Controls.Add(this.btnSelectAll);
            this.pnlItemsList.Controls.Add(this.cmbItemsFilterBy);
            this.pnlItemsList.Controls.Add(this.txbFilterValue);
            this.pnlItemsList.Controls.Add(this.pcbItemsList);
            this.pnlItemsList.Controls.Add(this.lblItemsListTitle);
            this.pnlItemsList.Controls.Add(this.pnlAllItemsSep);
            this.pnlItemsList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlItemsList.Location = new System.Drawing.Point(3, 3);
            this.pnlItemsList.Name = "pnlItemsList";
            this.pnlItemsList.Size = new System.Drawing.Size(664, 566);
            this.pnlItemsList.TabIndex = 2;
            // 
            // btnClearNewItems
            // 
            this.btnClearNewItems.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(115)))), ((int)(((byte)(170)))));
            this.btnClearNewItems.FlatAppearance.BorderSize = 0;
            this.btnClearNewItems.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(61)))), ((int)(((byte)(97)))));
            this.btnClearNewItems.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(92)))), ((int)(((byte)(141)))));
            this.btnClearNewItems.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearNewItems.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearNewItems.ForeColor = System.Drawing.Color.White;
            this.btnClearNewItems.Location = new System.Drawing.Point(212, 59);
            this.btnClearNewItems.Name = "btnClearNewItems";
            this.btnClearNewItems.Size = new System.Drawing.Size(125, 21);
            this.btnClearNewItems.TabIndex = 31;
            this.btnClearNewItems.Text = "Clear New Items";
            this.btnClearNewItems.UseVisualStyleBackColor = false;
            this.btnClearNewItems.Click += new System.EventHandler(this.btnClearNewItems_Click);
            // 
            // pcbItemsSearchIcon
            // 
            this.pcbItemsSearchIcon.BackColor = System.Drawing.Color.Transparent;
            this.pcbItemsSearchIcon.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.pcbItemsSearchIcon.Image = global::Check_Point_Manager.Properties.Resources.search_icon;
            this.pcbItemsSearchIcon.Location = new System.Drawing.Point(459, 62);
            this.pcbItemsSearchIcon.Name = "pcbItemsSearchIcon";
            this.pcbItemsSearchIcon.Size = new System.Drawing.Size(16, 16);
            this.pcbItemsSearchIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pcbItemsSearchIcon.TabIndex = 29;
            this.pcbItemsSearchIcon.TabStop = false;
            this.pcbItemsSearchIcon.Click += new System.EventHandler(this.pcbItemsSearchIcon_Click);
            // 
            // btnAddToGroup
            // 
            this.btnAddToGroup.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddToGroup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(115)))), ((int)(((byte)(170)))));
            this.btnAddToGroup.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnAddToGroup.FlatAppearance.BorderSize = 0;
            this.btnAddToGroup.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(61)))), ((int)(((byte)(97)))));
            this.btnAddToGroup.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(92)))), ((int)(((byte)(141)))));
            this.btnAddToGroup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddToGroup.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold);
            this.btnAddToGroup.ForeColor = System.Drawing.Color.White;
            this.btnAddToGroup.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnAddToGroup.Location = new System.Drawing.Point(563, 59);
            this.btnAddToGroup.Margin = new System.Windows.Forms.Padding(0);
            this.btnAddToGroup.Name = "btnAddToGroup";
            this.btnAddToGroup.Size = new System.Drawing.Size(91, 21);
            this.btnAddToGroup.TabIndex = 26;
            this.btnAddToGroup.Text = "Add (F2)";
            this.btnAddToGroup.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnAddToGroup.UseVisualStyleBackColor = false;
            this.btnAddToGroup.Click += new System.EventHandler(this.btnAddToGroup_Click);
            // 
            // lblItemRecords
            // 
            this.lblItemRecords.AutoSize = true;
            this.lblItemRecords.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblItemRecords.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemRecords.ForeColor = System.Drawing.Color.Black;
            this.lblItemRecords.Location = new System.Drawing.Point(145, 17);
            this.lblItemRecords.Name = "lblItemRecords";
            this.lblItemRecords.Size = new System.Drawing.Size(22, 15);
            this.lblItemRecords.TabIndex = 24;
            this.lblItemRecords.Text = "???";
            // 
            // dgvAllStockList
            // 
            this.dgvAllStockList.AllowUserToAddRows = false;
            this.dgvAllStockList.AllowUserToDeleteRows = false;
            this.dgvAllStockList.AllowUserToOrderColumns = true;
            this.dgvAllStockList.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvAllStockList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAllStockList.BackgroundColor = System.Drawing.Color.White;
            this.dgvAllStockList.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Tahoma", 8F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvAllStockList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvAllStockList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAllStockList.ContextMenuStrip = this.cmsItemOptions;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 8F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.SkyBlue;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvAllStockList.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvAllStockList.Location = new System.Drawing.Point(11, 86);
            this.dgvAllStockList.Name = "dgvAllStockList";
            this.dgvAllStockList.RowHeadersVisible = false;
            this.dgvAllStockList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAllStockList.Size = new System.Drawing.Size(643, 472);
            this.dgvAllStockList.TabIndex = 22;
            this.dgvAllStockList.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this._dgv_CellBeginEdit);
            this.dgvAllStockList.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this._dgv_CellContentClick);
            this.dgvAllStockList.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAllStockList_CellDoubleClick);
            this.dgvAllStockList.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvAllStockList_CellFormatting);
            this.dgvAllStockList.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this._dgvSelectEntireRowByRightClick);
            this.dgvAllStockList.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dgv_CellPainting);
            this.dgvAllStockList.ColumnHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgv_ColumnHeaderMouseClick);
            // 
            // cmsItemOptions
            // 
            this.cmsItemOptions.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.recordItemVariationToolStripMenuItem});
            this.cmsItemOptions.Name = "cmsItemOptions";
            this.cmsItemOptions.Size = new System.Drawing.Size(188, 26);
            // 
            // recordItemVariationToolStripMenuItem
            // 
            this.recordItemVariationToolStripMenuItem.Image = global::Check_Point_Manager.Properties.Resources.Variation_48;
            this.recordItemVariationToolStripMenuItem.Name = "recordItemVariationToolStripMenuItem";
            this.recordItemVariationToolStripMenuItem.Size = new System.Drawing.Size(187, 22);
            this.recordItemVariationToolStripMenuItem.Text = "Record Item Variation";
            this.recordItemVariationToolStripMenuItem.Click += new System.EventHandler(this.recordItemVariationToolStripMenuItem_Click);
            // 
            // btnSelectAll
            // 
            this.btnSelectAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(115)))), ((int)(((byte)(170)))));
            this.btnSelectAll.FlatAppearance.BorderSize = 0;
            this.btnSelectAll.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(61)))), ((int)(((byte)(97)))));
            this.btnSelectAll.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(92)))), ((int)(((byte)(141)))));
            this.btnSelectAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSelectAll.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSelectAll.ForeColor = System.Drawing.Color.White;
            this.btnSelectAll.Location = new System.Drawing.Point(483, 59);
            this.btnSelectAll.Name = "btnSelectAll";
            this.btnSelectAll.Size = new System.Drawing.Size(62, 21);
            this.btnSelectAll.TabIndex = 20;
            this.btnSelectAll.Text = "Select All";
            this.btnSelectAll.UseVisualStyleBackColor = false;
            this.btnSelectAll.Click += new System.EventHandler(this.btnSelectAll_Click);
            // 
            // cmbItemsFilterBy
            // 
            this.cmbItemsFilterBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbItemsFilterBy.FormattingEnabled = true;
            this.cmbItemsFilterBy.Items.AddRange(new object[] {
            "None",
            "Item Code",
            "Description",
            "Group Name",
            "Not Assigned Items",
            "Newly Added Items"});
            this.cmbItemsFilterBy.Location = new System.Drawing.Point(11, 59);
            this.cmbItemsFilterBy.Name = "cmbItemsFilterBy";
            this.cmbItemsFilterBy.Size = new System.Drawing.Size(195, 21);
            this.cmbItemsFilterBy.TabIndex = 7;
            this.cmbItemsFilterBy.SelectedIndexChanged += new System.EventHandler(this.cmbFilterBy_SelectedIndexChanged);
            // 
            // txbFilterValue
            // 
            this.txbFilterValue.Location = new System.Drawing.Point(212, 60);
            this.txbFilterValue.Name = "txbFilterValue";
            this.txbFilterValue.Size = new System.Drawing.Size(265, 20);
            this.txbFilterValue.TabIndex = 8;
            this.txbFilterValue.TextChanged += new System.EventHandler(this.txbFilterValue_TextChanged);
            this.txbFilterValue.Enter += new System.EventHandler(this.txbFilterValue_Enter);
            this.txbFilterValue.Leave += new System.EventHandler(this.txbFilterValue_Leave);
            // 
            // pcbItemsList
            // 
            this.pcbItemsList.Image = global::Check_Point_Manager.Properties.Resources.touch;
            this.pcbItemsList.Location = new System.Drawing.Point(11, 13);
            this.pcbItemsList.Name = "pcbItemsList";
            this.pcbItemsList.Size = new System.Drawing.Size(29, 21);
            this.pcbItemsList.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pcbItemsList.TabIndex = 2;
            this.pcbItemsList.TabStop = false;
            // 
            // lblItemsListTitle
            // 
            this.lblItemsListTitle.AutoSize = true;
            this.lblItemsListTitle.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemsListTitle.Location = new System.Drawing.Point(38, 13);
            this.lblItemsListTitle.Name = "lblItemsListTitle";
            this.lblItemsListTitle.Size = new System.Drawing.Size(101, 20);
            this.lblItemsListTitle.TabIndex = 1;
            this.lblItemsListTitle.Text = "All Items List";
            // 
            // pnlAllItemsSep
            // 
            this.pnlAllItemsSep.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlAllItemsSep.BackColor = System.Drawing.Color.LightGray;
            this.pnlAllItemsSep.Location = new System.Drawing.Point(10, 42);
            this.pnlAllItemsSep.Name = "pnlAllItemsSep";
            this.pnlAllItemsSep.Size = new System.Drawing.Size(644, 2);
            this.pnlAllItemsSep.TabIndex = 0;
            // 
            // chbFastMode
            // 
            this.chbFastMode.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chbFastMode.AutoSize = true;
            this.chbFastMode.ForeColor = System.Drawing.Color.DarkBlue;
            this.chbFastMode.Location = new System.Drawing.Point(583, 95);
            this.chbFastMode.Name = "chbFastMode";
            this.chbFastMode.Size = new System.Drawing.Size(76, 17);
            this.chbFastMode.TabIndex = 25;
            this.chbFastMode.Text = "Fast Mode";
            this.chbFastMode.UseVisualStyleBackColor = true;
            // 
            // btnVariationList
            // 
            this.btnVariationList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(115)))), ((int)(((byte)(170)))));
            this.btnVariationList.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnVariationList.FlatAppearance.BorderSize = 0;
            this.btnVariationList.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(61)))), ((int)(((byte)(97)))));
            this.btnVariationList.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(92)))), ((int)(((byte)(141)))));
            this.btnVariationList.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVariationList.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVariationList.ForeColor = System.Drawing.Color.White;
            this.btnVariationList.Image = global::Check_Point_Manager.Properties.Resources.Variations_42;
            this.btnVariationList.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnVariationList.Location = new System.Drawing.Point(636, 3);
            this.btnVariationList.Name = "btnVariationList";
            this.btnVariationList.Size = new System.Drawing.Size(93, 66);
            this.btnVariationList.TabIndex = 30;
            this.btnVariationList.Text = "Variations List";
            this.btnVariationList.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnVariationList.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnVariationList.UseVisualStyleBackColor = false;
            this.btnVariationList.Click += new System.EventHandler(this.btnVariationList_Click);
            // 
            // btnTalabatSync
            // 
            this.btnTalabatSync.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnTalabatSync.FlatAppearance.BorderSize = 0;
            this.btnTalabatSync.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(61)))), ((int)(((byte)(97)))));
            this.btnTalabatSync.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(92)))), ((int)(((byte)(141)))));
            this.btnTalabatSync.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTalabatSync.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTalabatSync.ForeColor = System.Drawing.Color.White;
            this.btnTalabatSync.Image = global::Check_Point_Manager.Properties.Resources.talabat_42;
            this.btnTalabatSync.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnTalabatSync.Location = new System.Drawing.Point(425, 3);
            this.btnTalabatSync.Name = "btnTalabatSync";
            this.btnTalabatSync.Size = new System.Drawing.Size(93, 66);
            this.btnTalabatSync.TabIndex = 37;
            this.btnTalabatSync.Text = "Talabat Sync";
            this.btnTalabatSync.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnTalabatSync.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnTalabatSync.UseVisualStyleBackColor = false;
            this.btnTalabatSync.Click += new System.EventHandler(this.btnTalabatSync_Click);
            // 
            // btnCustomers
            // 
            this.btnCustomers.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnCustomers.FlatAppearance.BorderSize = 0;
            this.btnCustomers.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(61)))), ((int)(((byte)(97)))));
            this.btnCustomers.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(92)))), ((int)(((byte)(141)))));
            this.btnCustomers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCustomers.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCustomers.ForeColor = System.Drawing.Color.White;
            this.btnCustomers.Image = global::Check_Point_Manager.Properties.Resources.Customers_42;
            this.btnCustomers.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnCustomers.Location = new System.Drawing.Point(214, 3);
            this.btnCustomers.Name = "btnCustomers";
            this.btnCustomers.Size = new System.Drawing.Size(93, 66);
            this.btnCustomers.TabIndex = 36;
            this.btnCustomers.Text = "Customers";
            this.btnCustomers.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnCustomers.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnCustomers.UseVisualStyleBackColor = false;
            this.btnCustomers.Click += new System.EventHandler(this.btnCustomers_Click);
            // 
            // btnRequests
            // 
            this.btnRequests.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnRequests.FlatAppearance.BorderSize = 0;
            this.btnRequests.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(61)))), ((int)(((byte)(97)))));
            this.btnRequests.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(92)))), ((int)(((byte)(141)))));
            this.btnRequests.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRequests.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRequests.ForeColor = System.Drawing.Color.White;
            this.btnRequests.Image = global::Check_Point_Manager.Properties.Resources.Requests_42;
            this.btnRequests.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnRequests.Location = new System.Drawing.Point(315, 3);
            this.btnRequests.Name = "btnRequests";
            this.btnRequests.Size = new System.Drawing.Size(93, 66);
            this.btnRequests.TabIndex = 35;
            this.btnRequests.Text = "Requests";
            this.btnRequests.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnRequests.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnRequests.UseVisualStyleBackColor = false;
            this.btnRequests.Click += new System.EventHandler(this.btnRequests_Click);
            // 
            // btnUsers
            // 
            this.btnUsers.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnUsers.FlatAppearance.BorderSize = 0;
            this.btnUsers.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(61)))), ((int)(((byte)(97)))));
            this.btnUsers.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(92)))), ((int)(((byte)(141)))));
            this.btnUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUsers.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUsers.ForeColor = System.Drawing.Color.White;
            this.btnUsers.Image = global::Check_Point_Manager.Properties.Resources.Users2_42;
            this.btnUsers.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnUsers.Location = new System.Drawing.Point(113, 3);
            this.btnUsers.Name = "btnUsers";
            this.btnUsers.Size = new System.Drawing.Size(93, 66);
            this.btnUsers.TabIndex = 34;
            this.btnUsers.Text = "Users";
            this.btnUsers.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnUsers.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnUsers.UseVisualStyleBackColor = false;
            this.btnUsers.Click += new System.EventHandler(this.btnUsers_Click);
            // 
            // pnlGroupsList
            // 
            this.pnlGroupsList.AutoSize = true;
            this.pnlGroupsList.BackColor = System.Drawing.Color.White;
            this.pnlGroupsList.Controls.Add(this.btnRemoveItems);
            this.pnlGroupsList.Controls.Add(this.pcbGroupSearchIcon);
            this.pnlGroupsList.Controls.Add(this.chbFastMode);
            this.pnlGroupsList.Controls.Add(this.lblGroupRecord);
            this.pnlGroupsList.Controls.Add(this.btnGroupsSelectAll);
            this.pnlGroupsList.Controls.Add(this.pcbGroupsBackground);
            this.pnlGroupsList.Controls.Add(this.dgvGroupItems);
            this.pnlGroupsList.Controls.Add(this.cmbGroups);
            this.pnlGroupsList.Controls.Add(this.cmbGroupsFilterBy);
            this.pnlGroupsList.Controls.Add(this.txbGroupsFilterValue);
            this.pnlGroupsList.Controls.Add(this.pcbGroupsList);
            this.pnlGroupsList.Controls.Add(this.pnlGroupsListSep);
            this.pnlGroupsList.Controls.Add(this.lblGroupsListTitle);
            this.pnlGroupsList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGroupsList.Location = new System.Drawing.Point(673, 3);
            this.pnlGroupsList.Name = "pnlGroupsList";
            this.pnlGroupsList.Size = new System.Drawing.Size(664, 566);
            this.pnlGroupsList.TabIndex = 3;
            // 
            // btnRemoveItems
            // 
            this.btnRemoveItems.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRemoveItems.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(115)))), ((int)(((byte)(170)))));
            this.btnRemoveItems.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnRemoveItems.FlatAppearance.BorderSize = 0;
            this.btnRemoveItems.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(61)))), ((int)(((byte)(97)))));
            this.btnRemoveItems.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(92)))), ((int)(((byte)(141)))));
            this.btnRemoveItems.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveItems.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold);
            this.btnRemoveItems.ForeColor = System.Drawing.Color.White;
            this.btnRemoveItems.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRemoveItems.Location = new System.Drawing.Point(563, 60);
            this.btnRemoveItems.Margin = new System.Windows.Forms.Padding(0);
            this.btnRemoveItems.Name = "btnRemoveItems";
            this.btnRemoveItems.Size = new System.Drawing.Size(91, 21);
            this.btnRemoveItems.TabIndex = 27;
            this.btnRemoveItems.Text = "Remove (F3)";
            this.btnRemoveItems.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnRemoveItems.UseVisualStyleBackColor = false;
            this.btnRemoveItems.Click += new System.EventHandler(this.btnRemoveItems_Click);
            // 
            // pcbGroupSearchIcon
            // 
            this.pcbGroupSearchIcon.BackColor = System.Drawing.Color.Transparent;
            this.pcbGroupSearchIcon.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.pcbGroupSearchIcon.Image = global::Check_Point_Manager.Properties.Resources.search_icon;
            this.pcbGroupSearchIcon.Location = new System.Drawing.Point(458, 62);
            this.pcbGroupSearchIcon.Name = "pcbGroupSearchIcon";
            this.pcbGroupSearchIcon.Size = new System.Drawing.Size(16, 16);
            this.pcbGroupSearchIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pcbGroupSearchIcon.TabIndex = 30;
            this.pcbGroupSearchIcon.TabStop = false;
            this.pcbGroupSearchIcon.Click += new System.EventHandler(this.pcbGroupSearchIcon_Click);
            // 
            // lblGroupRecord
            // 
            this.lblGroupRecord.AutoSize = true;
            this.lblGroupRecord.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblGroupRecord.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGroupRecord.ForeColor = System.Drawing.Color.Black;
            this.lblGroupRecord.Location = new System.Drawing.Point(140, 17);
            this.lblGroupRecord.Name = "lblGroupRecord";
            this.lblGroupRecord.Size = new System.Drawing.Size(22, 15);
            this.lblGroupRecord.TabIndex = 29;
            this.lblGroupRecord.Text = "???";
            // 
            // btnGroupsSelectAll
            // 
            this.btnGroupsSelectAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(115)))), ((int)(((byte)(170)))));
            this.btnGroupsSelectAll.FlatAppearance.BorderSize = 0;
            this.btnGroupsSelectAll.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(61)))), ((int)(((byte)(97)))));
            this.btnGroupsSelectAll.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(92)))), ((int)(((byte)(141)))));
            this.btnGroupsSelectAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGroupsSelectAll.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold);
            this.btnGroupsSelectAll.ForeColor = System.Drawing.Color.White;
            this.btnGroupsSelectAll.Location = new System.Drawing.Point(480, 60);
            this.btnGroupsSelectAll.Name = "btnGroupsSelectAll";
            this.btnGroupsSelectAll.Size = new System.Drawing.Size(62, 21);
            this.btnGroupsSelectAll.TabIndex = 25;
            this.btnGroupsSelectAll.Text = "Select All";
            this.btnGroupsSelectAll.UseVisualStyleBackColor = false;
            this.btnGroupsSelectAll.Click += new System.EventHandler(this.btnGroupsSelectAll_Click);
            // 
            // pcbGroupsBackground
            // 
            this.pcbGroupsBackground.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pcbGroupsBackground.Enabled = false;
            this.pcbGroupsBackground.Image = global::Check_Point_Manager.Properties.Resources.clipboard;
            this.pcbGroupsBackground.Location = new System.Drawing.Point(13, 122);
            this.pcbGroupsBackground.Name = "pcbGroupsBackground";
            this.pcbGroupsBackground.Size = new System.Drawing.Size(638, 433);
            this.pcbGroupsBackground.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbGroupsBackground.TabIndex = 27;
            this.pcbGroupsBackground.TabStop = false;
            this.pcbGroupsBackground.Paint += new System.Windows.Forms.PaintEventHandler(this.pcbGroupsBackground_Paint);
            // 
            // dgvGroupItems
            // 
            this.dgvGroupItems.AllowUserToAddRows = false;
            this.dgvGroupItems.AllowUserToDeleteRows = false;
            this.dgvGroupItems.AllowUserToOrderColumns = true;
            this.dgvGroupItems.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvGroupItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGroupItems.BackgroundColor = System.Drawing.Color.White;
            this.dgvGroupItems.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Tahoma", 8F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvGroupItems.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvGroupItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Tahoma", 8F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.SkyBlue;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvGroupItems.DefaultCellStyle = dataGridViewCellStyle4;
            this.dgvGroupItems.Location = new System.Drawing.Point(10, 118);
            this.dgvGroupItems.Name = "dgvGroupItems";
            this.dgvGroupItems.RowHeadersVisible = false;
            this.dgvGroupItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGroupItems.Size = new System.Drawing.Size(644, 440);
            this.dgvGroupItems.TabIndex = 26;
            this.dgvGroupItems.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this._dgv_CellBeginEdit);
            this.dgvGroupItems.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this._dgv_CellContentClick);
            this.dgvGroupItems.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvGroupItems_CellDoubleClick);
            this.dgvGroupItems.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this._dgvSelectEntireRowByRightClick);
            this.dgvGroupItems.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dgv_CellPainting);
            this.dgvGroupItems.ColumnHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgv_ColumnHeaderMouseClick);
            // 
            // cmbGroups
            // 
            this.cmbGroups.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbGroups.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbGroups.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.cmbGroups.BackColor = System.Drawing.Color.White;
            this.cmbGroups.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbGroups.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(84)))), ((int)(((byte)(0)))));
            this.cmbGroups.FormattingEnabled = true;
            this.cmbGroups.ItemHeight = 17;
            this.cmbGroups.Location = new System.Drawing.Point(10, 87);
            this.cmbGroups.Name = "cmbGroups";
            this.cmbGroups.Size = new System.Drawing.Size(567, 25);
            this.cmbGroups.TabIndex = 23;
            this.cmbGroups.SelectedIndexChanged += new System.EventHandler(this.cmbGroups_SelectedIndexChanged);
            // 
            // cmbGroupsFilterBy
            // 
            this.cmbGroupsFilterBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGroupsFilterBy.FormattingEnabled = true;
            this.cmbGroupsFilterBy.Items.AddRange(new object[] {
            "None",
            "Item Code",
            "Description"});
            this.cmbGroupsFilterBy.Location = new System.Drawing.Point(10, 59);
            this.cmbGroupsFilterBy.Name = "cmbGroupsFilterBy";
            this.cmbGroupsFilterBy.Size = new System.Drawing.Size(195, 21);
            this.cmbGroupsFilterBy.TabIndex = 7;
            this.cmbGroupsFilterBy.SelectedIndexChanged += new System.EventHandler(this.cmbGroupsFilterBy_SelectedIndexChanged);
            // 
            // txbGroupsFilterValue
            // 
            this.txbGroupsFilterValue.Location = new System.Drawing.Point(211, 60);
            this.txbGroupsFilterValue.Name = "txbGroupsFilterValue";
            this.txbGroupsFilterValue.Size = new System.Drawing.Size(265, 20);
            this.txbGroupsFilterValue.TabIndex = 8;
            this.txbGroupsFilterValue.TextChanged += new System.EventHandler(this.txbGroupsFilterValue_TextChanged);
            this.txbGroupsFilterValue.Enter += new System.EventHandler(this.txbGroupsFilterValue_Enter);
            this.txbGroupsFilterValue.Leave += new System.EventHandler(this.txbGroupsFilterValue_Leave);
            // 
            // pcbGroupsList
            // 
            this.pcbGroupsList.Image = global::Check_Point_Manager.Properties.Resources.article;
            this.pcbGroupsList.Location = new System.Drawing.Point(10, 13);
            this.pcbGroupsList.Name = "pcbGroupsList";
            this.pcbGroupsList.Size = new System.Drawing.Size(29, 21);
            this.pcbGroupsList.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pcbGroupsList.TabIndex = 4;
            this.pcbGroupsList.TabStop = false;
            // 
            // pnlGroupsListSep
            // 
            this.pnlGroupsListSep.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlGroupsListSep.BackColor = System.Drawing.Color.LightGray;
            this.pnlGroupsListSep.Location = new System.Drawing.Point(10, 42);
            this.pnlGroupsListSep.Name = "pnlGroupsListSep";
            this.pnlGroupsListSep.Size = new System.Drawing.Size(644, 2);
            this.pnlGroupsListSep.TabIndex = 0;
            // 
            // lblGroupsListTitle
            // 
            this.lblGroupsListTitle.AutoSize = true;
            this.lblGroupsListTitle.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGroupsListTitle.Location = new System.Drawing.Point(37, 13);
            this.lblGroupsListTitle.Name = "lblGroupsListTitle";
            this.lblGroupsListTitle.Size = new System.Drawing.Size(97, 20);
            this.lblGroupsListTitle.TabIndex = 3;
            this.lblGroupsListTitle.Text = "Group Items";
            // 
            // btnExportFile
            // 
            this.btnExportFile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(115)))), ((int)(((byte)(170)))));
            this.btnExportFile.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnExportFile.FlatAppearance.BorderSize = 0;
            this.btnExportFile.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(61)))), ((int)(((byte)(97)))));
            this.btnExportFile.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(92)))), ((int)(((byte)(141)))));
            this.btnExportFile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportFile.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExportFile.ForeColor = System.Drawing.Color.White;
            this.btnExportFile.Image = global::Check_Point_Manager.Properties.Resources.excelExport_42;
            this.btnExportFile.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnExportFile.Location = new System.Drawing.Point(847, 3);
            this.btnExportFile.Name = "btnExportFile";
            this.btnExportFile.Size = new System.Drawing.Size(93, 66);
            this.btnExportFile.TabIndex = 27;
            this.btnExportFile.Text = "Export Group";
            this.btnExportFile.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnExportFile.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnExportFile.UseVisualStyleBackColor = false;
            this.btnExportFile.Click += new System.EventHandler(this.btnExportFile_Click);
            // 
            // btnManageGroups
            // 
            this.btnManageGroups.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(115)))), ((int)(((byte)(170)))));
            this.btnManageGroups.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnManageGroups.FlatAppearance.BorderSize = 0;
            this.btnManageGroups.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(61)))), ((int)(((byte)(97)))));
            this.btnManageGroups.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(92)))), ((int)(((byte)(141)))));
            this.btnManageGroups.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManageGroups.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnManageGroups.ForeColor = System.Drawing.Color.White;
            this.btnManageGroups.Image = global::Check_Point_Manager.Properties.Resources.Groups_42;
            this.btnManageGroups.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnManageGroups.Location = new System.Drawing.Point(535, 3);
            this.btnManageGroups.Name = "btnManageGroups";
            this.btnManageGroups.Size = new System.Drawing.Size(93, 66);
            this.btnManageGroups.TabIndex = 29;
            this.btnManageGroups.Text = "Groups";
            this.btnManageGroups.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnManageGroups.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnManageGroups.UseVisualStyleBackColor = false;
            this.btnManageGroups.Click += new System.EventHandler(this.btnManageGroups_Click);
            // 
            // pnlAction
            // 
            this.pnlAction.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlAction.AutoSize = true;
            this.pnlAction.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(115)))), ((int)(((byte)(170)))));
            this.pnlAction.Controls.Add(this.panelSep3);
            this.pnlAction.Controls.Add(this.panelSep5);
            this.pnlAction.Controls.Add(this.panelSep4);
            this.pnlAction.Controls.Add(this.panelSep2);
            this.pnlAction.Controls.Add(this.panelSep1);
            this.pnlAction.Controls.Add(this.btnSettings);
            this.pnlAction.Controls.Add(this.btnCheckHistory);
            this.pnlAction.Controls.Add(this.btnTalabatSync);
            this.pnlAction.Controls.Add(this.btnVariationList);
            this.pnlAction.Controls.Add(this.btnExportFile);
            this.pnlAction.Controls.Add(this.btnUpdate);
            this.pnlAction.Controls.Add(this.btnUsers);
            this.pnlAction.Controls.Add(this.btnManageGroups);
            this.pnlAction.Controls.Add(this.btnRequests);
            this.pnlAction.Controls.Add(this.btnCustomers);
            this.pnlAction.Location = new System.Drawing.Point(0, 35);
            this.pnlAction.Name = "pnlAction";
            this.pnlAction.Size = new System.Drawing.Size(1347, 75);
            this.pnlAction.TabIndex = 4;
            // 
            // panelSep3
            // 
            this.panelSep3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(96)))), ((int)(((byte)(145)))));
            this.panelSep3.Location = new System.Drawing.Point(526, 10);
            this.panelSep3.Name = "panelSep3";
            this.panelSep3.Size = new System.Drawing.Size(1, 55);
            this.panelSep3.TabIndex = 44;
            // 
            // panelSep5
            // 
            this.panelSep5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(96)))), ((int)(((byte)(145)))));
            this.panelSep5.Location = new System.Drawing.Point(948, 10);
            this.panelSep5.Name = "panelSep5";
            this.panelSep5.Size = new System.Drawing.Size(1, 55);
            this.panelSep5.TabIndex = 45;
            // 
            // panelSep4
            // 
            this.panelSep4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(96)))), ((int)(((byte)(145)))));
            this.panelSep4.Location = new System.Drawing.Point(838, 10);
            this.panelSep4.Name = "panelSep4";
            this.panelSep4.Size = new System.Drawing.Size(1, 55);
            this.panelSep4.TabIndex = 43;
            // 
            // panelSep2
            // 
            this.panelSep2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(96)))), ((int)(((byte)(145)))));
            this.panelSep2.Location = new System.Drawing.Point(416, 10);
            this.panelSep2.Name = "panelSep2";
            this.panelSep2.Size = new System.Drawing.Size(1, 55);
            this.panelSep2.TabIndex = 39;
            // 
            // panelSep1
            // 
            this.panelSep1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(96)))), ((int)(((byte)(145)))));
            this.panelSep1.Location = new System.Drawing.Point(104, 10);
            this.panelSep1.Name = "panelSep1";
            this.panelSep1.Size = new System.Drawing.Size(1, 55);
            this.panelSep1.TabIndex = 37;
            // 
            // btnSettings
            // 
            this.btnSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(115)))), ((int)(((byte)(170)))));
            this.btnSettings.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnSettings.FlatAppearance.BorderSize = 0;
            this.btnSettings.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(61)))), ((int)(((byte)(97)))));
            this.btnSettings.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(92)))), ((int)(((byte)(141)))));
            this.btnSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSettings.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSettings.ForeColor = System.Drawing.Color.White;
            this.btnSettings.Image = global::Check_Point_Manager.Properties.Resources.settings_42;
            this.btnSettings.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnSettings.Location = new System.Drawing.Point(957, 3);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Size = new System.Drawing.Size(93, 66);
            this.btnSettings.TabIndex = 39;
            this.btnSettings.Text = "Settings";
            this.btnSettings.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnSettings.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnSettings.UseVisualStyleBackColor = false;
            this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);
            // 
            // btnCheckHistory
            // 
            this.btnCheckHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(115)))), ((int)(((byte)(170)))));
            this.btnCheckHistory.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnCheckHistory.FlatAppearance.BorderSize = 0;
            this.btnCheckHistory.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(61)))), ((int)(((byte)(97)))));
            this.btnCheckHistory.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(92)))), ((int)(((byte)(141)))));
            this.btnCheckHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheckHistory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCheckHistory.ForeColor = System.Drawing.Color.White;
            this.btnCheckHistory.Image = global::Check_Point_Manager.Properties.Resources.history_42;
            this.btnCheckHistory.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnCheckHistory.Location = new System.Drawing.Point(737, 3);
            this.btnCheckHistory.Name = "btnCheckHistory";
            this.btnCheckHistory.Size = new System.Drawing.Size(93, 66);
            this.btnCheckHistory.TabIndex = 38;
            this.btnCheckHistory.Text = "Check History";
            this.btnCheckHistory.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnCheckHistory.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnCheckHistory.UseVisualStyleBackColor = false;
            this.btnCheckHistory.Click += new System.EventHandler(this.btnCheckHistory_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(115)))), ((int)(((byte)(170)))));
            this.btnUpdate.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnUpdate.FlatAppearance.BorderSize = 0;
            this.btnUpdate.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(61)))), ((int)(((byte)(97)))));
            this.btnUpdate.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(92)))), ((int)(((byte)(141)))));
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Image = global::Check_Point_Manager.Properties.Resources.Arrow_Update_42;
            this.btnUpdate.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnUpdate.Location = new System.Drawing.Point(3, 3);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(93, 66);
            this.btnUpdate.TabIndex = 28;
            this.btnUpdate.Text = "Update Stock";
            this.btnUpdate.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnUpdate.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(115)))), ((int)(((byte)(170)))));
            this.btnLogout.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(61)))), ((int)(((byte)(97)))));
            this.btnLogout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(92)))), ((int)(((byte)(141)))));
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Image = global::Check_Point_Manager.Properties.Resources.Logout_18dp;
            this.btnLogout.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnLogout.Location = new System.Drawing.Point(1259, 0);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(81, 26);
            this.btnLogout.TabIndex = 46;
            this.btnLogout.Text = "Logout";
            this.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogout.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // lblLastStockUpdateTitle
            // 
            this.lblLastStockUpdateTitle.AutoSize = true;
            this.lblLastStockUpdateTitle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblLastStockUpdateTitle.Font = new System.Drawing.Font("Segoe UI", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLastStockUpdateTitle.ForeColor = System.Drawing.Color.White;
            this.lblLastStockUpdateTitle.Location = new System.Drawing.Point(8, 8);
            this.lblLastStockUpdateTitle.Name = "lblLastStockUpdateTitle";
            this.lblLastStockUpdateTitle.Size = new System.Drawing.Size(114, 15);
            this.lblLastStockUpdateTitle.TabIndex = 33;
            this.lblLastStockUpdateTitle.Text = "Last Stock Update :";
            // 
            // lblLastStockUpdate
            // 
            this.lblLastStockUpdate.AutoSize = true;
            this.lblLastStockUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblLastStockUpdate.Font = new System.Drawing.Font("Segoe UI", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.lblLastStockUpdate.ForeColor = System.Drawing.Color.White;
            this.lblLastStockUpdate.Location = new System.Drawing.Point(131, 8);
            this.lblLastStockUpdate.Name = "lblLastStockUpdate";
            this.lblLastStockUpdate.Size = new System.Drawing.Size(17, 15);
            this.lblLastStockUpdate.TabIndex = 32;
            this.lblLastStockUpdate.Text = "??";
            // 
            // pcbIcon
            // 
            this.pcbIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(76)))), ((int)(((byte)(120)))));
            this.pcbIcon.Image = global::Check_Point_Manager.Properties.Resources.icons8_clipboard_64;
            this.pcbIcon.Location = new System.Drawing.Point(5, 5);
            this.pcbIcon.Name = "pcbIcon";
            this.pcbIcon.Size = new System.Drawing.Size(24, 24);
            this.pcbIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbIcon.TabIndex = 1;
            this.pcbIcon.TabStop = false;
            // 
            // pnlBottomBar
            // 
            this.pnlBottomBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlBottomBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(76)))), ((int)(((byte)(120)))));
            this.pnlBottomBar.Controls.Add(this.lblToday);
            this.pnlBottomBar.Controls.Add(this.lblLastGroupChecked);
            this.pnlBottomBar.Controls.Add(this.lblLastGroupCheckedTitle);
            this.pnlBottomBar.Location = new System.Drawing.Point(6, 720);
            this.pnlBottomBar.Name = "pnlBottomBar";
            this.pnlBottomBar.Size = new System.Drawing.Size(1334, 30);
            this.pnlBottomBar.TabIndex = 5;
            // 
            // lblToday
            // 
            this.lblToday.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblToday.AutoSize = true;
            this.lblToday.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(76)))), ((int)(((byte)(120)))));
            this.lblToday.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblToday.ForeColor = System.Drawing.Color.White;
            this.lblToday.Location = new System.Drawing.Point(1147, 8);
            this.lblToday.Name = "lblToday";
            this.lblToday.Size = new System.Drawing.Size(45, 15);
            this.lblToday.TabIndex = 34;
            this.lblToday.Text = "Today :";
            this.lblToday.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLastGroupChecked
            // 
            this.lblLastGroupChecked.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.lblLastGroupChecked.AutoSize = true;
            this.lblLastGroupChecked.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(76)))), ((int)(((byte)(120)))));
            this.lblLastGroupChecked.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblLastGroupChecked.Font = new System.Drawing.Font("Segoe UI", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLastGroupChecked.ForeColor = System.Drawing.Color.White;
            this.lblLastGroupChecked.Location = new System.Drawing.Point(140, 8);
            this.lblLastGroupChecked.Name = "lblLastGroupChecked";
            this.lblLastGroupChecked.Size = new System.Drawing.Size(17, 15);
            this.lblLastGroupChecked.TabIndex = 33;
            this.lblLastGroupChecked.Text = "??";
            // 
            // lblLastGroupCheckedTitle
            // 
            this.lblLastGroupCheckedTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.lblLastGroupCheckedTitle.AutoSize = true;
            this.lblLastGroupCheckedTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(76)))), ((int)(((byte)(120)))));
            this.lblLastGroupCheckedTitle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblLastGroupCheckedTitle.Font = new System.Drawing.Font("Segoe UI", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLastGroupCheckedTitle.ForeColor = System.Drawing.Color.White;
            this.lblLastGroupCheckedTitle.Location = new System.Drawing.Point(7, 8);
            this.lblLastGroupCheckedTitle.Name = "lblLastGroupCheckedTitle";
            this.lblLastGroupCheckedTitle.Size = new System.Drawing.Size(124, 15);
            this.lblLastGroupCheckedTitle.TabIndex = 32;
            this.lblLastGroupCheckedTitle.Text = "Last Group Checked :";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.AutoSize = true;
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.pnlItemsList, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.pnlGroupsList, 1, 0);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 144);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1340, 572);
            this.tableLayoutPanel1.TabIndex = 32;
            // 
            // pnlStatus
            // 
            this.pnlStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(115)))), ((int)(((byte)(170)))));
            this.pnlStatus.Controls.Add(this.btnLogout);
            this.pnlStatus.Controls.Add(this.lblCurrentUser);
            this.pnlStatus.Controls.Add(this.lblLastStockUpdateTitle);
            this.pnlStatus.Controls.Add(this.lblUserName);
            this.pnlStatus.Controls.Add(this.lblLastStockUpdate);
            this.pnlStatus.Location = new System.Drawing.Point(0, 111);
            this.pnlStatus.Name = "pnlStatus";
            this.pnlStatus.Size = new System.Drawing.Size(1347, 30);
            this.pnlStatus.TabIndex = 35;
            // 
            // frmMainScreen
            // 
            this.AcceptButton = this.btnAddToGroup;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(218)))), ((int)(((byte)(219)))));
            this.ClientSize = new System.Drawing.Size(1347, 759);
            this.Controls.Add(this.pnlStatus);
            this.Controls.Add(this.pnlBottomBar);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.pnlAction);
            this.Controls.Add(this.pcbIcon);
            this.Controls.Add(this.pnlTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "frmMainScreen";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CheckPoint Manager";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmMainScreen_FormClosing);
            this.Load += new System.EventHandler(this.frmMainScreen_Load);
            this.Shown += new System.EventHandler(this.frmMainScreen_Shown);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmMainScreen_KeyDown);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlItemsList.ResumeLayout(false);
            this.pnlItemsList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pcbItemsSearchIcon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllStockList)).EndInit();
            this.cmsItemOptions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pcbItemsList)).EndInit();
            this.pnlGroupsList.ResumeLayout(false);
            this.pnlGroupsList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pcbGroupSearchIcon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbGroupsBackground)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGroupItems)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbGroupsList)).EndInit();
            this.pnlAction.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pcbIcon)).EndInit();
            this.pnlBottomBar.ResumeLayout(false);
            this.pnlBottomBar.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.pnlStatus.ResumeLayout(false);
            this.pnlStatus.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.PictureBox pcbIcon;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Button btnMinimize;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Panel pnlItemsList;
        private System.Windows.Forms.Panel pnlAllItemsSep;
        private System.Windows.Forms.Panel pnlGroupsList;
        private System.Windows.Forms.Panel pnlGroupsListSep;
        private System.Windows.Forms.PictureBox pcbItemsList;
        private System.Windows.Forms.Label lblItemsListTitle;
        private System.Windows.Forms.PictureBox pcbGroupsList;
        private System.Windows.Forms.Label lblGroupsListTitle;
        private System.Windows.Forms.ComboBox cmbItemsFilterBy;
        private System.Windows.Forms.TextBox txbFilterValue;
        private System.Windows.Forms.Button btnSelectAll;
        private System.Windows.Forms.ComboBox cmbGroupsFilterBy;
        private System.Windows.Forms.TextBox txbGroupsFilterValue;
        private System.Windows.Forms.ComboBox cmbGroups;
        private System.Windows.Forms.Button btnGroupsSelectAll;
        private System.Windows.Forms.DataGridView dgvGroupItems;
        private System.Windows.Forms.PictureBox pcbGroupsBackground;
        private System.Windows.Forms.DataGridView dgvAllStockList;
        private System.Windows.Forms.Label lblGroupRecord;
        private System.Windows.Forms.Label lblItemRecords;
        private System.Windows.Forms.CheckBox chbFastMode;
        private System.Windows.Forms.Panel pnlAction;
        private System.Windows.Forms.Button btnAddToGroup;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnExportFile;
        private System.Windows.Forms.Button btnManageGroups;
        private System.Windows.Forms.Button btnRemoveItems;
        private System.Windows.Forms.PictureBox pcbItemsSearchIcon;
        private System.Windows.Forms.PictureBox pcbGroupSearchIcon;
        private System.Windows.Forms.ContextMenuStrip cmsItemOptions;
        private System.Windows.Forms.ToolStripMenuItem recordItemVariationToolStripMenuItem;
        private System.Windows.Forms.Button btnVariationList;
        private System.Windows.Forms.Panel pnlBottomBar;
        private System.Windows.Forms.Label lblLastGroupChecked;
        private System.Windows.Forms.Label lblLastGroupCheckedTitle;
        private System.Windows.Forms.Label lblLastStockUpdate;
        private System.Windows.Forms.Label lblLastStockUpdateTitle;
        private System.Windows.Forms.Label lblAppVersion;
        private System.Windows.Forms.Button btnClearNewItems;
        private System.Windows.Forms.Label lblCurrentUser;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Button btnUsers;
        private System.Windows.Forms.Button btnRequests;
        private System.Windows.Forms.Button btnCustomers;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Button btnTalabatSync;
        private System.Windows.Forms.Button btnCheckHistory;
        private System.Windows.Forms.Label lblToday;
        private System.Windows.Forms.Button btnSettings;
        private System.Windows.Forms.Panel pnlStatus;
        private System.Windows.Forms.Panel panelSep1;
        private System.Windows.Forms.Panel panelSep2;
        private System.Windows.Forms.Panel panelSep3;
        private System.Windows.Forms.Panel panelSep5;
        private System.Windows.Forms.Panel panelSep4;
        private System.Windows.Forms.Button btnLogout;
    }
}