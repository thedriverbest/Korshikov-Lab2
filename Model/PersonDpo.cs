using КоршиковТПБАИ2401Лаба1.Helper;
namespace КоршиковТПБАИ2401Лаба1.Model;
public class PersonDpo : Notify {
 private int _Id=0; public int Id {get=>_Id;set=>Set(ref _Id,value);}
 private int _RoleId=0; public int RoleId {get=>_RoleId;set=>Set(ref _RoleId,value);}
 private string _RoleName=""; public string RoleName {get=>_RoleName;set=>Set(ref _RoleName,value);}
 private string _FirstName=""; public string FirstName {get=>_FirstName;set=>Set(ref _FirstName,value);}
 private string _LastName=""; public string LastName {get=>_LastName;set=>Set(ref _LastName,value);}
    private string _Birthday = DateTime.Today.ToString("dd.MM.yyyy"); public string Birthday {get=>_Birthday;set=>Set(ref _Birthday,value);}
 public PersonDpo ShallowCopy()=>new PersonDpo {Id=Id,RoleId=RoleId,RoleName=RoleName,FirstName=FirstName,LastName=LastName,Birthday=Birthday};
}