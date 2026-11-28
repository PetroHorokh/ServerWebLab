using System.Text.Json.Serialization;

namespace BLL.Models.Actions;

public class ActorUpdateModel : ActorCreateModel
{
    [JsonIgnore]
    public Guid Id { get; set; }
}
