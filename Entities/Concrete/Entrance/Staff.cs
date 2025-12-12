using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Core.Entities;

namespace Entities.Concrete.Entrance;

[Table("ANC_TBLSTAFF")]
public class Staff : IEntity
{
    public int Id { get; set; }

    [Column("STAFF_CODE")] public string StaffId { get; set; }

    public string FirstName { get; set; }

    public string LastName { get; set; }

    [JsonIgnore] public string Glasses { get; set; }

    [JsonIgnore] public string MobilePhone { get; set; }

    [JsonIgnore] [Column("CalismaYeri")] public string WorkPlace { get; set; }
    [JsonIgnore] public bool IsActive { get; set; }
}