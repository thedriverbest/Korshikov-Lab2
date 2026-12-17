using System.Windows;
using System.Windows.Input;
using System.Collections.ObjectModel;
using System.Linq;
using КоршиковТПБАИ2401Лаба1.Model;
using КоршиковТПБАИ2401Лаба1.Helper;
using КоршиковТПБАИ2401Лаба1.View;

namespace КоршиковТПБАИ2401Лаба1.ViewModel;

public class PersonViewModel : Notify
{
    readonly DataStore data;

    public ObservableCollection<Person> ListPerson => data.People;

    public ObservableCollection<PersonDpo> ListPersonDpo { get; } = new();

    PersonDpo selected;

    public PersonDpo SelectedPersonDpo
    {
        get => selected;
        set
        {
            Set(ref selected, value);
            CommandManager.InvalidateRequerySuggested();
        }
    }

    public RelayCommand AddPerson { get; }
    public RelayCommand EditPerson { get; }
    public RelayCommand DeletePerson { get; }

    public int MaxId() =>
        ListPerson.Select(x => x.Id).DefaultIfEmpty(0).Max();

    public PersonViewModel(DataStore data)
    {
        this.data = data;

        foreach (var p in ListPerson)
        {
            ListPersonDpo.Add(new()
            {
                Id = p.Id,
                RoleId = p.RoleId,
                RoleName = data.Roles.ToList()
                    .Find(new FindRole(p.RoleId).RolePredicate)?.NameRole ?? "",
                FirstName = p.FirstName,
                LastName = p.LastName,
                Birthday = p.Birthday
            });
        }

        AddPerson = new(() =>
        {
            var p = new PersonDpo
            {
                Id = MaxId() + 1,
                RoleId = data.Roles.First().Id
            };

            if (Edit(p, "Новый сотрудник"))
            {
                var model = new Person { Id = p.Id };

                Copy(p, model);
                ListPerson.Add(model);
                ListPersonDpo.Add(p);
                SelectedPersonDpo = p;

                data.SavePeople();
            }
        }, () => data.Roles.Count > 0);

        EditPerson = new(() =>
        {
            var old = SelectedPersonDpo;
            var p = old.ShallowCopy();

            if (Edit(p, "Редактирование сотрудника"))
            {
                Copy(p, ListPerson.ToList()
                    .Find(new FindPerson(p.Id).PersonPredicate));

                var i = ListPersonDpo.IndexOf(old);
                ListPersonDpo[i] = p;
                SelectedPersonDpo = p;

                data.SavePeople();
            }
        }, () => SelectedPersonDpo != null);

        DeletePerson = new(() =>
        {
            var p = SelectedPersonDpo;

            if (MessageBox.Show(
                "Удалить сотрудника?",
                "Предупреждение",
                MessageBoxButton.OKCancel) == MessageBoxResult.OK)
            {
                ListPerson.Remove(ListPerson.ToList()
                    .Find(new FindPerson(p.Id).PersonPredicate));

                ListPersonDpo.Remove(p);

                data.SavePeople();
            }
        }, () => SelectedPersonDpo != null);
    }

    bool Edit(PersonDpo p, string title)
    {
        var win = new WindowNewEmployee(data.Roles)
        {
            DataContext = p,
            Title = title
        };

        if (win.ShowDialog() != true)
            return false;

        p.RoleName = data.Roles.First(r => r.Id == p.RoleId).NameRole;

        return true;
    }

    void Copy(PersonDpo p, Person m)
    {
        m.RoleId = p.RoleId;
        m.FirstName = p.FirstName;
        m.LastName = p.LastName;
        m.Birthday = p.Birthday;
    }
}