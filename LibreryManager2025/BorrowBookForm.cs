using System;
using System.Linq;
using System.Windows.Forms;

namespace LibraryManager2025
{
    public class BorrowBookForm : Form
    {
        TextBox txtUsername, txtBookId;
        DateTimePicker dtFrom, dtTo;
        Button btnBorrow;
        public BorrowBookForm()
        {
            Text = "امانت دادن کتاب"; Width = 650; Height = 360;
            var lbl1 = new Label { Text = "نام کاربری عضو:", Left = 30, Top = 30 };
            txtUsername = new TextBox { Left = 160, Top = 30, Width = 300 };
            var lbl2 = new Label { Text = "شناسه کتاب (ID):", Left = 30, Top = 80 };
            txtBookId = new TextBox { Left = 160, Top = 80, Width = 300 };
            var lbl3 = new Label { Text = "از تاریخ:", Left = 30, Top = 130 };
            dtFrom = new DateTimePicker { Left = 160, Top = 130, Width = 200 };
            var lbl4 = new Label { Text = "تا تاریخ:", Left = 30, Top = 180 };
            dtTo = new DateTimePicker { Left = 160, Top = 180, Width = 200 };
            btnBorrow = new Button { Text = "امانت کن", Left = 160, Top = 230 };
            btnBorrow.Click += BtnBorrow_Click;
            Controls.AddRange(new Control[] { lbl1, txtUsername, lbl2, txtBookId, lbl3, dtFrom, lbl4, dtTo, btnBorrow });
        }

        private void BtnBorrow_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtBookId.Text)) { MessageBox.Show("نام کاربری و شناسه کتاب لازم است."); return; }
            var users = FileStorage.ReadLines(FileStorage.UsersFile).Select(l => FileStorage.Decode(l)).ToArray();
            var user = users.FirstOrDefault(u => u.Length >= 1 && u[0] == txtUsername.Text.Trim());
            if (user == null) { MessageBox.Show("عضو یافت نشد."); return; }
            var books = FileStorage.ReadLines(FileStorage.BooksFile).Select(l => FileStorage.Decode(l)).ToArray();
            var book = books.FirstOrDefault(b => b.Length >= 1 && b[0] == txtBookId.Text.Trim());
            if (book == null) { MessageBox.Show("کتاب با این شناسه یافت نشد."); return; }

            var line = FileStorage.Encode(txtBookId.Text.Trim(), txtUsername.Text.Trim(), dtFrom.Value.ToString("yyyy-MM-dd"), dtTo.Value.ToString("yyyy-MM-dd"));
            FileStorage.AppendLine(FileStorage.BorrowsFile, line);
            MessageBox.Show("عملیات امانت با موفقیت ثبت شد.");
            txtBookId.Text = txtUsername.Text = string.Empty;
        }
    }
}