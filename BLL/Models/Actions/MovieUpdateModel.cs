using System.Text.Json.Serialization;

namespace BLL.Models.Actions;

public class MovieUpdateModel : MovieCreateModel
{
    [JsonIgnore]
    public Guid Id { get; set; }
}
