using System.Windows; using System.Windows.Input; using System.Collections.ObjectModel; using КоршиковТПБАИ2401Лаба1.Model; using КоршиковТПБАИ2401Лаба1.Helper; using КоршиковТПБАИ2401Лаба1.View; namespace КоршиковТПБАИ2401Лаба1.ViewModel;
public class MainWindowViewModel {
 readonly DataStore data=new();
 public RelayCommand OpenEmployee {get;} public RelayCommand OpenRole {get;} public RelayCommand ExitApp {get;}
 public MainWindowViewModel(){OpenEmployee=new(()=>new WindowEmployee(new PersonViewModel(data)).ShowDialog()); OpenRole=new(()=>new WindowRole(new RoleViewModel(data)).ShowDialog()); ExitApp=new(()=>Application.Current.Shutdown());}
}