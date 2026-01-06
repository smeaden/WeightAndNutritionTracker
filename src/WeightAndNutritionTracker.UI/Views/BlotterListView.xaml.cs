using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Linq;


namespace WeightAndNutritionTracker.UI.Views;

public partial class BlotterListView : UserControl
{
    public BlotterListView()
    {
        InitializeComponent();
        this.Loaded += BlotterListView_Loaded;
    }

    private void BlotterListView_Loaded(object sender, RoutedEventArgs e)
    {
        var dataGrid = this.FindName("DaysDataGrid") as DataGrid;
        var viewModel = this.DataContext as ViewModels.BlotterListViewModel;


        if (dataGrid != null && viewModel != null && dataGrid.Items.Count > 0)
        {
            // Find the item that matches the selected date
            var selectedDateItem = viewModel.RecentDays.FirstOrDefault(d => d.Date.Date == viewModel.SelectedDate.Date);
            
            if (selectedDateItem != null)
            {
                // Get the ScrollViewer
                var scrollViewer = GetScrollViewer(dataGrid) as ScrollViewer;
                if (scrollViewer != null)
                {
                    // Scroll to bottom first
                    scrollViewer.ScrollToBottom();
                    
                    // Then scroll the selected date into view - this will bring it to the top
                    dataGrid.ScrollIntoView(selectedDateItem);
                }
            }
        }
    }

    private static DependencyObject? GetScrollViewer(DependencyObject o)
    {
        if (o is ScrollViewer)
        { 
            return o; 
        }

        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(o); i++)
        {
            var child = VisualTreeHelper.GetChild(o, i);

            var result = GetScrollViewer(child);
            if (result == null)
            {
                continue;
            }
            else
            {
                return result;
            }
        }

        return null;
    }
}