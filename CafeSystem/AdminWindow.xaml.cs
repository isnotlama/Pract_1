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
    /// Логика взаимодействия для AdminWindow.xaml
    /// </summary>
    public partial class AdminWindow : Window
    {
        private Database db = new Database();
        private MenuItem selectedItem = null;

        public AdminWindow()
        {
            InitializeComponent();
            LoadMenu();
            CategoryBox.SelectedIndex = 0;
        }

        private void LoadMenu()
        {
            var menu = db.GetMenu();
            MenuList.ItemsSource = menu;
        }

        private void MenuList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            selectedItem = MenuList.SelectedItem as MenuItem;
            if (selectedItem != null)
            {
                foreach (ComboBoxItem it in CategoryBox.Items)
                {
                    if (it.Content.ToString() == selectedItem.Category)
                    {
                        CategoryBox.SelectedItem = it;
                        break;
                    }
                }
                NameBox.Text = selectedItem.Name;
                QuantityBox.Text = selectedItem.Quantity.ToString();
                PriceBox.Text = selectedItem.Price.ToString(CultureInfo.InvariantCulture);
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var selected = CategoryBox.SelectedItem as ComboBoxItem;
                if (selected == null)
                {
                    MessageBox.Show("Оберіть категорію.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                string category = selected.Content.ToString().Trim();
                string name = NameBox.Text.Trim();
                if (string.IsNullOrEmpty(name))
                {
                    MessageBox.Show("Введіть назву.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (!int.TryParse(QuantityBox.Text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int quantity))
                {
                    MessageBox.Show("Кількість має бути цілим числом.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (!decimal.TryParse(PriceBox.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal price))
                {
                    MessageBox.Show("Ціна має бути числом (наприклад 49.50).", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (selectedItem == null)
                {
                    db.AddMenuItem(category, name, quantity, price);
                    MessageBox.Show("Позицію додано.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    db.UpdateMenuItem(selectedItem.Id, category, name, quantity, price);
                    MessageBox.Show("Позицію оновлено.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                LoadMenu();
                ClearForm();
                this.DialogResult = true; 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message, "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (selectedItem == null)
            {
                MessageBox.Show("Оберіть позицію для видалення.", "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            var res = MessageBox.Show($"Видалити позицію \"{selectedItem.Name}\"?", "Підтвердження", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (res == MessageBoxResult.Yes)
            {
                try
                {
                    db.DeleteMenuItem(selectedItem.Id);
                    LoadMenu();
                    ClearForm();
                    this.DialogResult = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка при видаленні: " + ex.Message, "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            selectedItem = null;
            MenuList.SelectedItem = null;
            CategoryBox.SelectedIndex = 0;
            NameBox.Text = "";
            QuantityBox.Text = "";
            PriceBox.Text = "";
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadMenu();
        }
    }
}
