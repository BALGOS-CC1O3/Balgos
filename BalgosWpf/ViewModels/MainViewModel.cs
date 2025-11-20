using BalgosWpf.Commands;
using Domain.Commands;
using Domain.Models;
using Domain.Queries;
using BalgosWpf.Stores;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace BalgosWpf.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly DataItemStore _dataItemStore;
        private readonly ICommandBase<(string, string)> _createCommand;
        private readonly ICommandBase<(int, string, string)> _updateCommand;
        private readonly ICommandBase<int> _deleteCommand;
        private readonly IQueryBase<IEnumerable<DataItem>> _getAllQuery;

        private string _name = string.Empty;
        private string _description = string.Empty;
        private DataItem? _selectedDataItem;

        public MainViewModel(
            DataItemStore dataItemStore,
            ICommandBase<(string, string)> createCommand,
            ICommandBase<(int, string, string)> updateCommand,
            ICommandBase<int> deleteCommand,
            IQueryBase<IEnumerable<DataItem>> getAllQuery)
        {
            _dataItemStore = dataItemStore;
            _createCommand = createCommand;
            _updateCommand = updateCommand;
            _deleteCommand = deleteCommand;
            _getAllQuery = getAllQuery;

            _dataItemStore.DataItemsChanged += OnDataItemsChanged;

            AddCommand = new AsyncRelayCommand(async _ => await AddDataItem());
            UpdateCommand = new AsyncRelayCommand(async _ => await UpdateDataItem(), _ => SelectedDataItem != null);
            DeleteCommand = new AsyncRelayCommand(async _ => await DeleteDataItem(), _ => SelectedDataItem != null);
            LoadCommand = new AsyncRelayCommand(async _ => await LoadDataItems());
        }

        public ObservableCollection<DataItem> DataItems { get; } = new();

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }

        public DataItem? SelectedDataItem
        {
            get => _selectedDataItem;
            set
            {
                if (SetProperty(ref _selectedDataItem, value) && value != null)
                {
                    Name = value.Name;
                    Description = value.Description;
                }
            }
        }

        public ICommand AddCommand { get; }
        public ICommand UpdateCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand LoadCommand { get; }

        private async Task AddDataItem()
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                MessageBox.Show("Please enter a name.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                await _createCommand.Execute((Name, Description));
                await LoadDataItems();
                ClearForm();
                MessageBox.Show("Data item added successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding data item: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task UpdateDataItem()
        {
            if (SelectedDataItem == null || string.IsNullOrWhiteSpace(Name))
            {
                MessageBox.Show("Please select an item and enter a name.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                await _updateCommand.Execute((SelectedDataItem.Id, Name, Description));
                await LoadDataItems();
                ClearForm();
                MessageBox.Show("Data item updated successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating data item: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task DeleteDataItem()
        {
            if (SelectedDataItem == null)
            {
                MessageBox.Show("Please select an item to delete.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Are you sure you want to delete '{SelectedDataItem.Name}'?",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    await _deleteCommand.Execute(SelectedDataItem.Id);
                    await LoadDataItems();
                    ClearForm();
                    MessageBox.Show("Data item deleted successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting data item: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async Task LoadDataItems()
        {
            try
            {
                var items = await _getAllQuery.Execute();
                _dataItemStore.LoadDataItems(items);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data items: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClearForm()
        {
            Name = string.Empty;
            Description = string.Empty;
            SelectedDataItem = null;
        }

        private void OnDataItemsChanged()
        {
            DataItems.Clear();
            foreach (var item in _dataItemStore.DataItems)
            {
                DataItems.Add(item);
            }
        }
    }
}
