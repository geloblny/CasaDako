using System.Linq.Expressions;
using CasaDako.Models;
using MongoDB.Bson;
using MongoDB.Driver;

namespace CasaDako.Database;

/// <summary>Reusable CRUD wrapper for any collection.</summary>
public class Repo<T> where T : Entity
{
    public IMongoCollection<T> Col { get; }
    public Repo(IMongoDatabase db, string name) => Col = db.GetCollection<T>(name);

    public List<T> All() => Col.Find(FilterDefinition<T>.Empty).ToList();
    public List<T> Where(Expression<Func<T, bool>> f) => Col.Find(f).ToList();
    public T Get(ObjectId id) => Col.Find(x => x.Id == id).FirstOrDefault();
    public T First(Expression<Func<T, bool>> f) => Col.Find(f).FirstOrDefault();
    public long Count(Expression<Func<T, bool>> f) => Col.CountDocuments(f);
    public void Insert(T e) => Col.InsertOne(e);
    public void Update(T e) => Col.ReplaceOne(x => x.Id == e.Id, e);
    public void Delete(ObjectId id) => Col.DeleteOne(x => x.Id == id);
}
