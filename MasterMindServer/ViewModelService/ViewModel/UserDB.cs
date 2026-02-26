using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Model;

namespace ViewModel
{
    public class UserDB : BaseDB<User>
    {
        private static UserDB _instance = null;
        private static readonly object padlock = new object();

        private UserDB() { }

        public static UserDB Instance
        {
            get
            {
                lock (padlock)
                {
                    if (_instance == null)
                    {
                        _instance = new UserDB();
                    }
                    return _instance;
                }
            }
        }

        public User GetUser(int id)
        {
            string query = @"
                SELECT U.*, 
                CASE WHEN A.UserID IS NOT NULL THEN 1 ELSE 0 END AS IsAdmin
                FROM Users U
                LEFT JOIN Admins A ON U.ID = A.UserID
                WHERE U.ID = @ID";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@ID", id)
            };

            List<User> users = ExecuteReader(query, parameters);
            return users.FirstOrDefault();
        }
        public User GetUser(string name)
        {
            string query = @"
                SELECT U.*, 
                CASE WHEN A.UserID IS NOT NULL THEN 1 ELSE 0 END AS IsAdmin
                FROM Users U
                LEFT JOIN Admins A ON U.ID = A.UserID
                WHERE U.Name = @UserName";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@UserName", name)
            };

            List<User> users = ExecuteReader(query, parameters);
            return users.FirstOrDefault();
        }

        public User GetUser(string email, string password)
        {
            try
            {
                User user = GetUserByEmail(email);
                if (user == null)
                    return null;

                bool passwordMatch = Hash.VerifyPassword(password, user.Password);

                return passwordMatch ? user : null;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }

        public User GetUserByEmail(string email)
        {
            string query = @"
                SELECT U.*, 
                CASE WHEN A.UserID IS NOT NULL THEN 1 ELSE 0 END AS IsAdmin
                FROM Users U
                LEFT JOIN Admins A ON U.ID = A.UserID
                WHERE U.Email = @Email";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Email", email)
            };
            List<User> users = ExecuteReader(query, parameters);
            return users.FirstOrDefault();
        }

        public UserList GetUsersWhere(string condition, SqlParameter[] parameters)
        {
            string query = $"SELECT * FROM Users WHERE {condition}"; // Ensure proper sanitization
            return new UserList(ExecuteReader(query, parameters));
        }

        public UserList GetUsersByRange(int startId, int endId)
        {
            string query = @"
                SELECT U.*, 
                CASE WHEN A.UserID IS NOT NULL THEN 1 ELSE 0 END AS IsAdmin
                FROM Users U
                LEFT JOIN Admins A ON U.ID = A.UserID
                WHERE U.ID BETWEEN @StartID AND @EndID";

            SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@StartID", startId),
                    new SqlParameter("@EndID", endId)
                };

            List<User> users = ExecuteReader(query, parameters);
            return new UserList(users);
        }


        public int InsertUser(User user)
        {
            try
            {
                string query = @"INSERT INTO Users (Name, BulletElo, BlitzElo, RapidElo, Email, Password, CreatedAt)
                                 VALUES (@Name, @BulletElo, @BlitzElo, @RapidElo, @Email, @Password, @CreatedAt);
                                 SELECT SCOPE_IDENTITY();";

                SqlParameter[] parameters = MapModelToParameters(user, false);

                object res = ExecuteScalar(query, parameters);
                int id = (int)(decimal)res;
                return id;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601) // Unique constraint violation
                {
                    Console.WriteLine("InsertUser Failed: A user with this name or email already exists.");
                    return -1;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return -2;
        }
        public void InsertUsers(UserList userList)
        {
            foreach (User user in userList.Users)
            {
                InsertUser(user);
            }
        }

        public int UpdateUser(User user)
        {
            if (user.ID < 7)
                return -999;

            string query = @"UPDATE Users 
                             SET Name = @Name, BulletElo = @BulletElo, BlitzElo = @BlitzElo, RapidElo = @RapidElo, 
                                 Email = @Email, Password = @Password
                             WHERE ID = @ID";

            SqlParameter[] parameters = MapModelToParameters(user, true);

            //return ExecuteNonQuery(query, parameters);

            actions.Add(new DbAction { Query = query, Parameters = parameters });

            return SaveChanges();
        }
        public int UpdateUserElo(Player player, int timeControl)
        {
            string timeControlCategory = DetermineTimeControl(timeControl);
            int newElo = GetEloByTimeControl(player, timeControlCategory);

            string columnName;
            switch (timeControlCategory.ToLower())
            {
                case "bullet":
                    columnName = "BulletElo";
                    break;
                case "blitz":
                    columnName = "BlitzElo";
                    break;
                case "rapid":
                    columnName = "RapidElo";
                    break;
                default:
                    Console.WriteLine("Invalid time control");
                    return 0;
            }

            string query = $@"UPDATE Users 
                              SET {columnName} = @Elo
                              WHERE ID = @ID";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@ID", player.ID),
                new SqlParameter("@Elo", newElo)
            };

            //return ExecuteNonQuery(query, parameters);

            actions.Add(new DbAction { Query = query, Parameters = parameters });

            return SaveChanges();
        }
        public int UpdateUsers(UserList userList)
        {
            int rowsAffected = 0;
            foreach (var user in userList.Users)
            {
                string query = @"UPDATE Users 
                                 SET Name = @Name, BulletElo = @BulletElo, BlitzElo = @BlitzElo, RapidElo = @RapidElo, 
                                     Email = @Email, Password = @Password,
                                 WHERE ID = @ID";

                SqlParameter[] parameters = MapModelToParameters(user, true);
                rowsAffected += ExecuteNonQuery(query, parameters);
            }
            return rowsAffected;
        }

        // Delete a User
        public async Task DeleteUserAsync(User user)
        {
            string query = @"
                DELETE FROM Users WHERE ID = @ID";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@ID", user.ID),
            };

            //await ExecuteNonQueryAsync(query, parameters);

            actions.Add(new DbAction { Query = query, Parameters = parameters });

            SaveChanges();
        }
        // Delete all turns in the UserList
        public async Task DeleteUsersAsync(UserList users)
        {
            var tasks = users.Users.Select(user => DeleteUserAsync(user));
            await Task.WhenAll(tasks);
        }

        protected override SqlParameter[] MapModelToParameters(User user, bool includeId)
        {
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@Name", user.Name),
                new SqlParameter("@BulletElo", user.BulletElo),
                new SqlParameter("@BlitzElo", user.BlitzElo),
                new SqlParameter("@RapidElo", user.RapidElo),
                new SqlParameter("@Email", user.Email),
                new SqlParameter("@Password", user.Password),
                new SqlParameter("@CreatedAt", user.CreatedAt)
            };

            if (includeId)
            {
                parameters.Add(new SqlParameter("@ID", user.ID));
            }

            return parameters.ToArray();
        }

        protected override User MapDataToModel(SqlDataReader reader)
        {
            string name = reader["Name"].ToString();
            string email = reader["Email"].ToString();
            string password = reader["Password"].ToString();
            int bulletElo = Convert.ToInt32(reader["BulletElo"]);
            int blitzElo = Convert.ToInt32(reader["BlitzElo"]);
            int rapidElo = Convert.ToInt32(reader["RapidElo"]);
            int id = Convert.ToInt32(reader["ID"]);
            DateTime createdAt = Convert.ToDateTime(reader["CreatedAt"]);
            bool isAdmin = Convert.ToBoolean(reader["IsAdmin"]);

            return new User(name, email, password, bulletElo, blitzElo, rapidElo, id, createdAt, isAdmin);
        }

        /* These Are Already Implemented In EloCalculator. I Need To Make Better Abstraction For This   */
        public static int GetEloByTimeControl(Player player, string timeControl)
        {
            switch (timeControl)
            {
                case "bullet":
                    return player.BulletElo; // Bullet
                case "blitz":
                    return player.BlitzElo;  // Blitz
                case "rapid":
                    return player.RapidElo;  // Rapid
                default:
                    throw new ArgumentException("Invalid time control. Must be 'bullet', 'blitz', or 'rapid'.");
            }
        }

        /// <summary>
        /// Updates the Elo rating for the given time control.
        /// </summary>
        public static void UpdateEloByTimeControl(Player player, int delta, string timeControl)
        {
            switch (timeControl)
            {
                case "bullet":
                    player.BulletElo += delta;
                    break;
                case "blitz":
                    player.BlitzElo += delta;
                    break;
                case "rapid":
                    player.RapidElo += delta;
                    break;
                default:
                    throw new ArgumentException("Invalid time control. Must be 1 (Bullet), 2 (Blitz), or 3 (Rapid).");
            }
        }
        public static string DetermineTimeControl(int timeControl)
        {
            if (timeControl <= 120)
            {
                return "bullet";
            }
            else if (timeControl < 300)
            {
                return "blitz";
            }
            else
            {
                return "rapid";
            }
        }
    }
    internal class Hash
    {
        public static string HashPassword(string password)
        {
            // Generate a cryptographic random salt
            byte[] salt = new byte[16];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
            }

            // Hash the password with the salt using PBKDF2
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256))
            {
                byte[] hash = pbkdf2.GetBytes(32); // 256-bit hash

                // Combine salt and hash
                byte[] hashBytes = new byte[48];
                Array.Copy(salt, 0, hashBytes, 0, 16);
                Array.Copy(hash, 0, hashBytes, 16, 32);

                // Convert to Base64 for storage
                return Convert.ToBase64String(hashBytes);
            }
        }
        public static bool VerifyPassword(string password, string storedHash)
        {
            // Decode the stored hash
            byte[] hashBytes = Convert.FromBase64String(storedHash);

            // Extract the salt (first 16 bytes)
            byte[] salt = new byte[16];
            Array.Copy(hashBytes, 0, salt, 0, 16);

            // Extract the stored hash (last 32 bytes)
            byte[] storedSubkey = new byte[32];
            Array.Copy(hashBytes, 16, storedSubkey, 0, 32);

            // Hash the input password with the extracted salt
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256))
            {
                byte[] testSubkey = pbkdf2.GetBytes(32);

                // Compare the two hashes securely
                return CryptographicEquals(testSubkey, storedSubkey);
            }
        }
        private static bool CryptographicEquals(byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;

            int result = 0;
            for (int i = 0; i < a.Length; i++)
            {
                result |= a[i] ^ b[i];
            }
            return result == 0;
        }
    }
}
