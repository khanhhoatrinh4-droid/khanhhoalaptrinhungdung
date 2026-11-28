namespace MiniSupermarket.WinForms;

public partial class FormCustomerManagement
{
    private readonly TextBox txtCustomerId = new();
    private readonly TextBox txtCustomerName = new();
    private readonly TextBox txtPhoneNumber = new();
    private readonly TextBox txtAddress = new();
    private readonly TextBox txtRewardPoints = new();
    private readonly ComboBox cboMembershipRank = new();
    private readonly TextBox txtKeyword = new();
    private readonly DataGridView dgvCustomers = new();

    private void InitializeComponent()
    {
        Text = "Siêu thị mini • Khách hàng";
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
        layout.Controls.Add(new Label { Text = "Quản lý khách hàng", Font = new Font(Font, FontStyle.Bold), AutoSize = true });
        var fields = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
        layout.Controls.Add(fields);
        AddField(fields, "Mã khách", txtCustomerId);
        AddField(fields, "Tên khách hàng", txtCustomerName);
        AddField(fields, "Điện thoại", txtPhoneNumber);
        AddField(fields, "Địa chỉ", txtAddress);
        AddField(fields, "Điểm tích lũy", txtRewardPoints);
        AddField(fields, "Hạng thành viên", cboMembershipRank);
        AddField(fields, "Từ khóa tìm kiếm", txtKeyword);
        txtCustomerId.ReadOnly = true;
        cboMembershipRank.DropDownStyle = ComboBoxStyle.DropDownList;
        cboMembershipRank.Items.AddRange(["Chuẩn", "Bạc", "Vàng", "Bạch Kim"]);
        ClearInputs();
        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
        layout.Controls.Add(actions);
        AddButton(actions, "Tải lại", btnLoad_Click);
        AddButton(actions, "Thêm", btnAdd_Click);
        AddButton(actions, "Sửa", btnUpdate_Click);
        AddButton(actions, "Xóa", btnDelete_Click);
        AddButton(actions, "Tìm kiếm", btnSearch_Click);
        
        dgvCustomers.Dock = DockStyle.Fill;
        dgvCustomers.ReadOnly = true;
        dgvCustomers.AllowUserToAddRows = false;
        dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvCustomers.CellClick += dgvCustomers_CellClick;
        layout.Controls.Add(dgvCustomers);
        Shown += FormCustomerManagement_Load;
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
