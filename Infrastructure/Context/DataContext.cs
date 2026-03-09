using System;
using System.Data;
using System.Reflection.Metadata;
using Npgsql;

namespace Infrastructure.Context;

public class DataContext
{
    private const string connectionString = @"Host = localhost;
                                            Port = 2004; 
                                            Database = librarydb; 
                                            Username = postgres; 
                                            Password = 654321;";

    public IDbConnection GetDbConnection()
    {
        var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        return connection;
    }
}
