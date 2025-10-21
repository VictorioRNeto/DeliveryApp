using DeliveryApp.Models;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Linq;

namespace DeliveryApp.Service;


public class EntregaService
{
    private readonly IMongoCollection<Entrega> _entregas;

    public EntregaService(IMongoClient client)
    {
        var database = client.GetDatabase("DeliveryDb");
        _entregas = database.GetCollection<Entrega>("Entregas");
    }
    public List<Entrega> GetAll() => _entregas.Find(entrega => true).ToList();
    public Entrega GetById(String id) => _entregas.Find(Entrega => Entrega.Id == id).FirstOrDefault();
    public Entrega create(Entrega entrega)
    {
        _entregas.InsertOne(entrega);
        return entrega;
        
    }
    public void Update(string id, Entrega entregaIn) => _entregas.ReplaceOne(entrega => entrega.Id == id, entregaIn);

    public void Remove(String id) => _entregas.DeleteOne(entrega => entrega.Id == id);


}
