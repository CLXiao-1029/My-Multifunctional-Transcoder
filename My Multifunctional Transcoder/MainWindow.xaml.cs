using System.Collections.Specialized;
using System.Windows;
using System.Windows.Controls;

namespace My_Multifunctional_Transcoder
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = App.MainViewModel;

            AllowDrop = true;
            DragEnter += (s, e) =>
            {
                if (e.Data.GetDataPresent(DataFormats.FileDrop))
                    e.Effects = DragDropEffects.Copy;
            };
            Drop += OnDrop;

            App.MainViewModel.LogEntries.CollectionChanged += (_, _) =>
            {
                if (LogListBox.Items.Count > 0)
                {
                    // Defer scroll to after layout pass to avoid ItemsControl sync errors
                    Dispatcher.BeginInvoke(() =>
                    {
                        if (LogListBox.Items.Count > 0)
                        {
                            var lastItem = LogListBox.Items[^1];
                            LogListBox.ScrollIntoView(lastItem);
                        }
                    }, System.Windows.Threading.DispatcherPriority.Loaded);
                }
            };
        }

        private void OnDrop(object sender, DragEventArgs e)
        {
            if (e.Data.GetData(DataFormats.FileDrop) is string[] files)
            {
                foreach (var file in files)
                {
                    App.MainViewModel.AddFile(file);
                }
            }
        }
    }
}
