using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace DeliveryApp.Models;

    public class Entrega
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]

    public string Id { get; set; }

    public string Cliente { get; set; }
    public string Status { get; set; }
    public DateTime DataEntrega { get; set; }
    public double valor { get; set; }
    

}