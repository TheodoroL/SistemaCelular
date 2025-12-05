namespace SistemaCelular.Models;

public class Nokia : Smartphone
{
    public Nokia(string numero, string modelo, string imei) : base(numero, modelo, imei)
    {
    }

    public override void InstalarAplicativo(string nome)
    {
        Console.WriteLine($"Instalando {nome} via Nokia Store...");
    }
}