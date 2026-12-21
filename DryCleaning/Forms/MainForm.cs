
using System.Drawing.Printing;
using DryCleaning.Models;
using DryCleaning.Services;

namespace DryCleaning.Forms;

public class MainForm : Form
{
    private readonly OrderService orderService;
    private readonly ReceiptService receiptService = new();

    private readonly TextBox ownerTextBox = new();
    private readonly TextBox descriptionTextBox = new();

    private readonly ComboBox serviceComboBox = new();

    private readonly DateTimePicker datePicker = new();

    private readonly NumericUpDown costNumeric = new();

    private readonly DataGridView ordersGrid = new();

    private readonly Button addButton = new();
    private readonly Button refreshButton = new();
    private readonly Button printButton = new();

    private Order? selectedOrder;

    private PrintDocument? printDocument;
    private string receiptText = string.Empty;

    public MainForm(OrderService orderService)
    {
        this.orderService = orderService;

        InitializeInterface();
        LoadOrders();
    }

    private void InitializeInterface()
    {
        Text = "Химчистка — учёт заказов";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(1100, 700);
        MinimumSize = new Size(900, 600);

        Font = new Font("Segoe UI", 10);

        var mainPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(15)
        };

        mainPanel.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 245));

        mainPanel.RowStyles.Add(
            new RowStyle(SizeType.Percent, 100));

        Controls.Add(mainPanel);

        // Заголовок

        var title = new Label
        {
            Text = "ХИМЧИСТКА",
            Font = new Font("Segoe UI", 20, FontStyle.Bold),
            Dock = DockStyle.Top,
            Height = 40,
            TextAlign = ContentAlignment.MiddleCenter
        };

        // Форма ввода

        var inputGroup = new GroupBox
        {
            Text = "Новая заявка",
            Dock = DockStyle.Fill,
            Padding = new Padding(10)
        };

        var inputTable = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 4
        };

        inputTable.ColumnStyles.Add(
            new ColumnStyle(SizeType.Absolute, 150));

        inputTable.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 50));

        inputTable.ColumnStyles.Add(
            new ColumnStyle(SizeType.Absolute, 150));

        inputTable.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 50));

        for (int i = 0; i < 4; i++)
        {
            inputTable.RowStyles.Add(
                new RowStyle(SizeType.Percent, 25));
        }

        ownerTextBox.Dock = DockStyle.Fill;

        descriptionTextBox.Dock = DockStyle.Fill;

        serviceComboBox.Dock = DockStyle.Fill;
        serviceComboBox.DropDownStyle =
            ComboBoxStyle.DropDownList;

        serviceComboBox.Items.AddRange(new object[]
        {
            "Стирка",
            "Химчистка",
            "Глажка",
            "Удаление пятен",
            "Ремонт одежды"
        });

        serviceComboBox.SelectedIndex = 0;

        datePicker.Dock = DockStyle.Fill;
        datePicker.Format = DateTimePickerFormat.Short;

        costNumeric.Dock = DockStyle.Fill;
        costNumeric.Minimum = 0;
        costNumeric.Maximum = 1000000;
        costNumeric.DecimalPlaces = 2;
        costNumeric.Increment = 50;
        costNumeric.Value = 500;

        inputTable.Controls.Add(
            CreateLabel("ФИО владельца:"), 0, 0);

        inputTable.Controls.Add(ownerTextBox, 1, 0);

        inputTable.Controls.Add(
            CreateLabel("Описание изделия:"), 2, 0);

        inputTable.Controls.Add(descriptionTextBox, 3, 0);

        inputTable.Controls.Add(
            CreateLabel("Вид услуги:"), 0, 1);

        inputTable.Controls.Add(serviceComboBox, 1, 1);

        inputTable.Controls.Add(
            CreateLabel("Дата приёма:"), 2, 1);

        inputTable.Controls.Add(datePicker, 3, 1);

        inputTable.Controls.Add(
            CreateLabel("Стоимость (руб.):"), 0, 2);

        inputTable.Controls.Add(costNumeric, 1, 2);

        // Кнопки

        var buttonsPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            Padding = new Padding(0, 5, 0, 0)
        };

        ConfigureButton(addButton, "Добавить заявку");
        ConfigureButton(refreshButton, "Обновить список");
        ConfigureButton(printButton, "Печать квитанции");
        ConfigureButton(totalButton, "Общая сумма");

        addButton.Click += AddButton_Click;
        refreshButton.Click += (_, _) => LoadOrders();
        printButton.Click += PrintButton_Click;
        totalButton.Click += TotalButton_Click;

        buttonsPanel.Controls.Add(addButton);
        buttonsPanel.Controls.Add(refreshButton);
        buttonsPanel.Controls.Add(printButton);
        buttonsPanel.Controls.Add(totalButton);

        inputTable.Controls.Add(buttonsPanel, 0, 3);
        inputTable.SetColumnSpan(buttonsPanel, 4);

        inputGroup.Controls.Add(inputTable);

        // Таблица заказов

        var ordersGroup = new GroupBox
        {
            Text = "Список заявок",
            Dock = DockStyle.Fill,
            Padding = new Padding(10)
        };

        ordersGrid.Dock = DockStyle.Fill;
        ordersGrid.ReadOnly = true;
        ordersGrid.AllowUserToAddRows = false;
        ordersGrid.AllowUserToDeleteRows = false;
        ordersGrid.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect;

        ordersGrid.MultiSelect = false;
        ordersGrid.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;

        ordersGrid.SelectionChanged +=
            OrdersGrid_SelectionChanged;

        ordersGroup.Controls.Add(ordersGrid);

        var topPanel = new Panel
        {
            Dock = DockStyle.Fill
        };

        topPanel.Controls.Add(inputGroup);
        topPanel.Controls.Add(title);

        title.Dock = DockStyle.Top;
        inputGroup.Dock = DockStyle.Fill;

        mainPanel.Controls.Add(topPanel, 0, 0);
        mainPanel.Controls.Add(ordersGroup, 0, 1);
    }

    private Label CreateLabel(string text)
    {
        return new Label
        {
            Text = text,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };
    }

    private void ConfigureButton(Button button, string text)
    {
        button.Text = text;
        button.Width = 165;
        button.Height = 35;
        button.Margin = new Padding(5);
    }

    private void AddButton_Click(object? sender, EventArgs e)
    {
        try
        {
            orderService.CreateOrder(
                ownerTextBox.Text,
                descriptionTextBox.Text,
                serviceComboBox.Text,
                datePicker.Value.Date,
                costNumeric.Value
            );

            MessageBox.Show(
                "Заявка успешно добавлена.",
                "Успех",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            ownerTextBox.Clear();
            descriptionTextBox.Clear();

            serviceComboBox.SelectedIndex = 0;
            datePicker.Value = DateTime.Today;
            costNumeric.Value = 500;

            LoadOrders();
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(
                ex.Message,
                "Ошибка ввода",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Не удалось сохранить заявку:\n" + ex.Message,
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    private void LoadOrders()
    {
        try
        {
            ordersGrid.DataSource = null;

            ordersGrid.DataSource =
                orderService.GetOrders()
                    .Select(order => new
                    {
                        order.Id,
                        order.OwnerName,
                        order.ItemDescription,
                        order.ServiceType,
                        AcceptanceDate =
                            order.AcceptanceDate.ToString("dd.MM.yyyy"),
                        Cost = order.Cost.ToString("N2") + " руб."
                    })
                    .ToList();

            if (ordersGrid.Columns.Count > 0)
            {
                ordersGrid.Columns["Id"]!.HeaderText =
                    "Номер заказа";

                ordersGrid.Columns["OwnerName"]!.HeaderText =
                    "ФИО владельца";

                ordersGrid.Columns["ItemDescription"]!.HeaderText =
                    "Изделие";

                ordersGrid.Columns["ServiceType"]!.HeaderText =
                    "Услуга";

                ordersGrid.Columns["AcceptanceDate"]!.HeaderText =
                    "Дата приёма";

                ordersGrid.Columns["Cost"]!.HeaderText =
                    "Стоимость";
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Ошибка загрузки заявок:\n" + ex.Message,
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    private void OrdersGrid_SelectionChanged(
        object? sender,
        EventArgs e)
    {
        if (ordersGrid.CurrentRow == null)
        {
            selectedOrder = null;
            return;
        }

        if (ordersGrid.CurrentRow.Cells["Id"].Value == null)
        {
            selectedOrder = null;
            return;
        }

        int selectedId = Convert.ToInt32(
            ordersGrid.CurrentRow.Cells["Id"].Value
        );

        selectedOrder = orderService.GetOrders()
            .FirstOrDefault(order => order.Id == selectedId);
    }

    private void PrintButton_Click(object? sender, EventArgs e)
    {
        if (selectedOrder == null)
        {
            MessageBox.Show(
                "Сначала выберите заявку в таблице.",
                "Внимание",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );

            return;
        }

        receiptText = receiptService.CreateReceipt(selectedOrder);

        printDocument = new PrintDocument();

        printDocument.PrintPage += PrintDocument_PrintPage;

        using var preview = new PrintPreviewDialog
        {
            Document = printDocument,
            Width = 900,
            Height = 700
        };

        preview.ShowDialog();

        printDocument.Dispose();
        printDocument = null;
    }

    private void PrintDocument_PrintPage(
        object sender,
        PrintPageEventArgs e)
    {
        using var font = new Font("Consolas", 12);

        e.Graphics.DrawString(
            receiptText,
            font,
            Brushes.Black,
            new RectangleF(
                e.MarginBounds.Left,
                e.MarginBounds.Top,
                e.MarginBounds.Width,
                e.MarginBounds.Height
            )
        );

        e.HasMorePages = false;
    }

    private void TotalButton_Click(object? sender, EventArgs e)
    {
        decimal total = orderService.GetTotalCost();

        using var form = new TotalForm(total);

        form.ShowDialog(this);
    }
}
