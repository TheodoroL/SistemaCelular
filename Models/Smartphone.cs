namespace SistemaCelular.Models;

public abstract class Smartphone
{
    public string Numero { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public string IMEI { get; set; } = string.Empty;

    public Smartphone(string numero, string modelo, string imei)
    {
        Numero = numero;
        Modelo = modelo;
        IMEI = imei;
    }

    public void Ligar()
    {
        Console.WriteLine("Ligando...");
    }
    public void ReceberLigacao()
    {
        Console.WriteLine("Recebendo ligação...");
    }
    public abstract void InstalarAplicativo(string nome);
}