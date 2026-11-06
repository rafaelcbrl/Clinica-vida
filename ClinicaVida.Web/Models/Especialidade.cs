namespace ClinicaVida.Web.Models;

/// <summary>
/// Representa uma área de atendimento oferecida pela Clínica Vida+.
/// </summary>
public class Especialidade
{
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;

    public string Descricao { get; set; } = string.Empty;
}
