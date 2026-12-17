using System.Windows;
using System.Windows.Input;
using System.Collections.ObjectModel;
using System.Linq;
using КоршиковТПБАИ2401Лаба1.Model;
using КоршиковТПБАИ2401Лаба1.Helper;
using КоршиковТПБАИ2401Лаба1.View;

namespace КоршиковТПБАИ2401Лаба1.ViewModel;

public class RoleViewModel : Notify
{
    readonly DataStore data;

    public ObservableCollection<Role> ListRole => data.Roles;

    Role selected;

    public Role SelectedRole
    {
        get => selected;
        set
        {
            Set(ref selected, value);
            CommandManager.InvalidateRequerySuggested();
        }
    }

    public RelayCommand AddRole { get; }
    public RelayCommand EditRole { get; }
    public RelayCommand DeleteRole { get; }

    public int MaxId() =>
        ListRole.Select(x => x.Id).DefaultIfEmpty(0).Max();

    public RoleViewModel(DataStore data)
    {
        this.data = data;

        AddRole = new(() =>
        {
            var r = new Role { Id = MaxId() + 1 };

            if (Edit(r, "Новая должность"))
            {
                ListRole.Add(r);
                SelectedRole = r;
                data.SaveRoles();
            }
        });

        EditRole = new(() =>
        {
            var r = SelectedRole.ShallowCopy();

            if (Edit(r, "Редактирование должности"))
            {
                SelectedRole.NameRole = r.NameRole;
                data.SaveRoles();
            }
        }, () => SelectedRole != null);

        DeleteRole = new(() =>
        {
            if (data.People.Any(p => p.RoleId == SelectedRole.Id))
            {
                MessageBox.Show("Должность используется сотрудниками.");
                return;
            }

            if (MessageBox.Show(
                "Удалить должность?",
                "Предупреждение",
                MessageBoxButton.OKCancel) == MessageBoxResult.OK)
            {
                ListRole.Remove(SelectedRole);
                data.SaveRoles();
            }
        }, () => SelectedRole != null);
    }

    bool Edit(Role r, string title) =>
        new WindowNewRole
        {
            DataContext = r,
            Title = title
        }.ShowDialog() == true;
}