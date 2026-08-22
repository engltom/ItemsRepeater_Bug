using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace ItemsRepeaterBug
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            MoveTestRepeater.ElementPrepared += (s, e) => SetMoveInfo();
            RemoveAndAddTestRepeater.ElementPrepared += (s, e) => SetRemoveAndAddInfo();
        }

        public void SetMoveInfo()
        {
            String txt = MoveTestRepeater.TryGetElement(0) is TextBlock tb0 ? tb0.Text : "{null}";
            MoveItem0Index.Text = $"Text at index {0}: {txt}";
            txt = MoveTestRepeater.TryGetElement(1) is TextBlock tb1 ? tb1.Text : "{null}";
            MoveItem1Index.Text = $"Text at index {1}: {txt}";
        }

        public void SetRemoveAndAddInfo()
        {
            String txt = RemoveAndAddTestRepeater.TryGetElement(0) is TextBlock tb0 ? tb0.Text : "{null}";
            RemoveAndAddItem0Index.Text = $"Text at index {0}: {txt}";
            txt = RemoveAndAddTestRepeater.TryGetElement(1) is TextBlock tb1 ? tb1.Text : "{null}";
            RemoveAndAddItem1Index.Text = $"Text at index {1}: {txt}";
        }

        public ObservableCollection<string> TestStringMove { get; } = ["Item 0", "Item 1"];
        public ObservableCollection<string> TestStringRemoveAndAdd { get; } = ["Item 0", "Item 1"];

        private void Swap_Click(object sender, RoutedEventArgs e)
        {
            string moveTxt = TestStringRemoveAndAdd[0];
            TestStringMove.Move(0, 1);
            TestStringRemoveAndAdd.RemoveAt(0);
            TestStringRemoveAndAdd.Insert(1, moveTxt);
        }

        private void Update_Click(object sender, RoutedEventArgs e)
        {
            SetMoveInfo();
            SetRemoveAndAddInfo();
        }
    }
}
