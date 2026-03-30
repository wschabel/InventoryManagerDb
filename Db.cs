using System;
using System.Data;
using System.Data.SQLite;

namespace InventoryManagerDb
{
    public static class Db
    {
        private const string ConnStr = "Data Source=Inventory.db;Version=3;";

        public static void EnsureCreated()
        {
            using var conn = new SQLiteConnection(ConnStr);
            conn.Open();
            //Write a Query as a string that will create the Table if it does not exist.
            //PK should be an autoincrementing INT. Name and category are Text, not null
            //Price and Quantity are Not Null Integers. Price should be real
            var sql = @"
            CREATE TABLE IF NOT EXISTS Products (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                Category TEXT NOT NULL,
                Price REAL NOT NULL,
                Quantity INTEGER NOT NULL
            );";

            //Use this to execute your string which should be named sql
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.ExecuteNonQuery();
        }

        public static DataTable GetAll()
        {
            using var conn = new SQLiteConnection(ConnStr);
            conn.Open();
            //Make a var that takes the result of a SQLiteDataAdatper and pass in the query and conn.
            //Make a DataTable, Fill it with the contents of the var and return the table
            var adapter = new SQLiteDataAdapter("SELECT * FROM Products ORDER BY Name;", conn);
            var table = new DataTable();
            adapter.Fill(table);
            return table;

        }

        public static DataTable Search(string? nameLike, string? categoryLike)
        {
            using var conn = new SQLiteConnection(ConnStr);
            conn.Open();

            string sql = "SELECT * FROM Products WHERE 1=1";
            using var cmd = new SQLiteCommand(conn);

            // Add filters only if provided
            if (!string.IsNullOrWhiteSpace(nameLike))
            {
                sql += " AND Name LIKE @name";
                cmd.Parameters.AddWithValue("@name", "%" + nameLike + "%");
            }

            if (!string.IsNullOrWhiteSpace(categoryLike))
            {
                sql += " AND Category LIKE @category";
                cmd.Parameters.AddWithValue("@category", "%" + categoryLike + "%");
            }

            // Order results
            sql += " ORDER BY Name";

            cmd.CommandText = sql;

            // Execute
            var table = new DataTable();
            using var reader = cmd.ExecuteReader();
            table.Load(reader);

            return table;
        }

        public static void Insert(Product p)
        {
            
			using var conn = new SQLiteConnection(ConnStr);
            conn.Open();

            //Create a string named sql with an insert statement. 

            //Then make a command and add insert parameters

            //Use ExecuteNonQuery() for this one because it does not return anything
            string sql = @"
            INSERT INTO Products (Name, Category, Price, Quantity)
            VALUES (@name, @category, @price, @quantity);";

            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", p.Name);
            cmd.Parameters.AddWithValue("@category", p.Category);
            cmd.Parameters.AddWithValue("@price", p.Price);
            cmd.Parameters.AddWithValue("@quantity", p.Quantity);

            cmd.ExecuteNonQuery();
        }

        public static void Update(Product p)
        {
            //This makes sure that you have a positive productID
			if (p.Id <= 0) throw new ArgumentException("Valid Id required to update.");
            using var conn = new SQLiteConnection(ConnStr);
            conn.Open();

            //Create a string named sql with an Update query

            //Then create a command and add the update parameters

            //Use ExecuteNonQuery() to run this one
            string sql = @"
            UPDATE Products
            SET Name = @name,
                Category = @category,
                Price = @price,
                Quantity = @quantity
            WHERE Id = @id;";

            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", p.Name);
            cmd.Parameters.AddWithValue("@category", p.Category);
            cmd.Parameters.AddWithValue("@price", p.Price);
            cmd.Parameters.AddWithValue("@quantity", p.Quantity);
            cmd.Parameters.AddWithValue("@id", p.Id);

            cmd.ExecuteNonQuery();
        }

        public static void Delete(long id)
        {
            //No change needed, use this as an example for the SQL Syntax
			using var conn = new SQLiteConnection(ConnStr);
            conn.Open();
            using var cmd = new SQLiteCommand("DELETE FROM Products WHERE Id=@id;", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
