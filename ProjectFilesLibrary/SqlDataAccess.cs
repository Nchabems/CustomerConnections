using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectFilesLibrary;

public class SqlDataAccess : ISqlDataAccess
{
    private readonly IConfiguration _config;

    public SqlDataAccess(IConfiguration config)
    {
        _config = config;
    }

    public async Task<string> getRelativePath(
    string storedProc,
    string connectionName,
    object? parameters)
    {
        string connectionString = _config.GetConnectionString(connectionName)
            ?? throw new Exception($"Missing connection string at {connectionName}");

        using var connection = new SqlConnection(connectionString);

        // Execute the stored procedure and retrieve the result sets
        var results = await connection.QueryMultipleAsync(
            storedProc,
            parameters,
            commandType: System.Data.CommandType.StoredProcedure);

        // Read the first result set to get the ApplicationFilesDir value
        string? relativePath = await results.ReadFirstOrDefaultAsync<string>();

        return relativePath;
    }

    public async Task<string> getTxSubPlanner(
    string storedProc,
    string connectionName,
    object? parameters)
    {
        string connectionString = _config.GetConnectionString(connectionName)
            ?? throw new Exception($"Missing connection string at {connectionName}");

        using var connection = new SqlConnection(connectionString);

        // Execute the stored procedure and retrieve the result sets
        var results = await connection.QueryMultipleAsync(
            storedProc,
            parameters,
            commandType: System.Data.CommandType.StoredProcedure);

        // Read the first result set to get the return value
        string? txSubPlanner = await results.ReadFirstOrDefaultAsync<string>();

        return txSubPlanner;
    }

    public async Task<string> GetLatestQuotationID(
    string storedProc,
    string connectionName,
    object? parameters)
    {
        string connectionString = _config.GetConnectionString(connectionName)
            ?? throw new Exception($"Missing connection string at {connectionName}");

        using var connection = new SqlConnection(connectionString);

        // Execute the stored procedure and retrieve the result sets
        var results = await connection.QueryMultipleAsync(
            storedProc,
            parameters,
            commandType: System.Data.CommandType.StoredProcedure);

        // Read the first result set to get the return value
        string? latestQuotationID = await results.ReadFirstOrDefaultAsync<string>();

        return latestQuotationID;
    }

    public async Task<string> getTxProjPlanner(
    string storedProc,
    string connectionName,
    object? parameters)
    {
        string connectionString = _config.GetConnectionString(connectionName)
            ?? throw new Exception($"Missing connection string at {connectionName}");

        using var connection = new SqlConnection(connectionString);

        // Execute the stored procedure and retrieve the result sets
        var results = await connection.QueryMultipleAsync(
            storedProc,
            parameters,
            commandType: System.Data.CommandType.StoredProcedure);

        // Read the first result set to get the return value
        string? txProjPlanner = await results.ReadFirstOrDefaultAsync<string>();

        return txProjPlanner;
    }

    public async Task<string> getStringValueFromStringInput(
    string storedProc,
    string connectionName,
    object? parameters)
    {
        string connectionString = _config.GetConnectionString(connectionName)
            ?? throw new Exception($"Missing connection string at {connectionName}");

        using var connection = new SqlConnection(connectionString);

        // Execute the stored procedure and retrieve the result sets
        var results = await connection.QueryMultipleAsync(
            storedProc,
            parameters,
            commandType: System.Data.CommandType.StoredProcedure);

        // Read the first result set to get the return value
        string? returnString = await results.ReadFirstOrDefaultAsync<string>();

        return returnString;
    }

    public async Task<List<string>> GetPlanners(
        string storedProc,
        string connectionName,
        object? parameters)
    {
        try
        {
            string connectionString = _config.GetConnectionString(connectionName)
                ?? throw new Exception(message: $"Missing connection string at {connectionName}");

            await using var connection = new SqlConnection(connectionString);

            var rows = connection.Query(
                storedProc,
                commandType: CommandType.StoredProcedure).ToList();

            var PlannerNameList = rows.Select(x => (string)x.Planner).ToList();

            return PlannerNameList;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in GetPlanners: {ex.Message}");
            throw; // Rethrow the exception to handle it at a higher level
        }
    }

    public async Task<List<string>> GetGrids(
        string storedProc,
        string connectionName,
        object? parameters)
    {
        try
        {
            string connectionString = _config.GetConnectionString(connectionName)
                ?? throw new Exception(message: $"Missing connection string at {connectionName}");

            await using var connection = new SqlConnection(connectionString);

            var rows = connection.Query(
                storedProc,
                commandType: CommandType.StoredProcedure).ToList();

            var GridList = rows.Select(x => (string)x.Grid).ToList();

            return GridList;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in GetGrids: {ex.Message}");
            throw; // Rethrow the exception to handle it at a higher level
        }
    }

    public async Task<List<string>> GetChiefs(
        string storedProc,
        string connectionName,
        object? parameters)
    {
        try
        {
            string connectionString = _config.GetConnectionString(connectionName)
                ?? throw new Exception(message: $"Missing connection string at {connectionName}");

            await using var connection = new SqlConnection(connectionString);

            var rows = connection.Query(
                storedProc,
                commandType: CommandType.StoredProcedure).ToList();

            var ChiefList = rows.Select(x => (string)x.chief).ToList();

            return ChiefList;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in GetChiefs: {ex.Message}");
            throw; // Rethrow the exception to handle it at a higher level
        }
    }

    public async Task<List<DateTime>> GetHolidays(
        string storedProc,
        string connectionName,
        object? parameters)
    {
        try
        {
            string connectionString = _config.GetConnectionString(connectionName)
                ?? throw new Exception(message: $"Missing connection string at {connectionName}");

            await using var connection = new SqlConnection(connectionString);

            var rows = connection.Query(
                storedProc,
                commandType: CommandType.StoredProcedure).ToList();

            var resultList = rows.Select(x => (DateTime)x.Holiday).ToList();

            return resultList;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in GetHolidays: {ex.Message}");
            throw; // Rethrow the exception to handle it at a higher level
        }
    }

    public async Task SaveData(
        string storedProc,
        string connectionName,
        object parameters)
    {
        string connectionString = _config.GetConnectionString(connectionName)
            ?? throw new Exception(message: $"Missing connection string at {connectionName}");

        using var connection = new SqlConnection(connectionString);

        await connection.ExecuteAsync(
            storedProc,
            parameters,
            commandType: CommandType.StoredProcedure);
    }
}
