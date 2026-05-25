using OOOShoses.Data;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace OOOShoses.Codes
{
    public class PickupPointConverter : IValueConverter
    {
        ShoesDbContex db = new ShoesDbContex();
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return db.PickupPoints.Find((int)value).Address.Trim(); 
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
