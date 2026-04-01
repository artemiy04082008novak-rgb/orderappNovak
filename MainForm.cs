using System;
using System.Windows.Forms;

namespace OrderApp
{
    public class MainForm : Form
    {
        TextBox txtName = new TextBox { Top = 20, Left = 20, Width = 200 };
        Button btnOrder = new Button { Top = 60, Left = 20, Text = "Оформить заказ" };
        Label lblResult = new Label { Top = 100, Left = 20, Width = 300 };

        public MainForm()
        {
            Text = "Главное окно";
            Controls.Add(txtName);
            Controls.Add(btnOrder);
            Controls.Add(lblResult);

            btnOrder.Click += BtnOrder_Click;
        }

        private void BtnOrder_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите имя клиента!");
                return;
            }

            var orderWindow = new OrderWindow(txtName.Text);

            if (orderWindow.ShowDialog() == DialogResult.OK)
                lblResult.Text = $"Сумма заказа: {orderWindow.TotalPrice} ₽";
            else
                lblResult.Text = "Заказ отменён";
        }
    }
}
