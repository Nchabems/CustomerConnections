namespace ProjectFilesLibrary
{
    public interface ISqlDataAccess
    {
        Task<List<string>> GetChiefs(string storedProc, string connectionName, object? parameters);
        Task<List<string>> GetGrids(string storedProc, string connectionName, object? parameters);
        Task<List<DateTime>> GetHolidays(string storedProc, string connectionName, object? parameters);
        Task<string> GetLatestQuotationID(string storedProc, string connectionName, object? parameters);
        Task<List<string>> GetPlanners(string storedProc, string connectionName, object? parameters);
        Task<string> getRelativePath(string storedProc, string connectionName, object? parameters);
        Task<string> getStringValueFromStringInput(string storedProc, string connectionName, object? parameters);
        Task<string> getTxProjPlanner(string storedProc, string connectionName, object? parameters);
        Task<string> getTxSubPlanner(string storedProc, string connectionName, object? parameters);
        Task SaveData(string storedProc, string connectionName, object parameters);
    }
}