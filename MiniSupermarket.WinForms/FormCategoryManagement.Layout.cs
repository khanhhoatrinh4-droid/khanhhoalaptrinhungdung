namespace MiniSupermarket.WinForms;

public partial class FormCategoryManagement
{
    private readonly TextBox txtId = new();
    private readonly TextBox txtCategoryName = new();
    private readonly TextBox txtDescription = new();
    private readonly TextBox txtKeyword = new();
    private readonly DataGridView dgvCategories = new();

    private void InitializeComponent()
    {
        Text = "Siêu thị mini • Nhóm hàng";
        ClientSize = new Size(1020, 640);
        MinimumSize = new Size(840, 580);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10);
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(16), ColumnCount = 1, RowCount = 4 };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(layout);
        layout.Controls.Add(new Label { Text = "Quản lý nhóm hàng", Font = new Font(Font, FontStyle.Bold), AutoSize = true });
        var fields = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
        layout.Controls.Add(fields);
        AddField(fields, "Mã nhóm", txtId);
        AddField(fields, "Tên nhóm hàng", txtCategoryName);
        AddField(fields, "Mô tả", txtDescription);
        AddField(fields, "Từ khóa tìm kiếm", txtKeyword);
        txtId.ReadOnly = true;
        
        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
        layout.Controls.Add(actions);
        AddButton(actions, "Tải lại", btnLoad_Click);
        AddButton(actions, "Thêm", btnAdd_Click);
        AddButton(actions, "Sửa", btnUpdate_Click);
        AddButton(actions, "Xóa", btnDelete_Click);
        AddButton(actions, "Tìm kiếm", btnSearch_Click);
        AddButton(actions, "Khách hàng →", (_, _) => { using var form = new FormCustomerManagement(); form.ShowDialog(this); });
        dgvCategories.Dock = DockStyle.Fill;
        dgvCategories.ReadOnly = true;
        dgvCategories.AllowUserToAddRows = false;
        dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvCategories.CellClick += dgvCategories_CellClick;
        layout.Controls.Add(dgvCategories);
        Shown += FormCategoryManagement_Load;
    }

    private static void AddField(FlowLayoutPanel parent, string title, Control input)
    {
        var group = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, AutoSize = true, WrapContents = false };
        group.Controls.Add(new Label { Text = title, AutoSize = true });
        input.Width = 174;
        group.Controls.Add(input);
        parent.Controls.Add(group);
    }

    private static void AddButton(FlowLayoutPanel parent, string title, EventHandler handler)
    {
        var button = new Button { Text = title, AutoSize = true };
        button.Click += handler;
        parent.Controls.Add(button);
    }
}
