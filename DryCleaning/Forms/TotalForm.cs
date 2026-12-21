namespace DryCleaning.Forms;

public class TotalForm : Form
{
    public TotalForm(decimal total)
    {
        Text = "Общая сумма заказов";
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(450, 250);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        var title = new Label
        {
            Text = "ОБЩАЯ СУММА ЗАКАЗОВ",
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            Dock = DockStyle.Top,
            Height = 65,
            TextAlign = ContentAlignment.MiddleCenter
        };

        var amount = new Label
        {
            Text = total.ToString("N2") + " руб.",
            Font = new Font("Segoe UI", 24, FontStyle.Bold),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter
        };

        Controls.Add(amount);
        Controls.Add(title);
    }
}