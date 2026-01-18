


using RabbitMQ.Client;
using System.Text;

//BAĞLANTI OLUŞTURMA

ConnectionFactory factory = new ConnectionFactory();
factory.Uri = new Uri("amqps://krhetdfy:TekZUcsOZGS0-RdCUh9kwGHSwLLGyoCJ@beaver.rmq.cloudamqp.com/krhetdfy");


//BAĞLANTIYI AKTİFLEŞTİRME VE KANAL AÇMA

using IConnection connection = factory.CreateConnection();
using IModel channel = connection.CreateModel();

#region Basit Düzeyde RabbitMQ Kullanımı
////QUEUE OLUŞTURMA

//channel.QueueDeclare(queue: "example-queue", exclusive: false, durable: true);

////QUEUE'YA MESAJ GÖNDERME
////RABBITMQ KUYRUĞA ATACAĞI MESAJLARI BYTE OLARAK KABUL ETMEKTEDİR

//IBasicProperties properties = channel.CreateBasicProperties();
//properties.Persistent = true;

//for (int i = 0; i < 100; i++)
//{
//    Thread.Sleep(200);
//    byte[] message = Encoding.UTF8.GetBytes("EDNANIN AQ " + i);
//    channel.BasicPublish(exchange: "", routingKey: "example-queue", body: message, basicProperties: properties);
//}

#endregion


#region Direct Exchange Davranışı

//channel.ExchangeDeclare(exchange: "direct-exchange-example", type: ExchangeType.Direct);

//while (true)
//{
//    Console.Write("Mesaj : ");
//    string mesaj  = Console.ReadLine();
//    byte[] byteMessage = Encoding.UTF8.GetBytes(mesaj);

//    channel.BasicPublish(exchange: "direct-exchange-example", routingKey: "direct-queue-example", body: byteMessage);
//}

#endregion


#region Fanout Exchange Davranışı

channel.ExchangeDeclare(exchange: "fanout-exchange-example", type: ExchangeType.Fanout);

for (int i = 0; i < 100; i++)
{
    await Task.Delay(200);
    Console.Write("Mesaj : " + i);
    string mesaj = Console.ReadLine();
    byte[] byteMessage = Encoding.UTF8.GetBytes(mesaj);

    channel.BasicPublish(exchange: "fanout-exchange-example", routingKey: string.Empty, body: byteMessage);
}



#endregion


#region Topic Exchange Davranışı

channel.ExchangeDeclare(exchange: "topic-exchange-example", type: ExchangeType.Topic);

for (int i = 0; i < 100; i++)
{
    await Task.Delay(200);
    Console.Write("Mesaj : " + i);
    string mesaj = Console.ReadLine();
    byte[] byteMessage = Encoding.UTF8.GetBytes(mesaj);
    Console.Write("Mesajın gönderileceği topic formatını giriniz : ");
    string topic= Console.ReadLine();

    channel.BasicPublish(exchange: "topic-exchange-example", routingKey: topic, body: byteMessage);
}



#endregion
Console.Read();