using System;
using System.Collections.Generic;
using System.Globalization;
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

namespace CafeSystem
{
    /// <summary>
    /// Логика взаимодействия для OrderWindow.xaml
    /// </summary>
    public partial class OrderWindow : Window
    {
        public int OrderQuantity { get; private set; } = 0;
        private MenuItem item;

        public OrderWindow(MenuItem mi)
        {
            InitializeComponent();
            item = mi;
            TitleText.Text = $"{mi.Name} (доступно: {mi.Quantity})";
            QtyBox.Text = "1";
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(QtyBox.Text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int qty))
            {
                MessageBox.Show("Кількість має бути цілим числом.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (qty <= 0)
            {
                MessageBox.Show("Кількість має бути більше нуля.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (qty > item.Quantity)
            {
                MessageBox.Show($"Недостатньо товару. Доступно: {item.Quantity}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            OrderQuantity = qty;
            this.DialogResult = true;
            this.Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
