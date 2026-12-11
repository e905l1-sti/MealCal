using System.Drawing;
using System.Windows.Forms;

namespace MealCal;

public sealed partial class AdminFeedbackManagement
{
    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
        designFeedbackMetric0Card = new Panel();
        designFeedbackMetric0Caption = new Label();
        averageValue = new Label();
        designFeedbackMetric1Card = new Panel();
        designFeedbackMetric1Caption = new Label();
        totalValue = new Label();
        designFeedbackMetric2Card = new Panel();
        designFeedbackMetric2Caption = new Label();
        pendingValue = new Label();
        designFeedbackFilters = new Panel();
        designFeedbackFilterLabel = new Label();
        statusFilter = new ComboBox();
        search = new TextBox();
        refreshButton = new Button();
        designFeedbackRecords = new Panel();
        designFeedbackListTitle = new Label();
        grid = new DataGridView();
        colFeedbackID = new DataGridViewTextBoxColumn();
        colOrderID = new DataGridViewTextBoxColumn();
        colUserID = new DataGridViewTextBoxColumn();
        colStudent = new DataGridViewTextBoxColumn();
        colEmail = new DataGridViewTextBoxColumn();
        colMeal = new DataGridViewTextBoxColumn();
        colRating = new DataGridViewTextBoxColumn();
        colFood = new DataGridViewTextBoxColumn();
        colPortion = new DataGridViewTextBoxColumn();
        colPickUp = new DataGridViewTextBoxColumn();
        colComment = new DataGridViewTextBoxColumn();
        colSubmitted = new DataGridViewTextBoxColumn();
        colStatus = new DataGridViewTextBoxColumn();
        colResponse = new DataGridViewTextBoxColumn();
        designFeedbackDetail = new Panel();
        designFeedbackDetailTitle = new Label();
        student = new Label();
        designCommentCaption = new Label();
        comment = new TextBox();
        designResponseCaption = new Label();
        response = new TextBox();
        acknowledgeButton = new Button();
        replyButton = new Button();
        flagButton = new Button();
        designPageTitle = new Label();
        designFeedbackMetric0Card.SuspendLayout();
        designFeedbackMetric1Card.SuspendLayout();
        designFeedbackMetric2Card.SuspendLayout();
        designFeedbackFilters.SuspendLayout();
        designFeedbackRecords.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        designFeedbackDetail.SuspendLayout();
        SuspendLayout();
        // 
        // designFeedbackMetric0Card
        // 
        designFeedbackMetric0Card.BackColor = Color.White;
        designFeedbackMetric0Card.BorderStyle = BorderStyle.FixedSingle;
        designFeedbackMetric0Card.Controls.Add(designFeedbackMetric0Caption);
        designFeedbackMetric0Card.Controls.Add(averageValue);
        designFeedbackMetric0Card.Location = new Point(22, 62);
        designFeedbackMetric0Card.Name = "designFeedbackMetric0Card";
        designFeedbackMetric0Card.Size = new Size(370, 82);
        designFeedbackMetric0Card.TabIndex = 0;
        // 
        // designFeedbackMetric0Caption
        // 
        designFeedbackMetric0Caption.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        designFeedbackMetric0Caption.ForeColor = Color.FromArgb(110, 115, 122);
        designFeedbackMetric0Caption.Location = new Point(14, 10);
        designFeedbackMetric0Caption.Name = "designFeedbackMetric0Caption";
        designFeedbackMetric0Caption.Size = new Size(342, 22);
        designFeedbackMetric0Caption.TabIndex = 0;
        designFeedbackMetric0Caption.Text = "AVERAGE RATING";
        designFeedbackMetric0Caption.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // averageValue
        // 
        averageValue.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        averageValue.ForeColor = Color.FromArgb(239, 124, 39);
        averageValue.Location = new Point(14, 34);
        averageValue.Name = "averageValue";
        averageValue.Size = new Size(342, 38);
        averageValue.TabIndex = 1;
        averageValue.Text = "4.6 / 5";
        averageValue.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // designFeedbackMetric1Card
        // 
        designFeedbackMetric1Card.BackColor = Color.White;
        designFeedbackMetric1Card.BorderStyle = BorderStyle.FixedSingle;
        designFeedbackMetric1Card.Controls.Add(designFeedbackMetric1Caption);
        designFeedbackMetric1Card.Controls.Add(totalValue);
        designFeedbackMetric1Card.Location = new Point(404, 62);
        designFeedbackMetric1Card.Name = "designFeedbackMetric1Card";
        designFeedbackMetric1Card.Size = new Size(370, 82);
        designFeedbackMetric1Card.TabIndex = 1;
        // 
        // designFeedbackMetric1Caption
        // 
        designFeedbackMetric1Caption.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        designFeedbackMetric1Caption.ForeColor = Color.FromArgb(110, 115, 122);
        designFeedbackMetric1Caption.Location = new Point(14, 10);
        designFeedbackMetric1Caption.Name = "designFeedbackMetric1Caption";
        designFeedbackMetric1Caption.Size = new Size(342, 22);
        designFeedbackMetric1Caption.TabIndex = 0;
        designFeedbackMetric1Caption.Text = "TOTAL FEEDBACK";
        designFeedbackMetric1Caption.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // totalValue
        // 
        totalValue.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        totalValue.ForeColor = Color.FromArgb(239, 124, 39);
        totalValue.Location = new Point(14, 34);
        totalValue.Name = "totalValue";
        totalValue.Size = new Size(342, 38);
        totalValue.TabIndex = 1;
        totalValue.Text = "24";
        totalValue.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // designFeedbackMetric2Card
        // 
        designFeedbackMetric2Card.BackColor = Color.White;
        designFeedbackMetric2Card.BorderStyle = BorderStyle.FixedSingle;
        designFeedbackMetric2Card.Controls.Add(designFeedbackMetric2Caption);
        designFeedbackMetric2Card.Controls.Add(pendingValue);
        designFeedbackMetric2Card.Location = new Point(786, 62);
        designFeedbackMetric2Card.Name = "designFeedbackMetric2Card";
        designFeedbackMetric2Card.Size = new Size(370, 82);
        designFeedbackMetric2Card.TabIndex = 2;
        // 
        // designFeedbackMetric2Caption
        // 
        designFeedbackMetric2Caption.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        designFeedbackMetric2Caption.ForeColor = Color.FromArgb(110, 115, 122);
        designFeedbackMetric2Caption.Location = new Point(14, 10);
        designFeedbackMetric2Caption.Name = "designFeedbackMetric2Caption";
        designFeedbackMetric2Caption.Size = new Size(342, 22);
        designFeedbackMetric2Caption.TabIndex = 0;
        designFeedbackMetric2Caption.Text = "NEEDS ATTENTION";
        designFeedbackMetric2Caption.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // pendingValue
        // 
        pendingValue.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        pendingValue.ForeColor = Color.FromArgb(239, 124, 39);
        pendingValue.Location = new Point(14, 34);
        pendingValue.Name = "pendingValue";
        pendingValue.Size = new Size(342, 38);
        pendingValue.TabIndex = 1;
        pendingValue.Text = "2";
        pendingValue.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // designFeedbackFilters
        // 
        designFeedbackFilters.BackColor = Color.White;
        designFeedbackFilters.BorderStyle = BorderStyle.FixedSingle;
        designFeedbackFilters.Controls.Add(designFeedbackFilterLabel);
        designFeedbackFilters.Controls.Add(statusFilter);
        designFeedbackFilters.Controls.Add(search);
        designFeedbackFilters.Controls.Add(refreshButton);
        designFeedbackFilters.Location = new Point(22, 152);
        designFeedbackFilters.Name = "designFeedbackFilters";
        designFeedbackFilters.Size = new Size(1134, 54);
        designFeedbackFilters.TabIndex = 3;
        // 
        // designFeedbackFilterLabel
        // 
        designFeedbackFilterLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        designFeedbackFilterLabel.ForeColor = Color.FromArgb(48, 53, 60);
        designFeedbackFilterLabel.Location = new Point(12, 12);
        designFeedbackFilterLabel.Name = "designFeedbackFilterLabel";
        designFeedbackFilterLabel.Size = new Size(125, 28);
        designFeedbackFilterLabel.TabIndex = 0;
        designFeedbackFilterLabel.Text = "Feedback";
        designFeedbackFilterLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // statusFilter
        // 
        statusFilter.BackColor = Color.White;
        statusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        statusFilter.Font = new Font("Segoe UI", 9F);
        statusFilter.ForeColor = Color.FromArgb(48, 53, 60);
        statusFilter.Location = new Point(143, 17);
        statusFilter.Name = "statusFilter";
        statusFilter.Size = new Size(165, 23);
        statusFilter.TabIndex = 1;
        // 
        // search
        // 
        search.BackColor = Color.White;
        search.BorderStyle = BorderStyle.FixedSingle;
        search.Font = new Font("Segoe UI", 9F);
        search.ForeColor = Color.FromArgb(48, 53, 60);
        search.Location = new Point(343, 17);
        search.Name = "search";
        search.PlaceholderText = "Search student, meal, or comment";
        search.Size = new Size(320, 23);
        search.TabIndex = 2;
        // 
        // refreshButton
        // 
        refreshButton.BackColor = Color.FromArgb(239, 124, 39);
        refreshButton.FlatStyle = FlatStyle.Flat;
        refreshButton.ForeColor = Color.White;
        refreshButton.Location = new Point(700, 10);
        refreshButton.Name = "refreshButton";
        refreshButton.Size = new Size(100, 34);
        refreshButton.TabIndex = 3;
        refreshButton.Text = "Refresh";
        refreshButton.UseVisualStyleBackColor = false;
        // 
        // designFeedbackRecords
        // 
        designFeedbackRecords.BackColor = Color.White;
        designFeedbackRecords.BorderStyle = BorderStyle.FixedSingle;
        designFeedbackRecords.Controls.Add(designFeedbackListTitle);
        designFeedbackRecords.Controls.Add(grid);
        designFeedbackRecords.Location = new Point(22, 220);
        designFeedbackRecords.Name = "designFeedbackRecords";
        designFeedbackRecords.Size = new Size(735, 450);
        designFeedbackRecords.TabIndex = 4;
        // 
        // designFeedbackListTitle
        // 
        designFeedbackListTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        designFeedbackListTitle.ForeColor = Color.FromArgb(48, 53, 60);
        designFeedbackListTitle.Location = new Point(14, 5);
        designFeedbackListTitle.Name = "designFeedbackListTitle";
        designFeedbackListTitle.Size = new Size(400, 30);
        designFeedbackListTitle.TabIndex = 0;
        designFeedbackListTitle.Text = "Feedback Records";
        designFeedbackListTitle.TextAlign = ContentAlignment.MiddleLeft;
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
        grid.Columns.AddRange(new DataGridViewColumn[] { colFeedbackID, colOrderID, colUserID, colStudent, colEmail, colMeal, colRating, colFood, colPortion, colPickUp, colComment, colSubmitted, colStatus, colResponse });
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
        grid.Size = new Size(708, 396);
        grid.TabIndex = 1;
        // 
        // colFeedbackID
        // 
        colFeedbackID.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        colFeedbackID.HeaderText = "Feedback #";
        colFeedbackID.Name = "colFeedbackID";
        colFeedbackID.ReadOnly = true;
        colFeedbackID.Resizable = DataGridViewTriState.True;
        colFeedbackID.Width = 85;
        // 
        // colOrderID
        // 
        colOrderID.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        colOrderID.HeaderText = "Order #";
        colOrderID.Name = "colOrderID";
        colOrderID.ReadOnly = true;
        colOrderID.Resizable = DataGridViewTriState.True;
        colOrderID.Width = 75;
        // 
        // colUserID
        // 
        colUserID.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        colUserID.HeaderText = "User #";
        colUserID.Name = "colUserID";
        colUserID.ReadOnly = true;
        colUserID.Resizable = DataGridViewTriState.True;
        colUserID.Width = 70;
        // 
        // colStudent
        // 
        colStudent.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        colStudent.HeaderText = "Student";
        colStudent.Name = "colStudent";
        colStudent.ReadOnly = true;
        colStudent.Resizable = DataGridViewTriState.True;
        colStudent.Width = 135;
        // 
        // colEmail
        // 
        colEmail.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        colEmail.HeaderText = "Email";
        colEmail.Name = "colEmail";
        colEmail.ReadOnly = true;
        colEmail.Resizable = DataGridViewTriState.True;
        colEmail.Width = 160;
        // 
        // colMeal
        // 
        colMeal.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        colMeal.HeaderText = "Meal";
        colMeal.Name = "colMeal";
        colMeal.ReadOnly = true;
        colMeal.Resizable = DataGridViewTriState.True;
        colMeal.Width = 120;
        // 
        // colRating
        // 
        colRating.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        colRating.HeaderText = "Rating";
        colRating.Name = "colRating";
        colRating.ReadOnly = true;
        colRating.Resizable = DataGridViewTriState.True;
        colRating.Width = 70;
        // 
        // colFood
        // 
        colFood.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        colFood.HeaderText = "Food";
        colFood.Name = "colFood";
        colFood.ReadOnly = true;
        colFood.Resizable = DataGridViewTriState.True;
        colFood.Width = 65;
        // 
        // colPortion
        // 
        colPortion.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        colPortion.HeaderText = "Portion";
        colPortion.Name = "colPortion";
        colPortion.ReadOnly = true;
        colPortion.Resizable = DataGridViewTriState.True;
        colPortion.Width = 75;
        // 
        // colPickUp
        // 
        colPickUp.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        colPickUp.HeaderText = "Pick-Up";
        colPickUp.Name = "colPickUp";
        colPickUp.ReadOnly = true;
        colPickUp.Resizable = DataGridViewTriState.True;
        colPickUp.Width = 75;
        // 
        // colComment
        // 
        colComment.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        colComment.HeaderText = "Comment";
        colComment.Name = "colComment";
        colComment.ReadOnly = true;
        colComment.Resizable = DataGridViewTriState.True;
        colComment.Width = 180;
        // 
        // colSubmitted
        // 
        colSubmitted.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        colSubmitted.HeaderText = "Submitted";
        colSubmitted.Name = "colSubmitted";
        colSubmitted.ReadOnly = true;
        colSubmitted.Resizable = DataGridViewTriState.True;
        colSubmitted.Width = 130;
        // 
        // colStatus
        // 
        colStatus.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        colStatus.HeaderText = "Status";
        colStatus.Name = "colStatus";
        colStatus.ReadOnly = true;
        colStatus.Resizable = DataGridViewTriState.True;
        colStatus.Width = 90;
        // 
        // colResponse
        // 
        colResponse.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        colResponse.HeaderText = "Response";
        colResponse.Name = "colResponse";
        colResponse.ReadOnly = true;
        colResponse.Resizable = DataGridViewTriState.True;
        colResponse.Width = 180;
        // 
        // designFeedbackDetail
        // 
        designFeedbackDetail.BackColor = Color.White;
        designFeedbackDetail.BorderStyle = BorderStyle.FixedSingle;
        designFeedbackDetail.Controls.Add(designFeedbackDetailTitle);
        designFeedbackDetail.Controls.Add(student);
        designFeedbackDetail.Controls.Add(designCommentCaption);
        designFeedbackDetail.Controls.Add(comment);
        designFeedbackDetail.Controls.Add(designResponseCaption);
        designFeedbackDetail.Controls.Add(response);
        designFeedbackDetail.Controls.Add(acknowledgeButton);
        designFeedbackDetail.Controls.Add(replyButton);
        designFeedbackDetail.Controls.Add(flagButton);
        designFeedbackDetail.Location = new Point(775, 220);
        designFeedbackDetail.Name = "designFeedbackDetail";
        designFeedbackDetail.Size = new Size(381, 450);
        designFeedbackDetail.TabIndex = 5;
        // 
        // designFeedbackDetailTitle
        // 
        designFeedbackDetailTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        designFeedbackDetailTitle.ForeColor = Color.FromArgb(48, 53, 60);
        designFeedbackDetailTitle.Location = new Point(16, 10);
        designFeedbackDetailTitle.Name = "designFeedbackDetailTitle";
        designFeedbackDetailTitle.Size = new Size(350, 30);
        designFeedbackDetailTitle.TabIndex = 0;
        designFeedbackDetailTitle.Text = "Feedback Details";
        designFeedbackDetailTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // student
        // 
        student.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        student.ForeColor = Color.FromArgb(48, 53, 60);
        student.Location = new Point(16, 50);
        student.Name = "student";
        student.Size = new Size(350, 30);
        student.TabIndex = 1;
        student.Text = "Student  ·  Hamonado-silog";
        student.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // designCommentCaption
        // 
        designCommentCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        designCommentCaption.ForeColor = Color.FromArgb(110, 115, 122);
        designCommentCaption.Location = new Point(16, 90);
        designCommentCaption.Name = "designCommentCaption";
        designCommentCaption.Size = new Size(350, 20);
        designCommentCaption.TabIndex = 2;
        designCommentCaption.Text = "Comment";
        designCommentCaption.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // comment
        // 
        comment.BackColor = Color.White;
        comment.BorderStyle = BorderStyle.None;
        comment.Font = new Font("Segoe UI", 9F);
        comment.ForeColor = Color.FromArgb(48, 53, 60);
        comment.Location = new Point(16, 112);
        comment.Multiline = true;
        comment.Name = "comment";
        comment.PlaceholderText = "The meal was delicious and ready on time.";
        comment.ReadOnly = true;
        comment.Size = new Size(350, 120);
        comment.TabIndex = 3;
        comment.Text = "The meal was delicious and ready on time.";
        // 
        // designResponseCaption
        // 
        designResponseCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        designResponseCaption.ForeColor = Color.FromArgb(110, 115, 122);
        designResponseCaption.Location = new Point(16, 250);
        designResponseCaption.Name = "designResponseCaption";
        designResponseCaption.Size = new Size(350, 20);
        designResponseCaption.TabIndex = 4;
        designResponseCaption.Text = "Staff response";
        designResponseCaption.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // response
        // 
        response.BackColor = Color.White;
        response.BorderStyle = BorderStyle.FixedSingle;
        response.Font = new Font("Segoe UI", 9F);
        response.ForeColor = Color.FromArgb(48, 53, 60);
        response.Location = new Point(16, 272);
        response.Multiline = true;
        response.Name = "response";
        response.PlaceholderText = "Write a response";
        response.Size = new Size(350, 92);
        response.TabIndex = 5;
        response.Text = "Write a response";
        // 
        // acknowledgeButton
        // 
        acknowledgeButton.BackColor = Color.White;
        acknowledgeButton.FlatStyle = FlatStyle.Flat;
        acknowledgeButton.ForeColor = Color.FromArgb(48, 53, 60);
        acknowledgeButton.Location = new Point(16, 382);
        acknowledgeButton.Name = "acknowledgeButton";
        acknowledgeButton.Size = new Size(110, 34);
        acknowledgeButton.TabIndex = 6;
        acknowledgeButton.Text = "Acknowledge";
        acknowledgeButton.UseVisualStyleBackColor = false;
        // 
        // replyButton
        // 
        replyButton.BackColor = Color.FromArgb(239, 124, 39);
        replyButton.Cursor = Cursors.Hand;
        replyButton.FlatStyle = FlatStyle.Flat;
        replyButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        replyButton.ForeColor = Color.White;
        replyButton.Location = new Point(136, 382);
        replyButton.Name = "replyButton";
        replyButton.Size = new Size(118, 34);
        replyButton.TabIndex = 7;
        replyButton.Text = "Send Reply";
        replyButton.UseVisualStyleBackColor = false;
        // 
        // flagButton
        // 
        flagButton.BackColor = Color.FromArgb(191, 67, 60);
        flagButton.FlatStyle = FlatStyle.Flat;
        flagButton.ForeColor = Color.White;
        flagButton.Location = new Point(264, 382);
        flagButton.Name = "flagButton";
        flagButton.Size = new Size(75, 34);
        flagButton.TabIndex = 8;
        flagButton.Text = "Flag";
        flagButton.UseVisualStyleBackColor = false;
        // 
        // designPageTitle
        // 
        designPageTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        designPageTitle.ForeColor = Color.FromArgb(48, 53, 60);
        designPageTitle.Location = new Point(22, 12);
        designPageTitle.Name = "designPageTitle";
        designPageTitle.Size = new Size(357, 40);
        designPageTitle.TabIndex = 6;
        designPageTitle.Text = "Feedback Management";
        designPageTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // AdminFeedbackManagement
        // 
        BackColor = Color.FromArgb(245, 246, 248);
        Controls.Add(designFeedbackMetric0Card);
        Controls.Add(designFeedbackMetric1Card);
        Controls.Add(designFeedbackMetric2Card);
        Controls.Add(designFeedbackFilters);
        Controls.Add(designFeedbackRecords);
        Controls.Add(designFeedbackDetail);
        Controls.Add(designPageTitle);
        Name = "AdminFeedbackManagement";
        Size = new Size(1170, 690);
        designFeedbackMetric0Card.ResumeLayout(false);
        designFeedbackMetric1Card.ResumeLayout(false);
        designFeedbackMetric2Card.ResumeLayout(false);
        designFeedbackFilters.ResumeLayout(false);
        designFeedbackFilters.PerformLayout();
        designFeedbackRecords.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        designFeedbackDetail.ResumeLayout(false);
        designFeedbackDetail.PerformLayout();
        ResumeLayout(false);
    }

    private System.Windows.Forms.Panel designFeedbackMetric0Card;
    private System.Windows.Forms.Label designFeedbackMetric0Caption;
    private System.Windows.Forms.Label averageValue;
    private System.Windows.Forms.Panel designFeedbackMetric1Card;
    private System.Windows.Forms.Label designFeedbackMetric1Caption;
    private System.Windows.Forms.Label totalValue;
    private System.Windows.Forms.Panel designFeedbackMetric2Card;
    private System.Windows.Forms.Label designFeedbackMetric2Caption;
    private System.Windows.Forms.Label pendingValue;
    private System.Windows.Forms.Panel designFeedbackFilters;
    private System.Windows.Forms.Label designFeedbackFilterLabel;
    private System.Windows.Forms.ComboBox statusFilter;
    private System.Windows.Forms.TextBox search;
    private System.Windows.Forms.Panel designFeedbackRecords;
    private System.Windows.Forms.Label designFeedbackListTitle;
    private DataGridViewTextBoxColumn colFeedbackID;
    private DataGridViewTextBoxColumn colOrderID;
    private DataGridViewTextBoxColumn colUserID;
    private DataGridViewTextBoxColumn colStudent;
    private DataGridViewTextBoxColumn colEmail;
    private DataGridViewTextBoxColumn colMeal;
    private DataGridViewTextBoxColumn colRating;
    private DataGridViewTextBoxColumn colFood;
    private DataGridViewTextBoxColumn colPortion;
    private DataGridViewTextBoxColumn colPickUp;
    private DataGridViewTextBoxColumn colComment;
    private DataGridViewTextBoxColumn colSubmitted;
    private DataGridViewTextBoxColumn colStatus;
    private DataGridViewTextBoxColumn colResponse;
    private System.Windows.Forms.DataGridView grid;
    private System.Windows.Forms.Panel designFeedbackDetail;
    private System.Windows.Forms.Label designFeedbackDetailTitle;
    private System.Windows.Forms.Label student;
    private System.Windows.Forms.Label designCommentCaption;
    private System.Windows.Forms.TextBox comment;
    private System.Windows.Forms.Label designResponseCaption;
    private System.Windows.Forms.TextBox response;
    private System.Windows.Forms.Button replyButton;
    private System.Windows.Forms.Button refreshButton;
    private System.Windows.Forms.Button acknowledgeButton;
    private System.Windows.Forms.Button flagButton;
    private System.Windows.Forms.Label designPageTitle;
}
