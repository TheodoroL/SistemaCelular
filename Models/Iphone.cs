namespace SistemaCelular.Models;


public class Iphone : Smartphone
{
    public Iphone(string numero, string modelo, string imei) : base(numero, modelo, imei)
    {
    }

    public override void InstalarAplicativo(string nome)
    {
        Console.WriteLine($"Instalando {nome} via App Store...");
    }
}