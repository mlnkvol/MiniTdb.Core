using System;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Windows;
using Microsoft.Win32;
using MiniTdb.Core;


namespace MiniTdb.Desktop
{
    public partial class MainWindow : Window
    {
        private Database _db = new();
        private readonly ObservableCollection<string> _tableNames = new();
        private Table? _current;
        private DataTable? _dt;


        public MainWindow()
        {
            InitializeComponent();
            TablesList.ItemsSource = _tableNames;// демо: таблиця з Enum та Email
            var t = _db.CreateTable("Students");
            t.AddColumn("Id", DataType.Integer);
            t.AddColumn("Name", DataType.String, maxLength: 50);
            t.AddColumn("Group", DataType.Enum, enumValues: new[] { "A", "B", "C" });
            t.AddColumn("Email", DataType.Email);
            t.InsertRow(new() { { "Id", 1 }, { "Name", "Olga" }, { "Group", "A" }, { "Email", "olga@example.com" } });
            RefreshTablesList();
        }


        private void RefreshTablesList()
        {
            _tableNames.Clear();
            foreach (var t in _db.Tables) _tableNames.Add(t.Name);
            if (_db.Tables.Count > 0)
                TablesList.SelectedIndex = 0;
            else
                Grid.ItemsSource = null;
        }


        private void LoadTableToGrid(Table t)
        {
            _current = t;
            _dt = t.ToDataTable();
            Grid.ItemsSource = _dt.DefaultView;
        }


        private void TablesList_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (TablesList.SelectedItem is string name)
            {
                var t = _db.GetTable(name);
                LoadTableToGrid(t);
            }
        }


        private void CreateTable_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new TextPromptWindow("New table name:");
            if (dlg.ShowDialog() == true)
            {
                try { _db.CreateTable(dlg.ResultText!); RefreshTablesList(); } catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error); }
            }
        }


        private void DeleteTable_Click(object sender, RoutedEventArgs e)
        {
            if (TablesList.SelectedItem is string name)
            {
                _db.DropTable(name);
                RefreshTablesList();
                _dt = null; _current = null;
            }
        }


        private void AddColumn_Click(object sender, RoutedEventArgs e)
        {
            if (_current is null) return;
            var dlg = new AddColumnWindow();
            if (dlg.ShowDialog() == true)
            {
                try
                {
                    _current.AddColumn(dlg.ColumnName!, dlg.SelectedType, dlg.MaxLength, dlg.EnumValues);
                    LoadTableToGrid(_current);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }


        private void DeleteColumn_Click(object sender, RoutedEventArgs e)
        {
            if (_current is null || _current.Columns.Count == 0) return;
            var names = _current.Columns.Select(c => c.Name).ToList();
            var dlg = new ChooseColumnsWindow("Select column to delete", names, singleSelection: true);
            if (dlg.ShowDialog() == true && dlg.Selected.Count == 1)
            {
                try { _current.RemoveColumn(dlg.Selected[0]); LoadTableToGrid(_current); }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error); }
            }
        }


        private void ApplyEdits_Click(object sender, RoutedEventArgs e)
        {
            if (_current is null || _dt is null) return;
            try { _current.ApplyFromDataTable(_dt); MessageBox.Show("Changes applied.", "OK", MessageBoxButton.OK, MessageBoxImage.Information); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Validation error", MessageBoxButton.OK, MessageBoxImage.Warning); LoadTableToGrid(_current); }
        }


        private void Project_Click(object sender, RoutedEventArgs e)
        {
            if (_current is null) return;
            var names = _current.Columns.Select(c => c.Name).ToList();
            var dlg = new ChooseColumnsWindow("Project columns", names, singleSelection: false);
            if (dlg.ShowDialog() == true && dlg.Selected.Count > 0)
            {
                var projected = _current.Project(dlg.Selected);
                var w = new ProjectionViewWindow(projected) { Owner = this };
                w.ShowDialog();
            }
        }
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            var sfd = new SaveFileDialog { Filter = "MiniTdb (*.minidb.json)|*.minidb.json|JSON (*.json)|*.json", FileName = "database.minidb.json" };
            if (sfd.ShowDialog() == true)
            {
                try { DatabaseSerializer.Save(_db, sfd.FileName); MessageBox.Show("Saved."); }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Save error", MessageBoxButton.OK, MessageBoxImage.Error); }
            }
        }


        private void Load_Click(object sender, RoutedEventArgs e)
        {
            var ofd = new OpenFileDialog { Filter = "MiniTdb (*.minidb.json;*.json)|*.minidb.json;*.json" };
            if (ofd.ShowDialog() == true)
            {
                try { _db = DatabaseSerializer.Load(ofd.FileName); RefreshTablesList(); }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Load error", MessageBoxButton.OK, MessageBoxImage.Error); }
            }
        }
    }
}