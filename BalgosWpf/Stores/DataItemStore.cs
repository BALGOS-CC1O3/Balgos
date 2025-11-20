using Domain.Models;
using System.Collections.ObjectModel;

namespace BalgosWpf.Stores
{
    public class DataItemStore
    {
        private readonly ObservableCollection<DataItem> _dataItems = new();

        public IEnumerable<DataItem> DataItems => _dataItems;

        public event Action? DataItemsChanged;

        public void AddDataItem(DataItem dataItem)
        {
            _dataItems.Add(dataItem);
            DataItemsChanged?.Invoke();
        }

        public void UpdateDataItem(DataItem dataItem)
        {
            var existing = _dataItems.FirstOrDefault(d => d.Id == dataItem.Id);
            if (existing != null)
            {
                var index = _dataItems.IndexOf(existing);
                _dataItems[index] = dataItem;
                DataItemsChanged?.Invoke();
            }
        }

        public void DeleteDataItem(int id)
        {
            var dataItem = _dataItems.FirstOrDefault(d => d.Id == id);
            if (dataItem != null)
            {
                _dataItems.Remove(dataItem);
                DataItemsChanged?.Invoke();
            }
        }

        public void LoadDataItems(IEnumerable<DataItem> dataItems)
        {
            _dataItems.Clear();
            foreach (var item in dataItems)
            {
                _dataItems.Add(item);
            }
            DataItemsChanged?.Invoke();
        }
    }
}
