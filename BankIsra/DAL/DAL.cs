using System;
using System.Data;
using System.Data.OleDb;
using System.IO;

namespace BankIsra.DAL
{
    public class DataAccessLayer // Manages all access to the Access database
    {
        // Name of the database file, located in the "DB" folder next to the .exe
        private const string DbRelativePath = @"DB\BoskBank.mdb";

        // Providers to try, in order. Jet works only in a 32-bit process, ACE needs the "Access Database Engine" installed.
        private static readonly string[] Providers = { "Microsoft.Jet.OLEDB.4.0", "Microsoft.ACE.OLEDB.12.0" };

        private static readonly object padlock = new object();
        private static DataAccessLayer instance;

        private readonly string _dbPath;
        private readonly string _connectionString;
        private readonly DataSet _dataSet;
        private readonly OleDbConnection _connection;

        private DataAccessLayer()
        {
            // FIX: the path is built from the folder of the running program instead of a hard-coded
            // "C:\Users\haimb\OneDrive\Desktop\..." path, so the program works on every computer / folder.
            _dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, DbRelativePath);

            if (!File.Exists(_dbPath))
                throw new FileNotFoundException(
                    "The database file was not found. Make sure 'DB\\BoskBank.mdb' is copied next to the program.", _dbPath);

            _dataSet = new DataSet();

            // Find the first provider that can really open the database
            Exception lastError = null;
            foreach (string provider in Providers)
            {
                try
                {
                    string cs = $"Provider={provider};Data Source={_dbPath}";
                    OleDbConnection con = new OleDbConnection(cs);
                    con.Open();
                    con.Close();

                    _connectionString = cs;
                    _connection = con;
                    return;
                }
                catch (Exception ex)
                {
                    lastError = ex;
                }
            }

            throw new Exception(
                "Could not open the database with Jet 4.0 or ACE 12.0. " +
                "Build the project as x86 (or AnyCPU with 'Prefer 32-bit'), or install the Microsoft Access Database Engine. " +
                "Details: " + lastError?.Message, lastError);
        }

        /// <summary>
        /// Returns the singleton instance of the DataAccessLayer.
        /// </summary>
        public static DataAccessLayer GetInstance()
        {
            if (instance == null)
            {
                lock (padlock)
                {
                    if (instance == null)
                        instance = new DataAccessLayer();
                }
            }
            return instance;
        }

        /// <summary>
        /// Returns a DataTable by name. Loads it into the DataSet if not already loaded.
        /// </summary>
        public DataTable GetTable(string tableName)
        {
            if (!_dataSet.Tables.Contains(tableName))
                AddTable(tableName);

            return _dataSet.Tables[tableName];
        }

        /// <summary>
        /// Adds a new DataRow to the specified table in the DataSet.
        /// </summary>
        public void AddRow(string tblName, DataRow row)
        {
            _dataSet.Tables[tblName].Rows.Add(row);
        }

        /// <summary>
        /// Loads a table from the database into the DataSet if not already loaded.
        /// </summary>
        public void AddTable(string tableName)
        {
            if (!_dataSet.Tables.Contains(tableName))
            {
                try
                {
                    OleDbDataAdapter adapter = new OleDbDataAdapter("Select * from " + tableName, _connection);
                    adapter.Fill(_dataSet, tableName);
                }
                catch (Exception ex)
                {
                    throw new Exception($"Failed to load table '{tableName}': {ex.Message}", ex);
                }
            }
        }

        /// <summary>
        /// Removes a table from the DataSet. Returns true if successful.
        /// </summary>
        public bool RemoveTable(string tablename)
        {
            try
            {
                _dataSet.Tables.Remove(tablename);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to remove table '{tablename}': {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Executes a non-query SQL command (INSERT, UPDATE, DELETE).
        /// </summary>
        public void ExecuteNonQuery(string query)
        {
            try
            {
                using (OleDbCommand command = new OleDbCommand(query, _connection))
                {
                    _connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to execute non-query: {ex.Message}\nQuery: {query}", ex);
            }
            finally
            {
                // FIX: the connection is now always closed, even when the command fails
                if (_connection.State != ConnectionState.Closed)
                    _connection.Close();
            }
        }

        /// <summary>
        /// Executes a SELECT query and returns the result as a DataTable.
        /// </summary>
        public DataTable GetQuery(string sql)
        {
            DataTable dt = new DataTable();
            try
            {
                OleDbDataAdapter adapter = new OleDbDataAdapter(sql, _connection);
                adapter.Fill(dt);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to execute query: {ex.Message}\nQuery: {sql}", ex);
            }
            return dt;
        }

        /// <summary>
        /// Saves changes of all tables in the DataSet to the database.
        /// </summary>
        public void SaveChanges()
        {
            foreach (DataTable table in _dataSet.Tables)
            {
                SaveChanges(table.TableName);
            }
        }

        /// <summary>
        /// Saves changes of a specific table to the database.
        /// </summary>
        public void SaveChanges(string tableName)
        {
            try
            {
                OleDbDataAdapter adapter = new OleDbDataAdapter("select * from " + tableName, _connection);
                OleDbCommandBuilder builder = new OleDbCommandBuilder(adapter);

                adapter.InsertCommand = builder.GetInsertCommand();
                adapter.UpdateCommand = builder.GetUpdateCommand();
                adapter.DeleteCommand = builder.GetDeleteCommand();

                adapter.Update(_dataSet, tableName);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to save changes to table '{tableName}': {ex.Message}", ex);
            }
        }
    }
}
