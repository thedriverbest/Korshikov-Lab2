using КоршиковТПБАИ2401Лаба1.Helper;
namespace КоршиковТПБАИ2401Лаба1.Model;
public class Role : Notify {
 private int _Id=0; public int Id {get=>_Id;set=>Set(ref _Id,value);}
 private string _NameRole=""; public string NameRole {get=>_NameRole;set=>Set(ref _NameRole,value);}
 public Role ShallowCopy()=>new Role {Id=Id,NameRole=NameRole};
}