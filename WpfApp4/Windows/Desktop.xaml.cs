using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WpfApp4.Code;
using WpfApp4.Pages;

namespace WpfApp4.Windows
{
    /// <summary>
    /// Interaction logic for Desktop.xaml
    /// </summary>
    public partial class Desktop : Window
    {
        public Desktop()
        {
            InitializeComponent();
            StaticObjects.DesktopFrame = DesktopFrame;
            StaticObjects.FioLabel = LoginInfo;

            DesktopFrame.Navigate(new AuthPage());
        }

        private void ToDesktopBtn_Click(object sender, RoutedEventArgs e)
        {
            StaticObjects.DesktopFrame.Navigate(new AuthPage());
        }

        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!StaticObjects.DesktopFrame.CanGoBack)
            {
                MessageBox.Show("Мы на главной");
            }
            else
            {
                StaticObjects.DesktopFrame.GoBack();
            }
        }
    }
}
