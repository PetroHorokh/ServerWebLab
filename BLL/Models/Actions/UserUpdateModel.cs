using System.Text.Json.Serialization;

namespace BLL.Models.Actions;

public class UserUpdateModel : UserModelBase
{
    [JsonIgnore]
    public Guid Id { get; set; }
}
