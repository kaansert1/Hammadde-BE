using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;

namespace Entities.Concrete.Entrance;

[Table("ANC_TBLMACHINE")]
public class Machine : IEntity
{
    public int Id { get; set; }

    [Column("MACHINE_CODE")] public string MachineId { get; set; }

    [Column("DESCRIPTION1")] public string Name { get; set; }

    [Column("DESCRIPTION2")] public string Type { get; set; }

    public string ProductionArea { get; set; }

    public string Code { get; set; }
}