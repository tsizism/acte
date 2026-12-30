using UIPooc.Models;

namespace UIPooc.Services
{
    public interface IModelService
    {
        // User operations
        Task<User?> GetCurrentUserAsync();
        Task<User?> GetUserByIdAsync(int userId);
        Task<List<User>> GetAllUsersAsync();

        // Holding operations
        Task<Holding?> GetHoldingByIdAsync(int holdingId);
        Task<Holding?> GetHoldingByNameAsync(string name);
        Task<List<Holding>> GetHoldingsByUserIdAsync(int userId);
        Task<List<Holding>> GetAllHoldingsAsync();
        Task<Holding> CreateHoldingAsync(Holding holding);
        Task<Holding> UpdateHoldingAsync(Holding holding);
        Task DeleteHoldingAsync(int holdingId);
        Task<Holding> CloneHoldingAsync(int sourceHoldingId, string newHoldingName, bool cloneEquities = true);
        Task<Holding> CreateHoldingSnapshotAsync(int sourceHoldingId, string name);

        // Equity operations
        Task<List<Equity>> GetAllEquitiesAsync();
        Task<Equity?> GetEquityByIdAsync(int equityId);
        Task<List<Equity>> GetEquitiesByHoldingIdAsync(int holdingId);
        Task<List<Equity>> GetEquitiesBySymbolAsync(string symbol);
        Task<Equity?> GetEquity(int holdingId, string symbol, string market);
        Task<Equity> CreateEquityAsync(Equity equity);
        Task<Equity> UpdateEquityAsync(Equity equity);
        Task DeleteEquityAsync(int equityId);

        // EquityMarket operations
        Task<EquityMarket?> GetEquityMarketByIdAsync(int equityMarketId);
        Task<EquityMarket?>GetEquityMarketBySymbolAsync(string symbol);
        Task<List<EquityMarket>> GetAllEquityMarketsAsync();
        Task<List<EquityMarket>> GetEquityMarketsByMarketAsync(string market);
        Task<EquityMarket> CreateEquityMarketAsync(EquityMarket equityMarket);
        Task<EquityMarket> UpdateEquityMarketAsync(EquityMarket equityMarket);
        Task DeleteEquityMarketAsync(int equityMarketId);
        Task<EquityMarket> UpsertEquityMarketAsync(EquityMarket equityMarket);

        // Transaction operations
        Task<Transaction?> GetTransactionByIdAsync(int transactionId);
        Task<List<Transaction>> GetTransactionsByHoldingIdAsync(int holdingId);
        Task<Transaction> CreateTransactionAsync(Transaction transaction);
        Task<Transaction> UpdateTransactionAsync(Transaction transaction);
        Task DeleteTransactionAsync(int transactionId);

        // IndexHistory operations
        Task<IndexHistory?> GetIndexHistoryByIdAsync(int indexHistoryId);
        Task<List<IndexHistory>> GetIndexHistoriesByHoldingIdAsync(int holdingId);
        Task<IndexHistory> CreateIndexHistoryAsync(IndexHistory indexHistory);
        Task<IndexHistory> UpsertIndexHistoryAsync(IndexHistory indexHistory);
        Task<List<IndexHistory>> GetIndexHistoriesForDateRangeAsync(int holdingId, DateOnly startDate, DateOnly endDate);

        // Flag operations
        Task<List<Flags>> GetAllFlagsAsync();
        Task<List<Flags>> GetAllHoldingsFlagsAsync();
        Task<Flags?> GetFlagForEquityId(int equityId);
        Task<Flags?> GetFlagForHoldingId(int holdingId);
        Task<List<Flags>> GetFlagsForHoldingId(int holdingId);
        Task<Flags> UpsertFlag(Flags flag);

        // Aggregation operations
        Task<decimal> GetTotalPortfolioValueAsync(int holdingId);
        Task<int> GetEquityCountAsync(int holdingId);
        Task<Dictionary<string, int>> GetEquityCountByMarketAsync(int holdingId);

    }
}
