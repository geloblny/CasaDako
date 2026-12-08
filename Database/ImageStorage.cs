using System.Drawing;
using System.Drawing.Imaging;
using MongoDB.Bson;
using MongoDB.Driver.GridFS;

namespace CasaDako.Database;

public static class ImageStorage
{
    static GridFSBucket Bucket => new(MongoContext.Instance.Db, new GridFSBucketOptions { BucketName = "accommodationImages" });

    public static ObjectId Store(string filePath)
    {
        using var source = Image.FromFile(filePath);
        using var bitmap = new Bitmap(source);
        using var stream = new MemoryStream();
        bitmap.Save(stream, ImageFormat.Jpeg);
        return Bucket.UploadFromBytes(Path.GetFileNameWithoutExtension(filePath) + ".jpg", stream.ToArray(),
            new GridFSUploadOptions { Metadata = new BsonDocument("contentType", "image/jpeg") });
    }

    public static Image Load(ObjectId id)
    {
        if (id == ObjectId.Empty) return null;
        try
        {
            var bytes = Bucket.DownloadAsBytes(id);
            using var stream = new MemoryStream(bytes);
            using var source = Image.FromStream(stream);
            return new Bitmap(source);
        }
        catch { return null; }
    }
}
