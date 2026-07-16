using System;
using System.Collections.Generic;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Configuration;
using MongoDB.Driver.GridFS;
using System.IO;
using System.Threading.Tasks;


namespace Lab3_1.Models
{
    public class ComputerContext
    {
        IMongoDatabase database; // база даних
        IGridFSBucket gridFS;    // файлове сховище

        public ComputerContext()
        {
            // рядок підключення
            string connectionString = ConfigurationManager.ConnectionStrings["MongoDb"].ConnectionString;
            var connection = new MongoUrlBuilder(connectionString);

            // створення підключення
            MongoClient client = new MongoClient(connectionString);

            // підключення до бази даних
            database = client.GetDatabase(connection.DatabaseName);

            // підключення до файлового сховища
            gridFS = new GridFSBucket(database);
        }

        // отримання колекції Computers
        public IMongoCollection<Computer> Computers
        {
            get { return database.GetCollection<Computer>("Computers"); }
        }

        // отримання всіх документів колекції
        public async Task<IEnumerable<Computer>> GetComputers(int? year, string name)
        {
            // створення фільтру
            var builder = new FilterDefinitionBuilder<Computer>();
            var filter = builder.Empty;

            // фільтр за ім'ям
            if (!String.IsNullOrWhiteSpace(name))
            {
                filter = filter & builder.Regex("Name", new BsonRegularExpression(name));
            }

            //  фільтр за роком
            if (year.HasValue)
            {
                filter = filter & builder.Eq("Year", year.Value);
            }

            return await Computers.Find(filter).ToListAsync();
        }

        // отримання документів за id
        public async Task<Computer> GetComputer(string id)
        {
            return await Computers.Find(new BsonDocument("_id", new ObjectId(id))).FirstOrDefaultAsync();
        }

        // додавання документа
        public async Task Create(Computer c)
        {
            await Computers.InsertOneAsync(c);
        }

        // оновлення документа
        public async Task Update(Computer c)
        {
            await Computers.ReplaceOneAsync(new BsonDocument("_id", new ObjectId(c.Id)), c);
        }

        // видалення документа
        public async Task Remove(string id)
        {
            await Computers.DeleteOneAsync(new BsonDocument("_id", new ObjectId(id)));
        }

        // отримання зображення
        public async Task<byte[]> GetImage(string id)
        {
            return await gridFS.DownloadAsBytesAsync(new ObjectId(id));
        }

        // збереження зображення
        public async Task StoreImage(string id, Stream imageStream, string imageName)
        {
            Computer c = await GetComputer(id);

            if (c.HasImage())
            {
                // якщо раніше існувало зображення у документі - видаляємо його
                await gridFS.DeleteAsync(new ObjectId(c.ImageId));
            }

            // зберігаємо зображення
            ObjectId imageId = await gridFS.UploadFromStreamAsync(imageName, imageStream);

            //оновлюємо дані документа
            c.ImageId = imageId.ToString();
            var filter = Builders<Computer>.Filter.Eq("_id", new ObjectId(c.Id));
            var update = Builders<Computer>.Update.Set("ImageId", c.ImageId);

            await Computers.UpdateOneAsync(filter, update);
        }


    }
}