using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Core.Entities;

namespace Entities.Concrete.Hygiene;

[Table("_ERY_MAKINE_TEMIZLIK_SORU")]
public class Question : IEntity
{
    public int Id { get; set; }

    [JsonIgnore] [Column("CALISMA_YERI")] public int WorkPlace { get; set; }

    [Column("SORU")] public string Title { get; set; }

    [Column("SORU_ID")] public int? QuestionId { get; set; }
}