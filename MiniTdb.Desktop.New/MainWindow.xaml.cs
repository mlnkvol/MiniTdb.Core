using System;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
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
            TablesList.ItemsSource = _tableNames;

            var t = _db.CreateTable("Students");
            t.AddColumn("Id", DataType.Integer);
            t.AddColumn("Name", DataType.String, maxLength: 50);
            t.AddColumn("Group", DataType.Enum, enumValues: new[] { "A", "B", "C" });
            t.AddColumn("Email", DataType.Email);
            t.InsertRow(new Dictionary<string, object?> {
                { "Id", 1 }, { "Name", "Olga" }, { "Group", "A" }, { "Email", "olga@example.com" }
            });

            RefreshTablesList();
        }

        private void RefreshTablesList()
        {
            _tableNames.Clear();
            foreach (var t in _db.Tables) _tableNames.Add(t.Name);
            TablesList.SelectedIndex = _db.Tables.Count > 0 ? 0 : -1;
        }

        private void LoadTableToGrid(Table t)
        {
            _current = t;
            _dt = t.ToDataTable();
            Grid.ItemsSource = _dt.DefaultView;
        }

        private void TablesList_SelectionChanged(object sender, SelectionChangedEventArgs e)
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
                try
                {
                    _db.CreateTable(dlg.ResultText!);
                    RefreshTablesList();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error");
                }
            }
        }

        private void DeleteTable_Click(object sender, RoutedEventArgs e)
        {
            if (TablesList.SelectedItem is string name)
            {
                _db.DropTable(name);
                RefreshTablesList();
                Grid.ItemsSource = null;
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
                    MessageBox.Show(ex.Message, "Error");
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
                try
                {
                    _current.RemoveColumn(dlg.Selected[0]);
                    LoadTableToGrid(_current);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error");
                }
            }
        }

        private void ApplyEdits_Click(object sender, RoutedEventArgs e)
        {
            if (_current is null || _dt is null) return;

            try
            {
                _current.ApplyFromDataTable(_dt);
                MessageBox.Show("Changes applied.", "OK");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validation error");
                LoadTableToGrid(_current); 
            }
        }

        private void Project_Click(object sender, RoutedEventArgs e)
        {
            if (_current is null) return;

            var names = _current.Columns.Select(c => c.Name).ToList();
            var dlg = new ChooseColumnsWindow("Project columns", names, singleSelection: false);

            if (dlg.ShowDialog() == true && dlg.Selected.Count > 0)
            {
                var projected = _current.Project(dlg.Selected);
                new ProjectionViewWindow(projected) { Owner = this }.ShowDialog();
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            var sfd = new SaveFileDialog
            {
                Filter = "MiniTdb (*.minidb.json)|*.minidb.json|JSON (*.json)|*.json",
                FileName = "database.minidb.json"
            };

            if (sfd.ShowDialog() == true)
            {
                try
                {
                    DatabaseSerializer.Save(_db, sfd.FileName);
                    MessageBox.Show("Saved.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Save error");
                }
            }
        }

        private void Load_Click(object sender, RoutedEventArgs e)
        {
            var ofd = new OpenFileDialog
            {
                Filter = "MiniTdb (*.minidb.json;*.json)|*.minidb.json;*.json"
            };

            if (ofd.ShowDialog() == true)
            {
                try
                {
                    _db = DatabaseSerializer.Load(ofd.FileName);
                    Grid.ItemsSource = null;
                    _dt = null; _current = null;
                    RefreshTablesList();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Load error");
                }
            }
        }

        private void NewDatabase_Click(object sender, RoutedEventArgs e)
        {
            var confirm = MessageBox.Show(
                "Start a new empty database? All unsaved changes will be lost.",
                "New Database",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes) return;

            _db = new Database();     
            _current = null;
            _dt = null;

            Grid.ItemsSource = null;   
            _tableNames.Clear();       
        }
    }
}
