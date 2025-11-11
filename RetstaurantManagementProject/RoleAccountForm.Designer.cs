namespace RetstaurantManagementProject
{
    partial class RoleAccountForm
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
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cmdClear = new System.Windows.Forms.Button();
            this.cmdDelete = new System.Windows.Forms.Button();
            this.cmdUpdate = new System.Windows.Forms.Button();
            this.cmdAdd = new System.Windows.Forms.Button();
            this.lsvRoleAccounts = new System.Windows.Forms.ListView();
            this.ID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.RoleID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.AccountName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Actived = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Notes = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.cbbRole = new System.Windows.Forms.ComboBox();
            this.cbbAccount = new System.Windows.Forms.ComboBox();
            this.chkActived = new System.Windows.Forms.CheckBox();
            this.label4 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(59, 290);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(51, 16);
            this.label3.TabIndex = 30;
            this.label3.Text = "Ghi chú";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(56, 156);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(71, 16);
            this.label2.TabIndex = 29;
            this.label2.Text = "Tên quyền";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(56, 80);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 16);
            this.label1.TabIndex = 28;
            this.label1.Text = "Tên người dùng";
            // 
            // cmdClear
            // 
            this.cmdClear.Location = new System.Drawing.Point(269, 507);
            this.cmdClear.Name = "cmdClear";
            this.cmdClear.Size = new System.Drawing.Size(96, 36);
            this.cmdClear.TabIndex = 27;
            this.cmdClear.Text = "Làm mới";
            this.cmdClear.UseVisualStyleBackColor = true;
            this.cmdClear.Click += new System.EventHandler(this.cmdClear_Click);
            // 
            // cmdDelete
            // 
            this.cmdDelete.Location = new System.Drawing.Point(92, 507);
            this.cmdDelete.Name = "cmdDelete";
            this.cmdDelete.Size = new System.Drawing.Size(96, 36);
            this.cmdDelete.TabIndex = 26;
            this.cmdDelete.Text = "Xóa";
            this.cmdDelete.UseVisualStyleBackColor = true;
            this.cmdDelete.Click += new System.EventHandler(this.cmdDelete_Click);
            // 
            // cmdUpdate
            // 
            this.cmdUpdate.Location = new System.Drawing.Point(269, 426);
            this.cmdUpdate.Name = "cmdUpdate";
            this.cmdUpdate.Size = new System.Drawing.Size(96, 36);
            this.cmdUpdate.TabIndex = 25;
            this.cmdUpdate.Text = "Cập nhập";
            this.cmdUpdate.UseVisualStyleBackColor = true;
            this.cmdUpdate.Click += new System.EventHandler(this.cmdUpdate_Click);
            // 
            // cmdAdd
            // 
            this.cmdAdd.Location = new System.Drawing.Point(92, 426);
            this.cmdAdd.Name = "cmdAdd";
            this.cmdAdd.Size = new System.Drawing.Size(96, 36);
            this.cmdAdd.TabIndex = 24;
            this.cmdAdd.Text = "Thêm";
            this.cmdAdd.UseVisualStyleBackColor = true;
            this.cmdAdd.Click += new System.EventHandler(this.cmdAdd_Click);
            // 
            // lsvRoleAccounts
            // 
            this.lsvRoleAccounts.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.ID,
            this.RoleID,
            this.AccountName,
            this.Actived,
            this.Notes});
            this.lsvRoleAccounts.FullRowSelect = true;
            this.lsvRoleAccounts.GridLines = true;
            this.lsvRoleAccounts.HideSelection = false;
            this.lsvRoleAccounts.Location = new System.Drawing.Point(447, 72);
            this.lsvRoleAccounts.Name = "lsvRoleAccounts";
            this.lsvRoleAccounts.Size = new System.Drawing.Size(513, 462);
            this.lsvRoleAccounts.TabIndex = 23;
            this.lsvRoleAccounts.UseCompatibleStateImageBehavior = false;
            this.lsvRoleAccounts.View = System.Windows.Forms.View.Details;
            this.lsvRoleAccounts.Click += new System.EventHandler(this.lsvRoleAccounts_Click);
            // 
            // ID
            // 
            this.ID.Text = "ID";
            // 
            // RoleID
            // 
            this.RoleID.Text = "Mã phân quyền";
            // 
            // AccountName
            // 
            this.AccountName.Text = "Tên tài khoản";
            // 
            // Actived
            // 
            this.Actived.Text = "Trạng thái";
            // 
            // Notes
            // 
            this.Notes.Text = "Ghi chú";
            // 
            // txtNotes
            // 
            this.txtNotes.Location = new System.Drawing.Point(166, 285);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(238, 104);
            this.txtNotes.TabIndex = 22;
            // 
            // cbbRole
            // 
            this.cbbRole.FormattingEnabled = true;
            this.cbbRole.Location = new System.Drawing.Point(166, 148);
            this.cbbRole.Name = "cbbRole";
            this.cbbRole.Size = new System.Drawing.Size(238, 24);
            this.cbbRole.TabIndex = 21;
            // 
            // cbbAccount
            // 
            this.cbbAccount.FormattingEnabled = true;
            this.cbbAccount.Location = new System.Drawing.Point(166, 72);
            this.cbbAccount.Name = "cbbAccount";
            this.cbbAccount.Size = new System.Drawing.Size(238, 24);
            this.cbbAccount.TabIndex = 20;
            // 
            // chkActived
            // 
            this.chkActived.AutoSize = true;
            this.chkActived.Location = new System.Drawing.Point(166, 216);
            this.chkActived.Name = "chkActived";
            this.chkActived.Size = new System.Drawing.Size(199, 20);
            this.chkActived.TabIndex = 31;
            this.chkActived.Text = "Hoạt động/ không hoạt động";
            this.chkActived.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(59, 220);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(67, 16);
            this.label4.TabIndex = 32;
            this.label4.Text = "Trạng thái";
            // 
            // RoleAccountForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1021, 606);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.chkActived);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmdClear);
            this.Controls.Add(this.cmdDelete);
            this.Controls.Add(this.cmdUpdate);
            this.Controls.Add(this.cmdAdd);
            this.Controls.Add(this.lsvRoleAccounts);
            this.Controls.Add(this.txtNotes);
            this.Controls.Add(this.cbbRole);
            this.Controls.Add(this.cbbAccount);
            this.Name = "RoleAccountForm";
            this.Text = "RoleAccountForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button cmdClear;
        private System.Windows.Forms.Button cmdDelete;
        private System.Windows.Forms.Button cmdUpdate;
        private System.Windows.Forms.Button cmdAdd;
        private System.Windows.Forms.ListView lsvRoleAccounts;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.ComboBox cbbRole;
        private System.Windows.Forms.ComboBox cbbAccount;
        private System.Windows.Forms.ColumnHeader ID;
        private System.Windows.Forms.ColumnHeader RoleID;
        private System.Windows.Forms.ColumnHeader AccountName;
        private System.Windows.Forms.ColumnHeader Actived;
        private System.Windows.Forms.ColumnHeader Notes;
        private System.Windows.Forms.CheckBox chkActived;
        private System.Windows.Forms.Label label4;
    }
}