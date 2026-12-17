using System;
using System.Globalization;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using КоршиковТПБАИ2401Лаба1.Model;

namespace КоршиковТПБАИ2401Лаба1.View;

public partial class WindowNewEmployee : Window
{
    public WindowNewEmployee(IEnumerable<Role> roles)
    {
        InitializeComponent();
        CbRole.ItemsSource = roles;
    }

    void BirthdayFocus(
        object sender, KeyboardFocusChangedEventArgs e)
    {
        if (DataContext is PersonDpo p)
        {
            if (DateTime.TryParseExact(
                p.Birthday,
                "dd.MM.yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime date))
            {
                DpBirthday.SelectedDate = date;
            }

            TbBirthday.Visibility = Visibility.Collapsed;
            DpBirthday.Visibility = Visibility.Visible;
            DpBirthday.Focus();
            DpBirthday.IsDropDownOpen = true;
        }
    }

    void BirthdayChanged(
        object sender, SelectionChangedEventArgs e)
    {
        if (DataContext is PersonDpo p &&
            DpBirthday.SelectedDate.HasValue)
        {
            p.Birthday = DpBirthday.SelectedDate.Value
                .ToString("dd.MM.yyyy");
        }
    }

    void BirthdayClosed(object sender, RoutedEventArgs e)
    {
        CbRole.Focus();
        DpBirthday.Visibility = Visibility.Collapsed;
        TbBirthday.Visibility = Visibility.Visible;
    }

    void Save(object sender, RoutedEventArgs e)
    {
        var p = (PersonDpo)DataContext;

        if (string.IsNullOrWhiteSpace(p.FirstName) ||
            string.IsNullOrWhiteSpace(p.LastName) ||
            CbRole.SelectedItem == null ||
            !DateTime.TryParseExact(
                p.Birthday,
                "dd.MM.yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out _))
        {
            MessageBox.Show("Заполните все поля");
            return;
        }

        DialogResult = true;
    }
}