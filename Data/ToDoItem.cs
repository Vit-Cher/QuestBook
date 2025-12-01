using SQLite;
using System.Collections.ObjectModel;
using System.ComponentModel;


namespace QuestBook.Data
{
    public class TodoItem : INotifyPropertyChanged
    {

            private bool _isMain;
            private string _imagePath;


            [PrimaryKey, AutoIncrement]
            public int Id { get; set; }
            public string Title { get; set; }
            public bool IsComplete { get; set; }
            public bool IsMain
            {
                get => _isMain;
                set
                    {
                        if (_isMain != value)
                        {
                        _isMain = value;
                        UpdateImagePath();
                        OnPropertyChanged(nameof(IsMain));
                        OnPropertyChanged(nameof(ImagePath));
                    }
                }
            }

            public string ImagePath
            {
                get => _imagePath;
                set
                {
                    if (_imagePath != value)
                    {
                        _imagePath = value;
                        OnPropertyChanged(nameof(ImagePath));
                    }
                }
            }

        public TodoItem()
        {
            UpdateImagePath();
        }

        private void UpdateImagePath()
        {
            ImagePath = _isMain ? "fullcircle.png" : "spacecircle.png";
        }

        public event PropertyChangedEventHandler PropertyChanged;

            protected virtual void OnPropertyChanged(string propertyName)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }

    }
}
