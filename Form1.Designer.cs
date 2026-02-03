namespace PhoneDirectoryAssignment4._1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            ContactsGrid = new DataGridView();
            toolStripContainer1 = new ToolStripContainer();
            SearchPanel = new Panel();
            txtSearchFirst = new TextBox();
            lblSearch = new Label();
            panelAddContact = new Panel();
            panel1 = new Panel();
            btnDisregardAdd = new Button();
            btnSubmitAdd = new Button();
            txtEmailAdd = new TextBox();
            txtHomeAdd = new TextBox();
            txtMobileAdd = new TextBox();
            txtLastAdd = new TextBox();
            txtFirstAdd = new TextBox();
            lblEmail = new Label();
            lblHome = new Label();
            lblMobile = new Label();
            lblLastName = new Label();
            lblFirstName = new Label();
            lblAddHeader = new Label();
            toolStrip1 = new ToolStrip();
            toolStripAdd = new ToolStripButton();
            toolStripSeparator = new ToolStripSeparator();
            toolRemove = new ToolStripButton();
            toolStripSeparator1 = new ToolStripSeparator();
            toolUpdate = new ToolStripSplitButton();
            updateNameToolStripMenuItem = new ToolStripMenuItem();
            updateToolStripMenuItem = new ToolStripMenuItem();
            mobilePhoneNumberToolStripMenuItem = new ToolStripMenuItem();
            homePhoneToolStripMenuItem = new ToolStripMenuItem();
            emailAddressToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            toolSearch = new ToolStripButton();
            bindingSource1 = new BindingSource(components);
            ((System.ComponentModel.ISupportInitialize)ContactsGrid).BeginInit();
            toolStripContainer1.ContentPanel.SuspendLayout();
            toolStripContainer1.TopToolStripPanel.SuspendLayout();
            toolStripContainer1.SuspendLayout();
            SearchPanel.SuspendLayout();
            panelAddContact.SuspendLayout();
            toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).BeginInit();
            SuspendLayout();
            // 
            // ContactsGrid
            // 
            ContactsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            ContactsGrid.Location = new Point(379, 3);
            ContactsGrid.Name = "ContactsGrid";
            ContactsGrid.Size = new Size(531, 443);
            ContactsGrid.TabIndex = 0;
            // 
            // toolStripContainer1
            // 
            toolStripContainer1.BottomToolStripPanelVisible = false;
            // 
            // toolStripContainer1.ContentPanel
            // 
            toolStripContainer1.ContentPanel.Controls.Add(SearchPanel);
            toolStripContainer1.ContentPanel.Controls.Add(panelAddContact);
            toolStripContainer1.ContentPanel.Controls.Add(ContactsGrid);
            toolStripContainer1.ContentPanel.Size = new Size(1187, 518);
            toolStripContainer1.Dock = DockStyle.Fill;
            toolStripContainer1.LeftToolStripPanelVisible = false;
            toolStripContainer1.Location = new Point(0, 0);
            toolStripContainer1.Name = "toolStripContainer1";
            toolStripContainer1.RightToolStripPanelVisible = false;
            toolStripContainer1.Size = new Size(1187, 546);
            toolStripContainer1.TabIndex = 1;
            toolStripContainer1.Text = "toolStripContainer1";
            // 
            // toolStripContainer1.TopToolStripPanel
            // 
            toolStripContainer1.TopToolStripPanel.Controls.Add(toolStrip1);
            // 
            // SearchPanel
            // 
            SearchPanel.BorderStyle = BorderStyle.Fixed3D;
            SearchPanel.Controls.Add(txtSearchFirst);
            SearchPanel.Controls.Add(lblSearch);
            SearchPanel.Location = new Point(228, 3);
            SearchPanel.Name = "SearchPanel";
            SearchPanel.Size = new Size(145, 196);
            SearchPanel.TabIndex = 2;
            // 
            // txtSearchFirst
            // 
            txtSearchFirst.Location = new Point(21, 57);
            txtSearchFirst.Name = "txtSearchFirst";
            txtSearchFirst.Size = new Size(100, 23);
            txtSearchFirst.TabIndex = 1;
            txtSearchFirst.Visible = false;
            txtSearchFirst.TextChanged += txtSearchFirst_TextChanged_1;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSearch.Location = new Point(39, 17);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(61, 21);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Search";
            // 
            // panelAddContact
            // 
            panelAddContact.BorderStyle = BorderStyle.Fixed3D;
            panelAddContact.Controls.Add(panel1);
            panelAddContact.Controls.Add(btnDisregardAdd);
            panelAddContact.Controls.Add(btnSubmitAdd);
            panelAddContact.Controls.Add(txtEmailAdd);
            panelAddContact.Controls.Add(txtHomeAdd);
            panelAddContact.Controls.Add(txtMobileAdd);
            panelAddContact.Controls.Add(txtLastAdd);
            panelAddContact.Controls.Add(txtFirstAdd);
            panelAddContact.Controls.Add(lblEmail);
            panelAddContact.Controls.Add(lblHome);
            panelAddContact.Controls.Add(lblMobile);
            panelAddContact.Controls.Add(lblLastName);
            panelAddContact.Controls.Add(lblFirstName);
            panelAddContact.Controls.Add(lblAddHeader);
            panelAddContact.Location = new Point(3, 3);
            panelAddContact.Name = "panelAddContact";
            panelAddContact.Size = new Size(224, 443);
            panelAddContact.TabIndex = 1;
            // 
            // panel1
            // 
            panel1.Location = new Point(223, -2);
            panel1.Name = "panel1";
            panel1.Size = new Size(148, 443);
            panel1.TabIndex = 2;
            // 
            // btnDisregardAdd
            // 
            btnDisregardAdd.Location = new Point(131, 342);
            btnDisregardAdd.Name = "btnDisregardAdd";
            btnDisregardAdd.Size = new Size(75, 23);
            btnDisregardAdd.TabIndex = 12;
            btnDisregardAdd.Text = "Disregard";
            btnDisregardAdd.UseVisualStyleBackColor = true;
            btnDisregardAdd.Click += btnDisregardAdd_Click;
            // 
            // btnSubmitAdd
            // 
            btnSubmitAdd.Location = new Point(12, 342);
            btnSubmitAdd.Name = "btnSubmitAdd";
            btnSubmitAdd.Size = new Size(75, 23);
            btnSubmitAdd.TabIndex = 11;
            btnSubmitAdd.Text = "Submit";
            btnSubmitAdd.UseVisualStyleBackColor = true;
            btnSubmitAdd.Click += btnSubmitAdd_Click;
            // 
            // txtEmailAdd
            // 
            txtEmailAdd.Location = new Point(12, 233);
            txtEmailAdd.Name = "txtEmailAdd";
            txtEmailAdd.Size = new Size(205, 23);
            txtEmailAdd.TabIndex = 10;
            txtEmailAdd.Validating += txtEmailAdd_Validating;
            // 
            // txtHomeAdd
            // 
            txtHomeAdd.Location = new Point(87, 171);
            txtHomeAdd.Name = "txtHomeAdd";
            txtHomeAdd.Size = new Size(130, 23);
            txtHomeAdd.TabIndex = 9;
            txtHomeAdd.Validating += txtHomeAdd_Validating;
            // 
            // txtMobileAdd
            // 
            txtMobileAdd.Location = new Point(88, 136);
            txtMobileAdd.Name = "txtMobileAdd";
            txtMobileAdd.Size = new Size(129, 23);
            txtMobileAdd.TabIndex = 8;
            txtMobileAdd.Validating += txtMobileAdd_Validating;
            // 
            // txtLastAdd
            // 
            txtLastAdd.Location = new Point(87, 101);
            txtLastAdd.Name = "txtLastAdd";
            txtLastAdd.Size = new Size(130, 23);
            txtLastAdd.TabIndex = 7;
            // 
            // txtFirstAdd
            // 
            txtFirstAdd.Location = new Point(88, 57);
            txtFirstAdd.Name = "txtFirstAdd";
            txtFirstAdd.Size = new Size(129, 23);
            txtFirstAdd.TabIndex = 6;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(12, 215);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(84, 15);
            lblEmail.TabIndex = 5;
            lblEmail.Text = "Email Address:";
            // 
            // lblHome
            // 
            lblHome.AutoSize = true;
            lblHome.Location = new Point(12, 179);
            lblHome.Name = "lblHome";
            lblHome.Size = new Size(43, 15);
            lblHome.TabIndex = 4;
            lblHome.Text = "Home:";
            // 
            // lblMobile
            // 
            lblMobile.AutoSize = true;
            lblMobile.Location = new Point(12, 144);
            lblMobile.Name = "lblMobile";
            lblMobile.Size = new Size(50, 15);
            lblMobile.TabIndex = 3;
            lblMobile.Text = "Mobile :";
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Location = new Point(12, 109);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(69, 15);
            lblLastName.TabIndex = 2;
            lblLastName.Text = "Last Name: ";
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Location = new Point(12, 65);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(70, 15);
            lblFirstName.TabIndex = 1;
            lblFirstName.Text = "First Name: ";
            // 
            // lblAddHeader
            // 
            lblAddHeader.AutoSize = true;
            lblAddHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAddHeader.Location = new Point(42, 17);
            lblAddHeader.Name = "lblAddHeader";
            lblAddHeader.Size = new Size(113, 21);
            lblAddHeader.TabIndex = 0;
            lblAddHeader.Text = "New Contact!";
            // 
            // toolStrip1
            // 
            toolStrip1.Dock = DockStyle.None;
            toolStrip1.Items.AddRange(new ToolStripItem[] { toolStripAdd, toolStripSeparator, toolRemove, toolStripSeparator1, toolUpdate, toolStripSeparator2, toolSearch });
            toolStrip1.Location = new Point(3, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(489, 28);
            toolStrip1.TabIndex = 0;
            // 
            // toolStripAdd
            // 
            toolStripAdd.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            toolStripAdd.Image = (Image)resources.GetObject("toolStripAdd.Image");
            toolStripAdd.ImageTransparentColor = Color.Magenta;
            toolStripAdd.Name = "toolStripAdd";
            toolStripAdd.Size = new Size(115, 25);
            toolStripAdd.Text = "Add Contact";
            toolStripAdd.Click += toolStripAdd_Click;
            // 
            // toolStripSeparator
            // 
            toolStripSeparator.Name = "toolStripSeparator";
            toolStripSeparator.Size = new Size(6, 28);
            // 
            // toolRemove
            // 
            toolRemove.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            toolRemove.Image = (Image)resources.GetObject("toolRemove.Image");
            toolRemove.ImageTransparentColor = Color.Magenta;
            toolRemove.Name = "toolRemove";
            toolRemove.Size = new Size(144, 25);
            toolRemove.Text = "Remove Contact";
            toolRemove.Click += toolRemove_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 28);
            // 
            // toolUpdate
            // 
            toolUpdate.DropDownItems.AddRange(new ToolStripItem[] { updateNameToolStripMenuItem, updateToolStripMenuItem, mobilePhoneNumberToolStripMenuItem, homePhoneToolStripMenuItem, emailAddressToolStripMenuItem });
            toolUpdate.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            toolUpdate.Image = (Image)resources.GetObject("toolUpdate.Image");
            toolUpdate.ImageTransparentColor = Color.Magenta;
            toolUpdate.Name = "toolUpdate";
            toolUpdate.Size = new Size(92, 25);
            toolUpdate.Text = "Update";
            // 
            // updateNameToolStripMenuItem
            // 
            updateNameToolStripMenuItem.Name = "updateNameToolStripMenuItem";
            updateNameToolStripMenuItem.Size = new Size(235, 26);
            updateNameToolStripMenuItem.Text = "First Name";
            // 
            // updateToolStripMenuItem
            // 
            updateToolStripMenuItem.Name = "updateToolStripMenuItem";
            updateToolStripMenuItem.Size = new Size(235, 26);
            updateToolStripMenuItem.Text = "Last Name";
            // 
            // mobilePhoneNumberToolStripMenuItem
            // 
            mobilePhoneNumberToolStripMenuItem.Name = "mobilePhoneNumberToolStripMenuItem";
            mobilePhoneNumberToolStripMenuItem.Size = new Size(235, 26);
            mobilePhoneNumberToolStripMenuItem.Text = "Mobile phone number";
            // 
            // homePhoneToolStripMenuItem
            // 
            homePhoneToolStripMenuItem.Name = "homePhoneToolStripMenuItem";
            homePhoneToolStripMenuItem.Size = new Size(235, 26);
            homePhoneToolStripMenuItem.Text = "Home Phone ";
            // 
            // emailAddressToolStripMenuItem
            // 
            emailAddressToolStripMenuItem.Name = "emailAddressToolStripMenuItem";
            emailAddressToolStripMenuItem.Size = new Size(235, 26);
            emailAddressToolStripMenuItem.Text = "Email Address";
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(6, 28);
            // 
            // toolSearch
            // 
            toolSearch.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            toolSearch.Image = (Image)resources.GetObject("toolSearch.Image");
            toolSearch.ImageTransparentColor = Color.Magenta;
            toolSearch.Name = "toolSearch";
            toolSearch.Size = new Size(77, 25);
            toolSearch.Text = "Search";
            toolSearch.Click += toolSearch_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1187, 546);
            Controls.Add(toolStripContainer1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)ContactsGrid).EndInit();
            toolStripContainer1.ContentPanel.ResumeLayout(false);
            toolStripContainer1.TopToolStripPanel.ResumeLayout(false);
            toolStripContainer1.TopToolStripPanel.PerformLayout();
            toolStripContainer1.ResumeLayout(false);
            toolStripContainer1.PerformLayout();
            SearchPanel.ResumeLayout(false);
            SearchPanel.PerformLayout();
            panelAddContact.ResumeLayout(false);
            panelAddContact.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView ContactsGrid;
        private ToolStripContainer toolStripContainer1;
        private ToolStrip toolStrip1;
        private ToolStripButton toolStripAdd;
        private ToolStripSeparator toolStripSeparator;
        private ToolStripButton toolRemove;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripSplitButton toolUpdate;
        private ToolStripMenuItem updateNameToolStripMenuItem;
        private ToolStripMenuItem updateToolStripMenuItem;
        private ToolStripMenuItem mobilePhoneNumberToolStripMenuItem;
        private ToolStripMenuItem homePhoneToolStripMenuItem;
        private ToolStripMenuItem emailAddressToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator2;
        private Panel panelAddContact;
        private Label lblFirstName;
        private Label lblAddHeader;
        private Label lblMobile;
        private Label lblLastName;
        private Label lblEmail;
        private Label lblHome;
        private TextBox txtEmailAdd;
        private TextBox txtHomeAdd;
        private TextBox txtMobileAdd;
        private TextBox txtLastAdd;
        private TextBox txtFirstAdd;
        private Button btnDisregardAdd;
        private Button btnSubmitAdd;
        private Panel panel1;
        private Panel SearchPanel;
        private Label lblSearch;
        private TextBox txtSearchFirst;
        private BindingSource bindingSource1;
        private ToolStripButton toolSearch;
    }
}
