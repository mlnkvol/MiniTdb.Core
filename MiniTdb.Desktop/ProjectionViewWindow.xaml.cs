using System.Windows;
using MiniTdb.Core;


namespace MiniTdb.Desktop
{
    public partial class ProjectionViewWindow : Window
    {
        public ProjectionViewWindow(Table projected)
        {
            InitializeComponent();
            Grid.ItemsSource = projected.ToDataTable().DefaultView;
        }
    }
}