using Authi.App.Logic.ViewModels;
using Microsoft.Maui.Controls;
using System;
using System.Globalization;

namespace Authi.App.Maui.Converters
{
    public class SyncStatusToIconConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            var status = (SyncStatus?)value;
            return status switch
            {
                SyncStatus.NotSynced => "\uE2C1",
                SyncStatus.Syncing => "\uE627",
                SyncStatus.Synced => "\uE2BD",
                SyncStatus.Error => "\uE629",
                _ => string.Empty
            };
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
