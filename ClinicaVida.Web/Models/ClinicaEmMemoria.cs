namespace ClinicaVida.Web.Models;

/// <summary>
/// Dados de demonstração da clínica, mantidos em memória durante a execução.
/// </summary>
public static class ClinicaEmMemoria
{
    public static IReadOnlyList<Especialidade> Especialidades { get; } = new List<Especialidade>
    {
        new()
        {
            Id = 1,
            Nome = "Cardiologia",
            Descricao = "Atendimento relacionado à saúde do coração e do sistema cardiovascular."
        },
        new()
        {
            Id = 2,
            Nome = "Pediatria",
            Descricao = "Atendimento médico voltado para crianças e adolescentes."
        },
        new()
        {
            Id = 3,
            Nome = "Dermatologia",
            Descricao = "Cuidados e tratamentos relacionados à pele, cabelos e unhas."
        },
        new()
        {
            Id = 4,
            Nome = "Ortopedia",
            Descricao = "Atendimento relacionado aos ossos, músculos e articulações."
        }
    };

    public static IReadOnlyList<Medico> Medicos { get; } = new List<Medico>
    {
        new()
        {
            Id = 1,
            Nome = "Ana Prado",
            CRM = "CRM-SP 112233",
            EspecialidadeId = 1,
            Especialidade = Especialidades[0]
        },
        new()
        {
            Id = 2,
            Nome = "Bruno Lima",
            CRM = "CRM-SP 445566",
            EspecialidadeId = 2,
            Especialidade = Especialidades[1]
        },
        new()
        {
            Id = 3,
            Nome = "Carla Reis",
            CRM = "CRM-SP 778899",
            EspecialidadeId = 3,
            Especialidade = Especialidades[2]
        },
        new()
        {
            Id = 4,
            Nome = "Daniel Costa",
            CRM = "CRM-SP 113355",
            EspecialidadeId = 4,
            Especialidade = Especialidades[3]
        },
        new()
        {
            Id = 5,
            Nome = "Eduardo Martins",
            CRM = "CRM-SP 224466",
            EspecialidadeId = 1,
            Especialidade = Especialidades[0]
        },
        new()
        {
            Id = 6,
            Nome = "Fernanda Alves",
            CRM = "CRM-SP 335577",
            EspecialidadeId = 2,
            Especialidade = Especialidades[1]
        }
    };
}
