using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using Microsoft.Data.Sqlite;

namespace DapperDemo;

public class DbContext
{
    private readonly string _connectionString;

    public DbContext(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString)) 
            throw new ArgumentNullException(nameof(connectionString));
        
        _connectionString = connectionString;
    }

    public List<User> GetAllUsers_Ado()
    {
        const string sql = "SELECT * FROM view_users";
        
        using var db = new SqliteConnection(_connectionString);
        db.Open();
        var command = new SqliteCommand(sql, db);
        var reader = command.ExecuteReader();
        
        var users = new List<User>();
        
        if (!reader.HasRows) return users;
        
        while (reader.Read())
        {
            var id = reader.GetInt32("id");
            var name = reader.GetString("name");
            var login = reader.GetString("login");
            var phone = reader.GetString("phone");
                
            users.Add(new User()
            {
                Id = id, 
                Name = name, 
                Login = login, 
                Phone = phone
            });
        }

        return users;
    }
    
    public List<User> GetAllUsers_Dapper()
    {
        const string sql = "SELECT * FROM view_users";
        
        using var db = new SqliteConnection(_connectionString);
        db.Open();

        var users = db.Query<User>(sql).ToList();
        return users;
    }
}