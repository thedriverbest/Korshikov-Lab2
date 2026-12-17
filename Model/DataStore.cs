using System;
using System.Collections.ObjectModel;
using System.IO;
using Newtonsoft.Json;

namespace КоршиковТПБАИ2401Лаба1.Model;

public class DataStore
{
    private readonly string rolePath =
        Path.Combine(AppContext.BaseDirectory, "DataModels", "RoleData.json");

    private readonly string personPath =
        Path.Combine(AppContext.BaseDirectory, "DataModels", "PersonData.json");

    public ObservableCollection<Role> Roles { get; }

    public ObservableCollection<Person> People { get; }

    public DataStore()
    {
        Roles = JsonConvert.DeserializeObject<ObservableCollection<Role>>(
            File.ReadAllText(rolePath)) ?? new();

        People = JsonConvert.DeserializeObject<ObservableCollection<Person>>(
            File.ReadAllText(personPath)) ?? new();
    }

    public void SaveRoles()
    {
        File.WriteAllText(rolePath,
            JsonConvert.SerializeObject(Roles, Formatting.Indented));
    }

    public void SavePeople()
    {
        File.WriteAllText(personPath,
            JsonConvert.SerializeObject(People, Formatting.Indented));
    }
}