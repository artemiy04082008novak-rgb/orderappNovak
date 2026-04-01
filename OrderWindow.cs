using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace OrderApp
{
    public class OrderWindow : Form
    {
        public int TotalPrice { get; private set; }

        CheckBox cb1 = new CheckBox { Text = "Пицца (200 ₽)", Top = 40, Left = 20 };
        CheckBox cb2 = new CheckBox { Text = "Бургер (100 ₽)", Top = 70, Left = 20 };
        CheckBox cb3 = new CheckBox { Text = "Напиток (50 ₽)", Top = 100, Left = 20 };

        public OrderWindow(string name)
        {
            Text = "Заказ";
            Controls.Add(new Label { Text = $"Здравствуйте, {name}!", Top = 10, Left = 20 });

            Controls.Add(cb1);
            Controls.Add(cb2);
            Controls.Add(cb3);

            var btnConfirm = new Button { Text = "Подтвердить", Top = 140, Left = 20 };
            var btnCancel = new Button { Text = "Отмена", Top = 140, Left = 140 };
            var btnDetails = new Button { Text = "Детали", Top = 180, Left = 20 };

            Controls.Add(btnConfirm);
            Controls.Add(btnCancel);
            Controls.Add(btnDetails);

            btnConfirm.Click += Confirm;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            btnDetails.Click += ShowDetails;
        }

        void Confirm(object sender, EventArgs e)
        {
            int total = 0;
            if (cb1.Checked) total += 200;
            if (cb2.Checked) total += 100;
            if (cb3.Checked) total += 50;

            if (total == 0)
            {
                MessageBox.Show("Выберите хотя бы один пункт!");
                return;
            }

            TotalPrice = total;
            DialogResult = DialogResult.OK;
            Close();
        }

        void ShowDetails(object sender, EventArgs e)
        {
            var items = new List<string>();
            if (cb1.Checked) items.Add("Пицца");
            if (cb2.Checked) items.Add("Бургер");
            if (cb3.Checked) items.Add("Напиток");

            new DetailsForm(items).Show();
        }
    }
}
