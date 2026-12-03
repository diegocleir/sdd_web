using System.ComponentModel.DataAnnotations;

namespace MiniCfp.Web.Models;

public class CreateTalkRequest
{
    [Required(ErrorMessage = "Informe o título da palestra.")]
    [MaxLength(160, ErrorMessage = "O título deve ter no máximo 160 caracteres.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o nome do palestrante.")]
    [MaxLength(120, ErrorMessage = "O nome do palestrante deve ter no máximo 120 caracteres.")]
    public string SpeakerName { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Selecione um evento.")]
    public int EventId { get; set; }
}
