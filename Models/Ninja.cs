namespace ApiNaruto.Models;

public class Ninja
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Cla { get; set; } = string.Empty;
    public string Aldeia { get; set; } = string.Empty;
    public int Idade { get; set; }
    public int NivelDePoder { get; set; }
}
