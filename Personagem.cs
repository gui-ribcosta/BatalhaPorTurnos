public class Personagem
{
    public string Nome { get; set; }
    public int Vida { get; set; }
    public int VidaMaxima { get; set; }
    public int DanoMinimo { get; set; }
    public int DanoMaximo { get; set; }

    public Personagem(string nome, int vida, int danoMinimo, int danoMaximo)
    {
        Nome = nome;
        Vida = vida;
        VidaMaxima = vida;
        DanoMinimo = danoMinimo;
        DanoMaximo = danoMaximo;
    }
}
