using SQLite;

namespace MauiAppMinhasCompras.Helpers
{
    public class SQLiteDatabaseHelper
    {
        private SQLiteConnection _conn;

        public SQLiteDatabaseHelper()
        {
            string path = Path.Combine(
                FileSystem.AppDataDirectory,
                "minhascompras.db3"
            );

            _conn = new SQLiteConnection(path);

            _conn.CreateTable<Models.Produto>();
        }
        public void Insert(Models.Produto produto)
        {
            _conn.Insert(produto);
        }
        public List<Models.Produto> GetAll()
        {
            return _conn.Table<Models.Produto>().ToList();
        }
        public void Update(Models.Produto produto)
        {
            _conn.Update(produto);
        }
        public void Delete(Models.Produto produto)
        {
            _conn.Delete(produto);
        }
    }


}
