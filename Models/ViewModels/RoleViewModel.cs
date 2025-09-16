using dotnet_store.Models;

namespace dotnet_store.Models.ViewModels;

public class RoleViewModel
{
    public IList<AppRole> Roles { get; set; } = new List<AppRole>();
    public AppRole NewRole { get; set; } = new AppRole();
    public Dictionary<int, int> UserCounts { get; set; } = new Dictionary<int, int>();
}
