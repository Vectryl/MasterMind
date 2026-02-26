using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace ViewModel
{
    public class ConnectionString
    {
        public static string connectionString = "";
        protected static void SetConnectionString(string otherConnectionString)
        {
            connectionString = otherConnectionString;
        }
        private static readonly string[] connectionStrings = { "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=A:\\MasterMind\\MasterMindServer\\ViewModelService\\ViewModel\\AppData\\MasterMIndDB.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=True",
                                                          "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\131.MEKIF\\Documents\\MasterMindDB.mdf;Integrated Security=True;Connect Timeout=30",
                                                          "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\135.MEKIF\\source\\repos\\GutH1b\\MasterMind\\MasterMindMVC\\MasterMindMVC\\MasterMindDB.mdf\";Integrated Security=True"
                                                        };
        public static void InitializeConnectionString(string conString)
        {
            if (conString != null)
            {
                connectionString = conString;
                return;
            }

            string path = Directory.GetCurrentDirectory();

            if (path.Contains("Yahav") || path.Contains("A:"))
                SetConnectionString(connectionStrings[0]);
            else if (path.Contains("131"))
                SetConnectionString(connectionStrings[1]);
            else if (path.Contains("135"))
                SetConnectionString(connectionStrings[2]);
            else
                throw new Exception("Unkown folder - failed to initialize connection string");
        }
    }
    public class DbAction
    {
        public string Query { get; set; }
        public SqlParameter[] Parameters { get; set; }
    }

    public class BaseDB<T> : ConnectionString
    {
        protected List<DbAction> actions = new List<DbAction>();

        private SqlConnection _connection;
        protected Mutex _mutex;
        public BaseDB()
        {
            _connection = new SqlConnection(connectionString);
            _mutex = new Mutex();
        }
        public SqlConnection OpenConnection()
        {
            try
            {
                this._connection.Open();
            }
            catch (Exception ex){
                Console.WriteLine(ex.Message);
            }
            return this._connection;
        }

        protected void CloseConnection()
        {
            _connection.Close();
        }

        protected int ExecuteNonQuery(string query, SqlParameter[] parameters)
        {
            int result = -1;
            _mutex.WaitOne();
            try
            {
                var command = new SqlCommand(query, OpenConnection());

                if (parameters != null)
                    command.Parameters.AddRange(parameters);

                result = command.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                CloseConnection();
                _mutex.ReleaseMutex();
            }
            return result;
        }

        protected async Task<int> ExecuteNonQueryAsync(string query, SqlParameter[] parameters)
        {
            int result = -1;
            _mutex.WaitOne();
            try
            {
                var command = new SqlCommand(query, OpenConnection());

                    if (parameters != null)
                        command.Parameters.AddRange(parameters);

                    result = await command.ExecuteNonQueryAsync();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                _mutex.ReleaseMutex();
            }
            return result;
        }

        protected object ExecuteScalar(string query, SqlParameter[] parameters)
        {
            object result = -1;
            _mutex.WaitOne();
            try
            {
                var command = new SqlCommand(query, OpenConnection());

                if (parameters != null)
                    command.Parameters.AddRange(parameters);

                result = command.ExecuteScalar();
            }
            catch (Exception e)
            {
                //Console.WriteLine(e.Message);
            }
            finally
            {
                CloseConnection();
                _mutex.ReleaseMutex();
            }
            return result;
        }

        protected List<T> ExecuteReader(string query, SqlParameter[] parameters)
        {
            List<T> results = new List<T>();
            _mutex.WaitOne();
            try
            {
                var command = new SqlCommand(query, OpenConnection());
                if (parameters != null)
                    command.Parameters.AddRange(parameters);

                var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    T item = MapDataToModel(reader);
                    results.Add(item);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                CloseConnection();
                _mutex.ReleaseMutex();
            }
            return results;
        }

        private readonly object actionsLock = new object();
        protected int SaveChanges()
        {
            int rowsAffected = 0;
            lock (actionsLock)
            {
                try
                {
                    foreach (DbAction action in actions)
                    {
                        actions.Remove(action);
                        rowsAffected += ExecuteNonQuery(action.Query, CloneParameters(action.Parameters));
                    }
                }
                catch { }
            }
            return rowsAffected;
        }

        // method for mapping a model to SQL parameters, which child classes must implement
        protected virtual SqlParameter[] MapModelToParameters(T model, bool includeId)
        {
            throw new NotImplementedException("Must override MapModelToParameters in derived class.");
        }
        protected SqlParameter[] CloneParameters(SqlParameter[] parameters)
        {
            return parameters.Select(p => new SqlParameter(p.ParameterName, p.Value)
            {
                SqlDbType = p.SqlDbType,
                Direction = p.Direction,
                Size = p.Size,
                Precision = p.Precision,
                Scale = p.Scale
            }).ToArray();
        }

        // basically the reverse
        protected virtual T MapDataToModel(SqlDataReader reader)
        {
            throw new NotImplementedException("Must override MapDataToModel in derived class.");
        }
    }
}
