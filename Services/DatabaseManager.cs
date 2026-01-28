using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using SafeVault.Models;

namespace SafeVault.Services
{
    /// <summary>
    /// DatabaseManager proporciona métodos seguros para interactuar con la base de datos
    /// Utiliza consultas parametrizadas para prevenir SQL Injection
    /// </summary>
    public class DatabaseManager : IDisposable
    {
        private readonly string _connectionString;
        private SqlConnection _connection;

        public DatabaseManager(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
            _connection = new SqlConnection(_connectionString);
        }

        /// <summary>
        /// Abre la conexión con la base de datos
        /// </summary>
        public void OpenConnection()
        {
            try
            {
                if (_connection.State == ConnectionState.Closed)
                {
                    _connection.Open();
                }
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("No se pudo conectar a la base de datos", ex);
            }
        }

        /// <summary>
        /// Cierra la conexión con la base de datos
        /// </summary>
        public void CloseConnection()
        {
            if (_connection.State == ConnectionState.Open)
            {
                _connection.Close();
            }
        }

        /// <summary>
        /// Crea un hash seguro de contraseña usando PBKDF2
        /// </summary>
        /// <param name="password">Contraseña a hashear</param>
        /// <param name="salt">Salt para el hash</param>
        /// <returns>Hash de la contraseña en base64</returns>
        public static string HashPassword(string password, byte[] salt)
        {
            if (string.IsNullOrEmpty(password))
            {
                throw new ArgumentException("La contraseña no puede estar vacía");
            }

            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 10000, HashAlgorithmName.SHA256))
            {
                byte[] hash = pbkdf2.GetBytes(20);
                return Convert.ToBase64String(hash);
            }
        }

        /// <summary>
        /// Genera un salt seguro para el hash de contraseña
        /// </summary>
        /// <returns>Salt en base64</returns>
        public static string GenerateSalt()
        {
            byte[] salt = new byte[16];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
            }
            return Convert.ToBase64String(salt);
        }

        /// <summary>
        /// Registra un nuevo usuario de forma segura usando consultas parametrizadas
        /// </summary>
        /// <param name="username">Nombre de usuario validado</param>
        /// <param name="email">Email validado</param>
        /// <param name="passwordHash">Hash de contraseña</param>
        /// <param name="passwordSalt">Salt de contraseña</param>
        /// <returns>ID del usuario registrado, -1 si falla</returns>
        public int RegisterUser(string username, string email, string passwordHash, string passwordSalt)
        {
            const string query = @"
                INSERT INTO Users (Username, Email, PasswordHash, PasswordSalt, CreatedDate, IsActive)
                VALUES (@Username, @Email, @PasswordHash, @PasswordSalt, @CreatedDate, @IsActive);
                SELECT CAST(SCOPE_IDENTITY() as int);";

            try
            {
                OpenConnection();

                using (SqlCommand command = new SqlCommand(query, _connection))
                {
                    // Usar parámetros en lugar de concatenación de strings
                    command.Parameters.AddWithValue("@Username", username ?? "");
                    command.Parameters.AddWithValue("@Email", email ?? "");
                    command.Parameters.AddWithValue("@PasswordHash", passwordHash ?? "");
                    command.Parameters.AddWithValue("@PasswordSalt", passwordSalt ?? "");
                    command.Parameters.AddWithValue("@CreatedDate", DateTime.Now);
                    command.Parameters.AddWithValue("@IsActive", true);

                    // ExecuteScalar retorna el ID del usuario
                    object result = command.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : -1;
                }
            }
            catch (SqlException ex) when (ex.Number == 2627) // Violación de constraint único
            {
                throw new InvalidOperationException("El usuario o email ya existe en el sistema", ex);
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("Error al registrar el usuario", ex);
            }
            finally
            {
                CloseConnection();
            }
        }

        /// <summary>
        /// Obtiene información de usuario por username de forma segura
        /// </summary>
        /// <param name="username">Nombre de usuario a buscar</param>
        /// <returns>DataTable con la información del usuario</returns>
        public DataTable GetUserByUsername(string username)
        {
            const string query = @"
                SELECT UserID, Username, Email, PasswordHash, PasswordSalt, CreatedDate, IsActive
                FROM Users
                WHERE Username = @Username AND IsActive = 1";

            DataTable dataTable = new DataTable();

            try
            {
                OpenConnection();

                using (SqlCommand command = new SqlCommand(query, _connection))
                {
                    // Parámetro seguro
                    command.Parameters.AddWithValue("@Username", username ?? "");

                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dataTable);
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("Error al buscar el usuario", ex);
            }
            finally
            {
                CloseConnection();
            }

            return dataTable;
        }

        /// <summary>
        /// Obtiene información de usuario por email de forma segura
        /// </summary>
        /// <param name="email">Email a buscar</param>
        /// <returns>DataTable con la información del usuario</returns>
        public DataTable GetUserByEmail(string email)
        {
            const string query = @"
                SELECT UserID, Username, Email, PasswordHash, PasswordSalt, CreatedDate, IsActive
                FROM Users
                WHERE Email = @Email AND IsActive = 1";

            DataTable dataTable = new DataTable();

            try
            {
                OpenConnection();

                using (SqlCommand command = new SqlCommand(query, _connection))
                {
                    // Parámetro seguro
                    command.Parameters.AddWithValue("@Email", email ?? "");

                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dataTable);
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("Error al buscar el usuario", ex);
            }
            finally
            {
                CloseConnection();
            }

            return dataTable;
        }

        /// <summary>
        /// Obtiene todos los usuarios de forma segura
        /// </summary>
        /// <returns>DataTable con todos los usuarios</returns>
        public DataTable GetAllUsers()
        {
            const string query = @"
                SELECT UserID, Username, Email, CreatedDate, IsActive
                FROM Users
                WHERE IsActive = 1
                ORDER BY CreatedDate DESC";

            DataTable dataTable = new DataTable();

            try
            {
                OpenConnection();

                using (SqlCommand command = new SqlCommand(query, _connection))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dataTable);
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("Error al obtener usuarios", ex);
            }
            finally
            {
                CloseConnection();
            }

            return dataTable;
        }

        /// <summary>
        /// Registra un intento de login en la auditoría
        /// </summary>
        /// <param name="userId">ID del usuario</param>
        /// <param name="isSuccessful">Si el login fue exitoso</param>
        /// <param name="ipAddress">Dirección IP del cliente</param>
        /// <param name="userAgent">User Agent del navegador</param>
        public void LogLoginAttempt(int userId, bool isSuccessful, string ipAddress, string userAgent)
        {
            const string query = @"
                INSERT INTO LoginAttempts (UserID, IsSuccessful, IPAddress, UserAgent, AttemptDate)
                VALUES (@UserID, @IsSuccessful, @IPAddress, @UserAgent, @AttemptDate)";

            try
            {
                OpenConnection();

                using (SqlCommand command = new SqlCommand(query, _connection))
                {
                    command.Parameters.AddWithValue("@UserID", userId);
                    command.Parameters.AddWithValue("@IsSuccessful", isSuccessful);
                    command.Parameters.AddWithValue("@IPAddress", ipAddress ?? "");
                    command.Parameters.AddWithValue("@UserAgent", userAgent ?? "");
                    command.Parameters.AddWithValue("@AttemptDate", DateTime.Now);

                    command.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("Error al registrar intento de login", ex);
            }
            finally
            {
                CloseConnection();
            }
        }

        /// <summary>
        /// Desactiva una cuenta de usuario
        /// </summary>
        /// <param name="userId">ID del usuario a desactivar</param>
        public void DeactivateUser(int userId)
        {
            const string query = @"
                UPDATE Users
                SET IsActive = 0, LastModifiedDate = @LastModifiedDate
                WHERE UserID = @UserID";

            try
            {
                OpenConnection();

                using (SqlCommand command = new SqlCommand(query, _connection))
                {
                    command.Parameters.AddWithValue("@UserID", userId);
                    command.Parameters.AddWithValue("@LastModifiedDate", DateTime.Now);

                    command.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("Error al desactivar usuario", ex);
            }
            finally
            {
                CloseConnection();
            }
        }

        /// <summary>
        /// Obtiene un objeto User por username para autenticación
        /// </summary>
        /// <param name="username">Nombre de usuario a buscar</param>
        /// <returns>Objeto User si existe, null en caso contrario</returns>
        public User GetUserObjectByUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return null;

            DataTable dataTable = GetUserByUsername(username);

            if (dataTable.Rows.Count == 0)
                return null;

            DataRow row = dataTable.Rows[0];

            User user = new User
            {
                UserID = Convert.ToInt32(row["UserID"]),
                Username = row["Username"].ToString(),
                Email = row["Email"].ToString(),
                PasswordHash = row["PasswordHash"].ToString(),
                PasswordSalt = row["PasswordSalt"].ToString(),
                CreatedDate = Convert.ToDateTime(row["CreatedDate"]),
                IsActive = Convert.ToBoolean(row["IsActive"]),
                Role = UserRole.User // Valor por defecto, se podría obtener de la BD
            };

            return user;
        }

        /// <summary>
        /// Guarda un usuario en un archivo JSON de demostración
        /// </summary>
        public static void SaveDemoUser(string username, string email, string passwordHash, string salt)
        {
            try
            {
                string demoFilePath = "demo_users.json";
                var demoUsers = new List<dynamic>();

                // Leer usuarios existentes si el archivo existe
                if (File.Exists(demoFilePath))
                {
                    string json = File.ReadAllText(demoFilePath);
                    var jArray = System.Text.Json.JsonDocument.Parse(json);
                    var users = jArray.RootElement.EnumerateArray();
                    
                    foreach (var user in users)
                    {
                        demoUsers.Add(new
                        {
                            username = user.GetProperty("username").GetString(),
                            email = user.GetProperty("email").GetString(),
                            passwordHash = user.GetProperty("passwordHash").GetString(),
                            passwordSalt = user.GetProperty("passwordSalt").GetString()
                        });
                    }
                }

                // Agregar nuevo usuario
                demoUsers.Add(new
                {
                    username = username,
                    email = email,
                    passwordHash = passwordHash,
                    passwordSalt = salt
                });

                // Guardar en archivo
                var options = new System.Text.Json.JsonSerializerOptions { WriteIndented = true };
                string jsonContent = System.Text.Json.JsonSerializer.Serialize(demoUsers, options);
                File.WriteAllText(demoFilePath, jsonContent);
            }
            catch
            {
                // Silenciosamente fallar si no se puede guardar
            }
        }

        /// <summary>
        /// Obtiene un usuario de demostración del archivo JSON
        /// </summary>
        public static User? GetDemoUser(string username)
        {
            try
            {
                string demoFilePath = "demo_users.json";
                if (!File.Exists(demoFilePath))
                    return null;

                string json = File.ReadAllText(demoFilePath);
                var jArray = System.Text.Json.JsonDocument.Parse(json);
                var users = jArray.RootElement.EnumerateArray();

                foreach (var user in users)
                {
                    if (user.GetProperty("username").GetString() == username)
                    {
                        return new User
                        {
                            Username = user.GetProperty("username").GetString(),
                            Email = user.GetProperty("email").GetString(),
                            PasswordHash = user.GetProperty("passwordHash").GetString(),
                            PasswordSalt = user.GetProperty("passwordSalt").GetString(),
                            Role = UserRole.User
                        };
                    }
                }

                return null;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Implementa IDisposable para limpiar recursos
        /// </summary>
        public void Dispose()
        {
            CloseConnection();
            _connection?.Dispose();
        }
    }
}
