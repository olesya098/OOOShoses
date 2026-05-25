using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace OOOShoses.Codes
{
    public class ImageConverter : IValueConverter
    {
        string dirName = AppDomain.CurrentDomain.BaseDirectory + "Resourсes\\";
        DirectoryInfo directory;
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            directory = new DirectoryInfo(dirName);
            if (string.IsNullOrEmpty((string)value))
                return $"{dirName}/picture.png";
            else
                return $"{dirName}/{(string)value}";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
