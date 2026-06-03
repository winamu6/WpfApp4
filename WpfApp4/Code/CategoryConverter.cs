using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace WpfApp4.Code
{
    internal class CategoryConverter : IValueConverter
    {
        DbContext db = new DbContext();
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return db.Category.Find((int) value).Mame.Trim();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
