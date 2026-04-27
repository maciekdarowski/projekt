using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace app
{
    public partial class MainWindow : Window
    {
        private List<Expense> expenses = new List<Expense>();
        private decimal budget = 0;

        public MainWindow()
        {
            InitializeComponent();
            Refresh();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (decimal.TryParse(AmountBox.Text, out decimal amount) && DatePicker.SelectedDate != null)
            {
                decimal currentSum = expenses.Sum(x => x.Amount);

                if (budget > 0 && currentSum + amount > budget)
                {
                    MessageBox.Show("Twój budżet został przekroczony. Nie można dodać wydatku.");
                    return;
                }

                expenses.Add(new Expense
                {
                    Name = NameBox.Text,
                    Amount = amount,
                    Date = DatePicker.SelectedDate.Value
                });

                Refresh();
            }
            else
            {
                MessageBox.Show("Błędne dane");
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (Grid.SelectedItem is Expense selected)
            {
                expenses.Remove(selected);
                Refresh();
            }
        }

        private void SetBudget_Click(object sender, RoutedEventArgs e)
        {
            if (decimal.TryParse(BudgetBox.Text, out decimal b))
            {
                budget = b;
                Refresh();
            }
        }

        private void Filter_Changed(object sender, TextChangedEventArgs e)
        {
            Refresh();
        }

        private void Refresh()
        {
            string filter = FilterBox.Text?.ToLower();

            var filtered = expenses.Where(x =>
                string.IsNullOrEmpty(filter) || x.Name.ToLower().Contains(filter)
            ).ToList();

            Grid.ItemsSource = null;
            Grid.ItemsSource = filtered;

            decimal sum = filtered.Sum(x => x.Amount);

            BudgetInfo.Text = $"Suma: {sum} / Budżet: {budget}";
        }
    }
}
