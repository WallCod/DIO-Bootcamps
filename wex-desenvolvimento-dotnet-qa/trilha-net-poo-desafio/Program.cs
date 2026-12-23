using System.Text;
using DesafioPOO.Models;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("Smartphone Nokia:");
Smartphone nokia = new Nokia(numero: "11999990001", modelo: "Nokia G60 5G", imei: "111111111111111", memoria: 128);
nokia.Ligar();
nokia.ReceberLigacao();
nokia.InstalarAplicativo("WhatsApp");

Console.WriteLine();

Console.WriteLine("Smartphone iPhone:");
Smartphone iphone = new Iphone(numero: "11988880002", modelo: "iPhone 15 Pro", imei: "222222222222222", memoria: 256);
iphone.Ligar();
iphone.ReceberLigacao();
iphone.InstalarAplicativo("Telegram");
