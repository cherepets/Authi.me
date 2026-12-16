using Authi.App.Logic.ViewModels;
using Microsoft.UI.Xaml.Data;
using System;

namespace Authi.App.WinUI.Converters
{
    public partial class SyncStatusToIconConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            var status = (SyncStatus)value;
            return status switch
            {
                SyncStatus.NotSynced => "\uEC9C",
                SyncStatus.Syncing => "\uE895",
                SyncStatus.Synced => "\uE753",
                SyncStatus.Error => "\uEA6A",
                _ => string.Empty
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }
}
