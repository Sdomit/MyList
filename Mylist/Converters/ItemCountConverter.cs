using System;
using System.Globalization;
using System.Windows.Data;

namespace MyList.Converters;

public sealed class ItemCountConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => value is int n ? (n == 1 ? "1 item" : $"{n} items") : string.Empty;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => System.Windows.Data.Binding.DoNothing;
}
