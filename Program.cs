using SistemaCelular.Models;

var iphone = new Iphone("1234-5678", "iPhone 13", "IMEI123456789");
iphone.Ligar();
iphone.InstalarAplicativo("WhatsApp");


var nokia = new Nokia("8765-4321", "Nokia 3310", "IMEI987654321");
nokia.ReceberLigacao();
nokia.InstalarAplicativo("Snake");