using System.Linq.Expressions;
using CasaDako.Models;
using MongoDB.Bson;
using MongoDB.Driver;

namespace CasaDako.Database;

/// <summary>CRUD wrapper with automatic Created / Updated / Deleted dates (soft delete).</summary>
public class Repo<T> where T : Entity
{
    public IMongoCollection<T> Col { get; }
    public Repo(IMongoDatabase db, string name) => Col = db.GetCollection<T>(name);

    static FilterDefinition<T> NotDeleted => Builders<T>.Filter.Eq(x => x.DeletedAt, (DateTime?)null);
    static FilterDefinition<T> Live(Expression<Func<T, bool>> f) => Builders<T>.Filter.And(Builders<T>.Filter.Where(f), NotDeleted);

    // reads: deleted records are hidden
    public List<T> All() => Col.Find(NotDeleted).ToList();
    public List<T> Where(Expression<Func<T, bool>> f) => Col.Find(Live(f)).ToList();
    public T Get(ObjectId id) => Col.Find(Live(x => x.Id == id)).FirstOrDefault();
    public T First(Expression<Func<T, bool>> f) => Col.Find(Live(f)).FirstOrDefault();
    public long Count(Expression<Func<T, bool>> f) => Col.CountDocuments(Live(f));

    // for the admin "Records & History" page and seeding
    public List<T> AllIncludingDeleted() => Col.Find(FilterDefinition<T>.Empty).ToList();
    public long CountAll() => Col.CountDocuments(FilterDefinition<T>.Empty);

    // writes
    public void Insert(T e) { e.CreatedAt = DateTime.UtcNow; e.UpdatedAt = null; e.DeletedAt = null; Col.InsertOne(e); }
    public void Update(T e) { e.UpdatedAt = DateTime.UtcNow; Col.ReplaceOne(x => x.Id == e.Id, e); }
    public void Delete(ObjectId id) =>
        Col.UpdateOne(x => x.Id == id, Builders<T>.Update.Set(x => x.DeletedAt, (DateTime?)DateTime.UtcNow));
    public void Restore(ObjectId id) =>
    Col.UpdateOne(
        Builders<T>.Filter.And(Builders<T>.Filter.Eq(x => x.Id, id), Builders<T>.Filter.Ne(x => x.DeletedAt, (DateTime?)null)),
        Builders<T>.Update.Combine(
            Builders<T>.Update.Set(x => x.DeletedAt, (DateTime?)null),
            Builders<T>.Update.Set(x => x.UpdatedAt, (DateTime?)DateTime.UtcNow)));
}