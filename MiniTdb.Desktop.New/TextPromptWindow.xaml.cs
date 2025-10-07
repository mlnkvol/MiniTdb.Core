using System.Windows;

namespace MiniTdb.Desktop
{
    public partial class TextPromptWindow : Window
    {
        public string? ResultText { get; private set; }
        public TextPromptWindow(string prompt)
        {
            InitializeComponent();
            Prompt.Text = prompt;
            Input.Focus();
        }
        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            ResultText = Input.Text?.Trim();
            if (string.IsNullOrWhiteSpace(ResultText)) return;
            DialogResult = true;
        }
    }
}
