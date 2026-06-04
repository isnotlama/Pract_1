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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CafeSystem
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Database db = new Database();

        public MainWindow()
        {
            InitializeComponent();
            ConfigureTemplates();
            LoadMenu();
        }

        private void ConfigureTemplates()
        {
            var templateXaml =
@"<DataTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'>
    <Border Padding='8' Margin='4' Background='White' CornerRadius='6' BorderBrush='#EEE' BorderThickness='1'>
        <Grid>
            <Grid.ColumnDefinitions>
                <ColumnDefinition Width='*'/>
                <ColumnDefinition Width='Auto'/>
            </Grid.ColumnDefinitions>
            <StackPanel Orientation='Vertical'>
                <TextBlock Text='{Binding Name}' FontSize='16' FontWeight='Bold' Foreground='#222'/>
                <TextBlock FontSize='13' Foreground='Gray'>
                    <Run Text='Категорія: '/>
                    <Run Text='{Binding Category}'/>
                    <Run Text='  •  '/>
                    <Run Text='Залишок: '/>
                    <Run Text='{Binding Quantity}'/>
                </TextBlock>
            </StackPanel>
            <StackPanel Grid.Column='1' HorizontalAlignment='Right' VerticalAlignment='Center'>
                <TextBlock Text='{Binding Price}' FontSize='16' FontWeight='Bold' Foreground='DarkGreen' HorizontalAlignment='Right'/>
                <TextBlock Text='грн' FontSize='12' Foreground='DarkGreen' HorizontalAlignment='Right'/>
                <StackPanel Orientation='Horizontal' Margin='0,6,0,0'>
                    <Button Content='Замовити' Width='85' Height='30' Margin='4,0' IsEnabled='{Binding Available}'/>
                </StackPanel>
            </StackPanel>
        </Grid>
    </Border>
</DataTemplate>";
            var template = (DataTemplate)System.Windows.Markup.XamlReader.Parse(templateXaml);

            DrinksList.ItemTemplate = template;
            FoodList.ItemTemplate = template;
            DessertsList.ItemTemplate = template;

            DrinksList.AddHandler(Button.ClickEvent, new RoutedEventHandler(Order_Click));
            FoodList.AddHandler(Button.ClickEvent, new RoutedEventHandler(Order_Click));
            DessertsList.AddHandler(Button.ClickEvent, new RoutedEventHandler(Order_Click));
        }

        public void LoadMenu()
        {
            var menu = db.GetMenu();
            DrinksList.ItemsSource = menu.Where(m => m.Category == "Напій").ToList();
            FoodList.ItemsSource = menu.Where(m => m.Category == "Страва").ToList();
            DessertsList.ItemsSource = menu.Where(m => m.Category == "Десерт").ToList();
        }

        private void Admin_Click(object sender, RoutedEventArgs e)
        {
            var wnd = new AdminWindow();
            wnd.Owner = this;
            bool? res = wnd.ShowDialog();
            if (res == true)
            {
                LoadMenu();
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadMenu();
        }

        private void Order_Click(object sender, RoutedEventArgs e)
        {
            if (e.OriginalSource is Button btn && btn.DataContext is MenuItem mi)
            {
                var dlg = new OrderWindow(mi);
                dlg.Owner = this;
                bool? ok = dlg.ShowDialog();
                if (ok == true)
                {
                    int qty = dlg.OrderQuantity;
                    if (qty <= 0) return;

                    var dict = new Dictionary<int, int> { { mi.Id, qty } };
                    try
                    {
                        db.CreateOrder(dict);
                        MessageBox.Show($"Замовлення оформлено: {mi.Name} x{qty}", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadMenu();
                    }
                    catch (System.Exception ex)
                    {
                        MessageBox.Show("Не вдалося оформити замовлення: " + ex.Message, "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }
    }
}
