using System.Globalization;
using System.Text;

namespace DVPerformance.Api.Data;

/// <summary>
/// Catálogo de ênfases (focos musculares) e níveis de experiência permitidos para cada grupo muscular.
/// </summary>
public static class FocosMusculares
{
    public sealed record OpcaoFoco(string Id, string Nome);

    // Valor interno para itens sem foco reconhecido; não faz parte das opções de cadastro.
    public const string Geral = "geral";

    public static readonly string[] NiveisExperiencia = ["Iniciante", "Intermediário", "Avançado"];

    public static IReadOnlyDictionary<string, OpcaoFoco[]> Opcoes { get; } =
        new Dictionary<string, OpcaoFoco[]>(StringComparer.OrdinalIgnoreCase)
        {
            ["Peito"] =
            [
                new("superior", "Superior / movimento inclinado"),
                new("esternocostal", "Esternocostal / movimento horizontal"),
                new("inferior", "Inferior / movimento declinado")
            ],
            ["Costas"] =
            [
                new("puxada_vertical", "Puxada vertical"),
                new("remada_horizontal", "Remada horizontal"),
                new("extensao_ombro", "Extensão de ombro / pullover")
            ],
            ["Quadríceps"] =
            [
                new("dominante_joelho", "Agachamento / pressão de pernas"),
                new("unilateral_joelho", "Unilateral / afundo, passada e búlgaro"),
                new("extensao_joelho", "Extensão de joelho")
            ],
            ["Posterior de Coxa"] =
            [
                new("extensao_quadril", "Extensão de quadril"),
                new("flexao_joelho", "Flexão de joelho")
            ],
            ["Glúteos"] =
            [
                new("extensao_quadril_alongado", "Extensão com maior flexão de quadril"),
                new("extensao_quadril_encurtado", "Extensão / ponte e coice")
            ],
            ["Ombros"] =
            [
                new("anterior", "Anterior / desenvolvimento e elevação frontal"),
                new("lateral", "Lateral / abdução de ombro"),
                new("posterior", "Posterior / abertura inversa")
            ],
            ["Trapézio"] =
            [
                new("superior", "Superior / elevação escapular"),
                new("medio", "Médio / retração escapular"),
                new("inferior", "Inferior / depressão e elevação em Y")
            ],
            ["Adutores / Abdutores"] =
            [
                new("aducao", "Adução do quadril"),
                new("abducao", "Abdução do quadril")
            ],
            ["Bíceps"] =
            [
                new("ombro_neutro", "Braço ao lado do tronco"),
                new("ombro_estendido", "Braço atrás do tronco"),
                new("ombro_fletido", "Braço à frente / apoiado"),
                new("pegada_neutra", "Pegada neutra / martelo")
            ],
            ["Tríceps"] =
            [
                new("braco_elevado", "Braço elevado / francês e testa"),
                new("braco_ao_lado", "Braço ao lado / extensão na polia"),
                new("braco_atras", "Braço atrás / coice"),
                new("empurrao_composto", "Empurrão composto / paralelas e supino fechado")
            ],
            ["Panturrilha"] =
            [
                new("joelho_estendido", "Joelho estendido"),
                new("joelho_fletido", "Joelho flexionado / sentado"),
                new("dorsiflexao", "Dorsiflexão / tibial anterior")
            ],
            ["Antebraço"] =
            [
                new("flexao_punho", "Flexão de punho"),
                new("extensao_punho", "Extensão de punho"),
                new("flexao_cotovelo_pronada", "Flexão de cotovelo / pegada pronada"),
                new("pegada", "Sustentação / pegada")
            ],
            ["Abdômen"] =
            [
                new("flexao_tronco", "Flexão do tronco"),
                new("retroversao_pelve", "Retroversão da pelve / infra"),
                new("anti_extensao", "Resistência à extensão / prancha frontal"),
                new("estabilizacao_lateral", "Estabilização lateral"),
                new("rotacao", "Rotação do tronco"),
                new("anti_rotacao", "Resistência à rotação")
            ],
            ["Lombar"] =
            [
                new("extensao_tronco", "Extensão do tronco"),
                new("estabilizacao", "Estabilização do tronco"),
                new("dobradica_quadril", "Dobradiça do quadril")
            ]
        };

    public static bool Valido(string grupo, string? foco)
    {
        var opcoes = ObterOpcoes(grupo);
        return opcoes is not null && opcoes.Any(opcao => opcao.Id == foco);
    }

    public static string Resolver(string grupo, string? foco)
    {
        return Valido(grupo, foco) ? foco! : Geral;
    }

    public static bool NivelValido(string? nivel) =>
        Normalizar(nivel) is "iniciante" or "intermediario" or "avancado";

    public static string NormalizarNivelMinimo(string? nivelInformado) =>
        Normalizar(nivelInformado) switch
        {
            "intermediario" => "Intermediário",
            "avancado" => "Avançado",
            _ => "Iniciante"
        };

    public static bool CompativelComExperiencia(
        string? experiencia,
        int? idade = null,
        string? nivelMinimoItem = null)
    {
        int limite = idade > 65 ? 1 : Normalizar(experiencia) switch
        {
            "iniciante" => 1,
            "avancado" => 3,
            _ => 2
        };

        int exigido = NormalizarNivelMinimo(nivelMinimoItem) switch
        {
            "Avançado" => 3,
            "Intermediário" => 2,
            _ => 1
        };

        return exigido <= limite;
    }

    /// <summary>
    /// Define a ordem biomecânica dentro do mesmo grupo muscular a partir do foco:
    /// 0 = Multiarticulares / Compostos base, 1 = Unilaterais / Intermediários, 2 = Isoladores / Finalizadores.
    /// </summary>
    public static int OrdemBiomecanica(string grupo, string? foco = null)
    {
        var focoResolvido = Resolver(grupo, foco);

        return Normalizar(grupo) switch
        {
            "peito" => 0,
            "costas" => focoResolvido == "extensao_ombro" ? 2 : 0,
            "quadriceps" => focoResolvido == "extensao_joelho" ? 2 : focoResolvido == "unilateral_joelho" ? 1 : 0,
            "posterior de coxa" => focoResolvido == "flexao_joelho" ? 1 : 0,
            "gluteos" => focoResolvido == "extensao_quadril_alongado" ? 1 : 0,
            "ombros" => focoResolvido == "anterior" ? 0 : 2,
            "triceps" => focoResolvido == "empurrao_composto" ? 0 : focoResolvido == "braco_atras" ? 2 : 1,
            "biceps" => focoResolvido is "ombro_neutro" or "pegada_neutra" ? 0 : 1,
            _ => 1
        };
    }

    private static OpcaoFoco[]? ObterOpcoes(string grupo)
    {
        if (Opcoes.TryGetValue(grupo, out var opcoes))
        {
            return opcoes;
        }

        var grupoNormalizado = Normalizar(grupo);
        return Opcoes.FirstOrDefault(item => Normalizar(item.Key) == grupoNormalizado).Value;
    }

    private static string Normalizar(string? texto)
    {
        var normalizado = (texto ?? string.Empty).Normalize(NormalizationForm.FormD);
        var resultado = new StringBuilder(normalizado.Length);
        foreach (var caractere in normalizado)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(caractere) != UnicodeCategory.NonSpacingMark)
            {
                resultado.Append(char.ToLowerInvariant(caractere));
            }
        }

        return resultado.ToString().Normalize(NormalizationForm.FormC).Trim();
    }
}
