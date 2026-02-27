using Dapper;
using Npgsql;
using Domain.Models;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class MovieService : IMovieService
{
    private const string ConnectionString = "Host=localhost;Port=5433;Database=moviedb;Username=hacker;Password=200606";

    public List<Movie> GetAllMovies()
    {
        using var connection = new NpgsqlConnection(ConnectionString);
        string sql = "SELECT id, title, director, year FROM movies ORDER BY id";
        return connection.Query<Movie>(sql).ToList();
    }

    public Movie? GetMovieById(int id)
    {
        using var connection = new NpgsqlConnection(ConnectionString);
        string sql = "SELECT id, title, director, year FROM movies WHERE id = @id";
        return connection.QueryFirstOrDefault<Movie>(sql, new { id });
    }

    public void AddMovie(Movie movie)
    {
        using var connection = new NpgsqlConnection(ConnectionString);
        string sql = @"
            INSERT INTO movies (title, director, year) 
            VALUES (@Title, @Director, @Year)";
        connection.Execute(sql, movie);
    }

    public void UpdateMovie(Movie movie)
    {
        using var connection = new NpgsqlConnection(ConnectionString);
        string sql = @"
            UPDATE movies 
            SET title = @Title, director = @Director, year = @Year 
            WHERE id = @Id";
        connection.Execute(sql, movie);
    }

    public void DeleteMovie(int id)
    {
        using var connection = new NpgsqlConnection(ConnectionString);
        string sql = "DELETE FROM movies WHERE id = @id";
        connection.Execute(sql, new { id });
    }
}
