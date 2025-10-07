using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using MiniTdb.Core;


namespace MiniTdb.Desktop
{
    public partial class AddColumnWindow : Window
    {
        public string? ColumnName { get; private set; }
        public DataType SelectedType { get; private set; } = DataType.String;
        public int? MaxLength { get; private set; }
        public IList<string>? EnumValues { get; private set; }


        public AddColumnWindow()
        {
            InitializeComponent();
            TypeBox.ItemsSource = Enum.GetValues(typeof(DataType));
            TypeBox.SelectedItem = DataType.String; TypeBox.SelectionChanged += TypeBox_SelectionChanged;
        }


        private void TypeBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var t = (DataType)TypeBox.SelectedItem!;
            LenPanel.Visibility = (t == DataType.Char || t == DataType.String) ? Visibility.Visible : Visibility.Collapsed;
            EnumPanel.Visibility = (t == DataType.Enum) ? Visibility.Visible : Visibility.Collapsed;
        }


        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            ColumnName = NameBox.Text?.Trim();
            if (string.IsNullOrWhiteSpace(ColumnName)) return;


            SelectedType = (DataType)TypeBox.SelectedItem!;


            MaxLength = null;
            if (LenPanel.Visibility == Visibility.Visible && !string.IsNullOrWhiteSpace(LenBox.Text))
            {
                if (int.TryParse(LenBox.Text.Trim(), out var len) && len > 0) MaxLength = len; else MaxLength = null;
            }


            EnumValues = null;
            if (EnumPanel.Visibility == Visibility.Visible)
            {
                var raw = (EnumBox.Text ?? string.Empty)
                .Replace("\r", string.Empty)
                .Split(new[] { '\n', ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .Where(s => s.Length > 0)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
                if (raw.Count == 0) return; // потрібен хоча б один варіант
                EnumValues = raw;
            }


            DialogResult = true;
        }
    }
}