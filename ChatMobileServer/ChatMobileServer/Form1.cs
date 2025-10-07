using ChatServer.Database;
using Npgsql;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Windows.Forms;

namespace ChatMobileServer
{
    public partial class Form1 : Form
    {
        HttpListener listener;
        List<User> users;
        List<Message> messages;
        public Form1()
        {
            InitializeComponent();
            users = new List<User>();
            messages = new List<Message>();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            listener = new HttpListener();
            listener.Prefixes.Add("http://localhost:8080/");
            listener.Start();

            lancementLbl.Text = "Serveur lancé sur http://localhost:8080/";

            Thread serverThread = new Thread(() =>
            {
                while (listener.IsListening)
                {
                    var context = listener.GetContext();
                    string responseContext = HandleRequest(context.Request, context.Response);

                    byte[] buffer = Encoding.UTF8.GetBytes(responseContext);
                    context.Response.ContentLength64 = buffer.Length;
                    context.Response.OutputStream.Write(buffer, 0, buffer.Length);
                    context.Response.OutputStream.Close();
                }
            });

            serverThread.Start();
        }

        private string HandleRequest(HttpListenerRequest request, HttpListenerResponse response)
        {
            response.ContentType = "application/json";

            switch (request.HttpMethod)
            {
                case "GET":
                    if (request.Url.AbsolutePath == "/api/users")
                        return JsonSerializer.Serialize(GetAllUsersFromDb());
                    else if (request.Url.AbsolutePath == "/api/messages")
                        return JsonSerializer.Serialize(GetAllMessagesFromDb());
                    break;

                case "POST":
                    using (var reader = new StreamReader(request.InputStream, request.ContentEncoding))
                    {
                        string body = reader.ReadToEnd();

                        if (request.Url.AbsolutePath == "/api/login")
                        {
                            var login = JsonSerializer.Deserialize<LoginDto>(body, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                            var user = CheckLogin(login.Username, login.Password);
                            if (user != null)
                                return JsonSerializer.Serialize(user);
                            response.StatusCode = 401;
                            return JsonSerializer.Serialize(new { error = "Login échoué" });
                        }
                        else if (request.Url.AbsolutePath == "/api/messages")
                        {
                            var msg = JsonSerializer.Deserialize<MessageDto>(body, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                            return JsonSerializer.Serialize(SaveMessage(msg.UserId, msg.Content));
                        }
                    }
                    break;

                default:
                    response.StatusCode = 405;
                    return JsonSerializer.Serialize(new { error = "Méthode HTTP non supportée" });
            }

            response.StatusCode = 404;
            return JsonSerializer.Serialize(new { error = "Route non trouvée" });
        }

        // ---------------- HELPERS ----------------

        private List<User> GetAllUsersFromDb()
        {
            List<User> result = new List<User>();
            NpgsqlConnection conn = DbConn.GetConnection();
            try
            {
                conn.Open();
                NpgsqlCommand cmd = new NpgsqlCommand("SELECT userid, username FROM users", conn);
                NpgsqlDataReader reader = cmd.ExecuteReader();
                try
                {
                    while (reader.Read())
                    {
                        result.Add(new User
                        {
                            UserId = reader.GetInt32(0),
                            Username = reader.GetString(1)
                        });
                    }
                }
                finally { reader.Dispose(); }
            }
            finally { conn.Dispose(); }
            return result;
        }

        private List<Message> GetAllMessagesFromDb()
        {
            List<Message> result = new List<Message>();
            NpgsqlConnection conn = DbConn.GetConnection();
            try
            {
                conn.Open();
                NpgsqlCommand cmd = new NpgsqlCommand(
                    "SELECT m.messageid, u.username, m.content, m.createdat FROM messages m JOIN users u ON m.userid=u.userid ORDER BY m.createdat",
                    conn);
                NpgsqlDataReader reader = cmd.ExecuteReader();
                try
                {
                    while (reader.Read())
                    {
                        result.Add(new Message
                        {
                            MessageId = reader.GetInt32(0),
                            User = reader.GetString(1),
                            Content = reader.GetString(2),
                            CreatedAt = reader.GetDateTime(3)
                        });
                    }
                }
                finally { reader.Dispose(); }
            }
            finally { conn.Dispose(); }
            return result;
        }

        private object SaveMessage(int userId, string content)
        {
            NpgsqlConnection conn = DbConn.GetConnection();
            try
            {
                conn.Open();
                NpgsqlCommand cmd = new NpgsqlCommand(
                    "INSERT INTO messages (userid, content) VALUES (@u, @c) RETURNING messageid, createdat",
                    conn);
                cmd.Parameters.AddWithValue("u", userId);
                cmd.Parameters.AddWithValue("c", content);

                NpgsqlDataReader reader = cmd.ExecuteReader();
                try
                {
                    if (reader.Read())
                        return new
                        {
                            MessageId = reader.GetInt32(0),
                            UserId = userId,
                            Content = content,
                            CreatedAt = reader.GetDateTime(1)
                        };
                }
                finally { reader.Dispose(); }
            }
            finally { conn.Dispose(); }
            return null;
        }

        private object CheckLogin(string username, string password)
        {
            NpgsqlConnection conn = DbConn.GetConnection();
            try
            {
                conn.Open();

                // On suppose que la colonne s'appelle PasswordHash mais contient actuellement le mot de passe en clair.
                NpgsqlCommand cmd = new NpgsqlCommand(
                    "SELECT userid, username FROM users WHERE username=@u AND passwordhash=@p", conn);
                cmd.Parameters.AddWithValue("u", username);
                cmd.Parameters.AddWithValue("p", password);

                NpgsqlDataReader reader = cmd.ExecuteReader();
                try
                {
                    if (reader.Read())
                        return new { UserId = reader.GetInt32(0), Username = reader.GetString(1) };
                }
                finally
                {
                    reader.Dispose();
                }
            }
            finally
            {
                conn.Dispose();
            }
            return null;
        }


        private string HashPassword(string password)
        {
            SHA256 sha = SHA256.Create();
            byte[] bytes = Encoding.UTF8.GetBytes(password);
            byte[] hash = sha.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }
    public class LoginDto
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class MessageDto
    {
        public int UserId { get; set; }
        public string Content { get; set; }
    }
}
