using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Core.Entities;

namespace Entities.Concrete.Hygiene;

[Table("_ERY_MAKINE_TEMIZLIK")]
public class Answer : IEntity
{
    public int Id { get; set; }

    [JsonIgnore] public int Query { get; set; }

    [Column("STAFF")] public int StaffId { get; set; }

    [Column("MACHINE")] public int MachineId { get; set; }

    [Column("CLEAR")] public int IsClear { get; set; }

    [JsonIgnore] [Column("OPENTIME")] public DateTime CreatedAt { get; set; }

    [Column("QUESTION")] public int? QuestionId { get; set; }

    [JsonIgnore] public string Desc { get; set; }
}