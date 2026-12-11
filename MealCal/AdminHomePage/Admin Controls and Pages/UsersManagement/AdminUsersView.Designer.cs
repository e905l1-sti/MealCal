using System.Drawing;
using System.Windows.Forms;

namespace MealCal;

public sealed partial class AdminUsersView
{
    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
        designUserFilters = new Panel();
        designFilterTitle = new Label();
        search = new TextBox();
        roleFilter = new ComboBox();
        count = new Label();
        addButton = new Button();
        designUserAccountsPanel = new Panel();
        designUsersTitle = new Label();
        grid = new DataGridView();
        colUserID = new DataGridViewTextBoxColumn();
        colFullName = new DataGridViewTextBoxColumn();
        colUsernameEmail = new DataGridViewTextBoxColumn();
        colRoleID = new DataGridViewTextBoxColumn();
        colRole = new DataGridViewTextBoxColumn();
        designUserEditor = new Panel();
        designEditUserTitle = new Label();
        designUserFieldLabel0 = new Label();
        name = new TextBox();
        designUserFieldLabel1 = new Label();
        email = new TextBox();
        designUserFieldLabel2 = new Label();
        password = new TextBox();
        designUserFieldLabel3 = new Label();
        role = new ComboBox();
        saveButton = new Button();
        deleteButton = new Button();
        designPageTitle = new Label();
        designUserFilters.SuspendLayout();
        designUserAccountsPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        designUserEditor.SuspendLayout();
        SuspendLayout();
        // 
        // designUserFilters
        // 
        designUserFilters.BackColor = Color.White;
        designUserFilters.BorderStyle = BorderStyle.FixedSingle;
        designUserFilters.Controls.Add(designFilterTitle);
        designUserFilters.Controls.Add(search);
        designUserFilters.Controls.Add(roleFilter);
        designUserFilters.Controls.Add(count);
        designUserFilters.Controls.Add(addButton);
        designUserFilters.Location = new Point(22, 62);
        designUserFilters.Name = "designUserFilters";
        designUserFilters.Size = new Size(1130, 64);
        designUserFilters.TabIndex = 0;
        // 
        // designFilterTitle
        // 
        designFilterTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        designFilterTitle.ForeColor = Color.FromArgb(48, 53, 60);
        designFilterTitle.Location = new Point(14, 5);
        designFilterTitle.Name = "designFilterTitle";
        designFilterTitle.Size = new Size(350, 20);
        designFilterTitle.TabIndex = 0;
        designFilterTitle.Text = "Search & Filter Accounts";
        designFilterTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // search
        // 
        search.BackColor = Color.White;
        search.BorderStyle = BorderStyle.FixedSingle;
        search.Font = new Font("Segoe UI", 9F);
        search.ForeColor = Color.FromArgb(48, 53, 60);
        search.Location = new Point(14, 28);
        search.Name = "search";
        search.PlaceholderText = "Search name, user ID, or email";
        search.Size = new Size(300, 23);
        search.TabIndex = 1;
        // 
        // roleFilter
        // 
        roleFilter.BackColor = Color.White;
        roleFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        roleFilter.Font = new Font("Segoe UI", 9F);
        roleFilter.ForeColor = Color.FromArgb(48, 53, 60);
        roleFilter.Location = new Point(510, 28);
        roleFilter.Name = "roleFilter";
        roleFilter.Size = new Size(170, 23);
        roleFilter.TabIndex = 2;
        // 
        // count
        // 
        count.Font = new Font("Segoe UI", 9F);
        count.ForeColor = Color.FromArgb(110, 115, 122);
        count.Location = new Point(710, 28);
        count.Name = "count";
        count.Size = new Size(150, 26);
        count.TabIndex = 3;
        count.Text = "4 accounts shown";
        count.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // addButton
        // 
        addButton.BackColor = Color.FromArgb(239, 124, 39);
        addButton.Cursor = Cursors.Hand;
        addButton.FlatStyle = FlatStyle.Flat;
        addButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        addButton.ForeColor = Color.White;
        addButton.Location = new Point(900, 22);
        addButton.Name = "addButton";
        addButton.Size = new Size(190, 32);
        addButton.TabIndex = 4;
        addButton.Text = "+ Add New Account";
        addButton.UseVisualStyleBackColor = false;
        // 
        // designUserAccountsPanel
        // 
        designUserAccountsPanel.BackColor = Color.White;
        designUserAccountsPanel.BorderStyle = BorderStyle.FixedSingle;
        designUserAccountsPanel.Controls.Add(designUsersTitle);
        designUserAccountsPanel.Controls.Add(grid);
        designUserAccountsPanel.Location = new Point(22, 140);
        designUserAccountsPanel.Name = "designUserAccountsPanel";
        designUserAccountsPanel.Size = new Size(1130, 400);
        designUserAccountsPanel.TabIndex = 1;
        // 
        // designUsersTitle
        // 
        designUsersTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        designUsersTitle.ForeColor = Color.FromArgb(48, 53, 60);
        designUsersTitle.Location = new Point(14, 6);
        designUsersTitle.Name = "designUsersTitle";
        designUsersTitle.Size = new Size(400, 30);
        designUsersTitle.TabIndex = 0;
        designUsersTitle.Text = "User Accounts";
        designUsersTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // grid
        // 
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(247, 248, 249);
        grid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(18, 63, 38);
        dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        dataGridViewCellStyle2.ForeColor = Color.White;
        dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
        grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        grid.ColumnHeadersHeight = 38;
        grid.Columns.AddRange(new DataGridViewColumn[] { colUserID, colFullName, colUsernameEmail, colRoleID, colRole });
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = Color.White;
        dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
        dataGridViewCellStyle3.ForeColor = Color.FromArgb(48, 53, 60);
        dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(0, 120, 215);
        dataGridViewCellStyle3.SelectionForeColor = Color.White;
        dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
        grid.DefaultCellStyle = dataGridViewCellStyle3;
        grid.EnableHeadersVisualStyles = false;
        grid.Font = new Font("Segoe UI", 9F);
        grid.Location = new Point(12, 40);
        grid.MultiSelect = false;
        grid.Name = "grid";
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        dataGridViewCellStyle4.BackColor = Color.White;
        dataGridViewCellStyle4.ForeColor = Color.FromArgb(48, 53, 60);
        grid.RowsDefaultCellStyle = dataGridViewCellStyle4;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.Size = new Size(1099, 345);
        grid.TabIndex = 1;
        // 
        // colUserID
        // 
        colUserID.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        colUserID.HeaderText = "User ID";
        colUserID.Name = "colUserID";
        colUserID.ReadOnly = true;
        colUserID.Resizable = DataGridViewTriState.True;
        colUserID.Width = 80;
        // 
        // colFullName
        // 
        colFullName.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        colFullName.HeaderText = "Full Name";
        colFullName.Name = "colFullName";
        colFullName.ReadOnly = true;
        colFullName.Resizable = DataGridViewTriState.True;
        colFullName.Width = 140;
        // 
        // colUsernameEmail
        // 
        colUsernameEmail.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        colUsernameEmail.HeaderText = "Username / Email";
        colUsernameEmail.Name = "colUsernameEmail";
        colUsernameEmail.ReadOnly = true;
        colUsernameEmail.Resizable = DataGridViewTriState.True;
        colUsernameEmail.Width = 180;
        // 
        // colRoleID
        // 
        colRoleID.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        colRoleID.HeaderText = "Role ID";
        colRoleID.Name = "colRoleID";
        colRoleID.ReadOnly = true;
        colRoleID.Resizable = DataGridViewTriState.True;
        colRoleID.Width = 80;
        // 
        // colRole
        // 
        colRole.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        colRole.HeaderText = "Role";
        colRole.Name = "colRole";
        colRole.ReadOnly = true;
        colRole.Resizable = DataGridViewTriState.True;
        // 
        // designUserEditor
        // 
        designUserEditor.BackColor = Color.White;
        designUserEditor.BorderStyle = BorderStyle.FixedSingle;
        designUserEditor.Controls.Add(designEditUserTitle);
        designUserEditor.Controls.Add(designUserFieldLabel0);
        designUserEditor.Controls.Add(name);
        designUserEditor.Controls.Add(designUserFieldLabel1);
        designUserEditor.Controls.Add(email);
        designUserEditor.Controls.Add(designUserFieldLabel2);
        designUserEditor.Controls.Add(password);
        designUserEditor.Controls.Add(designUserFieldLabel3);
        designUserEditor.Controls.Add(role);
        designUserEditor.Controls.Add(saveButton);
        designUserEditor.Controls.Add(deleteButton);
        designUserEditor.Location = new Point(22, 552);
        designUserEditor.Name = "designUserEditor";
        designUserEditor.Size = new Size(1130, 118);
        designUserEditor.TabIndex = 2;
        // 
        // designEditUserTitle
        // 
        designEditUserTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        designEditUserTitle.ForeColor = Color.FromArgb(48, 53, 60);
        designEditUserTitle.Location = new Point(12, 5);
        designEditUserTitle.Name = "designEditUserTitle";
        designEditUserTitle.Size = new Size(300, 25);
        designEditUserTitle.TabIndex = 0;
        designEditUserTitle.Text = "Selected Account";
        designEditUserTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // designUserFieldLabel0
        // 
        designUserFieldLabel0.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        designUserFieldLabel0.ForeColor = Color.FromArgb(110, 115, 122);
        designUserFieldLabel0.Location = new Point(12, 31);
        designUserFieldLabel0.Name = "designUserFieldLabel0";
        designUserFieldLabel0.Size = new Size(190, 18);
        designUserFieldLabel0.TabIndex = 1;
        designUserFieldLabel0.Text = "Full name";
        designUserFieldLabel0.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // name
        // 
        name.BackColor = Color.White;
        name.BorderStyle = BorderStyle.FixedSingle;
        name.Font = new Font("Segoe UI", 9F);
        name.ForeColor = Color.FromArgb(48, 53, 60);
        name.Location = new Point(12, 51);
        name.Name = "name";
        name.PlaceholderText = "Canteen Staff";
        name.Size = new Size(190, 23);
        name.TabIndex = 2;
        name.Text = "Canteen Staff";
        // 
        // designUserFieldLabel1
        // 
        designUserFieldLabel1.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        designUserFieldLabel1.ForeColor = Color.FromArgb(110, 115, 122);
        designUserFieldLabel1.Location = new Point(242, 31);
        designUserFieldLabel1.Name = "designUserFieldLabel1";
        designUserFieldLabel1.Size = new Size(220, 18);
        designUserFieldLabel1.TabIndex = 3;
        designUserFieldLabel1.Text = "Username / Email";
        designUserFieldLabel1.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // email
        // 
        email.BackColor = Color.White;
        email.BorderStyle = BorderStyle.FixedSingle;
        email.Font = new Font("Segoe UI", 9F);
        email.ForeColor = Color.FromArgb(48, 53, 60);
        email.Location = new Point(242, 51);
        email.Name = "email";
        email.PlaceholderText = "staff@gmail.com";
        email.Size = new Size(220, 23);
        email.TabIndex = 4;
        email.Text = "staff@gmail.com";
        // 
        // designUserFieldLabel2
        // 
        designUserFieldLabel2.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        designUserFieldLabel2.ForeColor = Color.FromArgb(110, 115, 122);
        designUserFieldLabel2.Location = new Point(472, 31);
        designUserFieldLabel2.Name = "designUserFieldLabel2";
        designUserFieldLabel2.Size = new Size(205, 18);
        designUserFieldLabel2.TabIndex = 5;
        designUserFieldLabel2.Text = "Password (new/reset)";
        designUserFieldLabel2.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // password
        // 
        password.BackColor = Color.White;
        password.BorderStyle = BorderStyle.FixedSingle;
        password.Font = new Font("Segoe UI", 9F);
        password.ForeColor = Color.FromArgb(48, 53, 60);
        password.Location = new Point(472, 51);
        password.Name = "password";
        password.PlaceholderText = "Initial / reset password";
        password.Size = new Size(205, 23);
        password.TabIndex = 6;
        password.Text = "Initial / reset password";
        // 
        // designUserFieldLabel3
        // 
        designUserFieldLabel3.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        designUserFieldLabel3.ForeColor = Color.FromArgb(110, 115, 122);
        designUserFieldLabel3.Location = new Point(702, 31);
        designUserFieldLabel3.Name = "designUserFieldLabel3";
        designUserFieldLabel3.Size = new Size(130, 18);
        designUserFieldLabel3.TabIndex = 7;
        designUserFieldLabel3.Text = "Role";
        designUserFieldLabel3.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // role
        // 
        role.BackColor = Color.White;
        role.DropDownStyle = ComboBoxStyle.DropDownList;
        role.Font = new Font("Segoe UI", 9F);
        role.ForeColor = Color.FromArgb(48, 53, 60);
        role.Location = new Point(702, 51);
        role.Name = "role";
        role.Size = new Size(130, 23);
        role.TabIndex = 8;
        // 
        // saveButton
        // 
        saveButton.BackColor = Color.FromArgb(239, 124, 39);
        saveButton.Cursor = Cursors.Hand;
        saveButton.FlatStyle = FlatStyle.Flat;
        saveButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        saveButton.ForeColor = Color.White;
        saveButton.Location = new Point(940, 33);
        saveButton.Name = "saveButton";
        saveButton.Size = new Size(135, 34);
        saveButton.TabIndex = 9;
        saveButton.Text = "Save / Update";
        saveButton.UseVisualStyleBackColor = false;
        // 
        // deleteButton
        // 
        deleteButton.BackColor = Color.White;
        deleteButton.Cursor = Cursors.Hand;
        deleteButton.FlatAppearance.BorderColor = Color.Red;
        deleteButton.FlatStyle = FlatStyle.Flat;
        deleteButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        deleteButton.ForeColor = Color.FromArgb(192, 0, 0);
        deleteButton.Location = new Point(940, 72);
        deleteButton.Name = "deleteButton";
        deleteButton.Size = new Size(135, 30);
        deleteButton.TabIndex = 10;
        deleteButton.Text = "Delete Account";
        deleteButton.UseVisualStyleBackColor = false;
        // 
        // designPageTitle
        // 
        designPageTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        designPageTitle.ForeColor = Color.FromArgb(48, 53, 60);
        designPageTitle.Location = new Point(22, 12);
        designPageTitle.Name = "designPageTitle";
        designPageTitle.Size = new Size(402, 40);
        designPageTitle.TabIndex = 3;
        designPageTitle.Text = "User & Account Management";
        designPageTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // AdminUsersView
        // 
        BackColor = Color.FromArgb(245, 246, 248);
        Controls.Add(designUserFilters);
        Controls.Add(designUserAccountsPanel);
        Controls.Add(designUserEditor);
        Controls.Add(designPageTitle);
        Name = "AdminUsersView";
        Size = new Size(1170, 690);
        designUserFilters.ResumeLayout(false);
        designUserFilters.PerformLayout();
        designUserAccountsPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        designUserEditor.ResumeLayout(false);
        designUserEditor.PerformLayout();
        ResumeLayout(false);
    }

    private System.Windows.Forms.Panel designUserFilters;
    private System.Windows.Forms.Label designFilterTitle;
    private System.Windows.Forms.TextBox search;
    private System.Windows.Forms.ComboBox roleFilter;
    private System.Windows.Forms.Label count;
    private System.Windows.Forms.Button addButton;
    private System.Windows.Forms.Panel designUserAccountsPanel;
    private System.Windows.Forms.Label designUsersTitle;
    private DataGridViewTextBoxColumn colUserID;
    private DataGridViewTextBoxColumn colFullName;
    private DataGridViewTextBoxColumn colUsernameEmail;
    private DataGridViewTextBoxColumn colRoleID;
    private DataGridViewTextBoxColumn colRole;
    private System.Windows.Forms.DataGridView grid;
    private System.Windows.Forms.Panel designUserEditor;
    private System.Windows.Forms.Label designEditUserTitle;
    private System.Windows.Forms.Label designUserFieldLabel0;
    private System.Windows.Forms.TextBox name;
    private System.Windows.Forms.Label designUserFieldLabel1;
    private System.Windows.Forms.TextBox email;
    private System.Windows.Forms.Label designUserFieldLabel2;
    private System.Windows.Forms.TextBox password;
    private System.Windows.Forms.Label designUserFieldLabel3;
    private System.Windows.Forms.ComboBox role;
    private System.Windows.Forms.Button saveButton;
    private System.Windows.Forms.Button deleteButton;
    private System.Windows.Forms.Label designPageTitle;
}
