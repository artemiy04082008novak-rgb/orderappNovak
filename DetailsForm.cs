using System.Collections.Generic;
using System.Windows.Forms;

namespace OrderApp
{
    public class DetailsForm : Form
    {
        public DetailsForm(List<string> items)
        {
            Text = "Детали";
            var list = new ListBox { Dock = DockStyle.Fill };
            Controls.Add(list);

            if (items.Count == 0)
                list.Items.Add("Ничего не выбрано");
            else
                items.ForEach(i => list.Items.Add(i));
        }
    }
}
