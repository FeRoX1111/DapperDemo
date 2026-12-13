using System;
using System.Collections.Generic;
using System.Linq;
using DapperDemo;

const string connectionString = @"Data Source=users.db;";
var db = new DbContext(connectionString);
var users = db.GetAllUsers_Ado();
PrintUsers(users);

var users2 = db.GetAllUsers_Dapper();
PrintUsers(users2);

return;

void PrintUsers(List<User> users)
{
    foreach (var user in users)
    {
        Console.WriteLine($"# {user.Id}: \t {user.Login} \t {user.Name} \t {user.Phone}");
    }
}