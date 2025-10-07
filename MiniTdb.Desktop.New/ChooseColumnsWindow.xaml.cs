using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace MiniTdb.Desktop
{
    public partial class ChooseColumnsWindow : Window
    {
        public List<string> Selected { get; } = new();
        public ChooseColumnsWindow(string title, System.Collections.Generic.IEnumerable<string> items, bool singleSelection)
        {
            InitializeComponent();
            TitleText.Text = title;
            List.ItemsSource = items.ToList();
            List.SelectionMode = singleSelection ? System.Windows.Controls.SelectionMode.Single : System.Windows.Controls.SelectionMode.Extended;
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            foreach (var it in List.SelectedItems) Selected.Add(it.ToString()!);
            if (Selected.Count == 0) return;
            DialogResult = true;
        }
    }
}
