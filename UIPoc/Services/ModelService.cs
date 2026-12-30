using Microsoft.EntityFrameworkCore;
using UIPooc.Data;
using UIPooc.Models;
using UIPooc.Utils;

namespace UIPooc.Services
{
    public class ModelService : IModelService
    {
        private readonly HoldingsDbContext _context;

        public ModelService(HoldingsDbContext context)
        {
            _context = context;
        }

        #region User Operations

        public async Task<User?> GetCurrentUserAsync()
        {
            return await _context.Users.FirstOrDefaultAsync();
        }

        public async Task<User?> GetUserByIdAsync(int userId)
        {
            return await _context.Users
                .Include(u => u.Holdings)
                .FirstOrDefaultAsync(u => u.UserId == userId);
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            return await _context.Users
                .Include(u => u.Holdings)
                .ToListAsync();
        }

        #endregion

        #region Holding Operations

        public async Task<Holding?> GetHoldingByIdAsync(int holdingId)
        {
            return await _context.Holdings
                .Include(h => h.Equities)
                //.Include(h => h.Transactions)
                .Include(h => h.IndexHistories)
                .FirstOrDefaultAsync(h => h.HoldingId == holdingId);
        }

        public async Task<Holding?> GetHoldingByNameAsync(string name)
        {
            if (_context.Holdings == null || !_context.Holdings.Any())
                return null;

            return await _context.Holdings
                .Include(h => h.Equities)
                .FirstOrDefaultAsync(h => h.Name == name);
        }

        public async Task<List<Holding>> GetHoldingsByUserIdAsync(int userId)
        {
            return await _context.Holdings
                .Include(h => h.Equities)
                .Where(h => h.UserId == userId)
                .OrderBy(h => h.Name)
                .ToListAsync();
        }

        public async Task<List<Holding>> GetAllHoldingsAsync()
        {
            if (_context.Holdings == null || !_context.Holdings.Any())
                return new List<Holding>();

            return await _context.Holdings
                .Include(h => h.Equities)
                .OrderBy(h => h.Name)
                .ToListAsync();
        }

        public async Task<Holding> CreateHoldingAsync(Holding holding)
        {
            _context.Holdings.Add(holding);
            await _context.SaveChangesAsync();
            return holding;
        }

        public async Task<Holding> UpdateHoldingAsync(Holding holding)
        {
            holding.LastUpdated = DateTime.UtcNow;
            _context.Holdings.Update(holding);
            await _context.SaveChangesAsync();
            return holding;
        }

        public async Task DeleteHoldingAsync(int holdingId)
        {
            var holding = await _context.Holdings.FindAsync(holdingId);
            if (holding != null)
            {
                _context.Holdings.Remove(holding);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<Holding> CloneHoldingAsync(int sourceHoldingId, string newHoldingName, bool cloneEquities = true)
        {
            var sourceHolding = await _context.Holdings
                .Include(h => h.Equities)
                .FirstOrDefaultAsync(h => h.HoldingId == sourceHoldingId);

            if (sourceHolding == null)
            {
                throw new InvalidOperationException($"Holding with ID {sourceHoldingId} not found.");
            }

            // Create new holding with copied properties
            var clonedHolding = new Holding
            {
                Name = newHoldingName,
                CallName = newHoldingName,
                UserId = sourceHolding.UserId,
                Type = sourceHolding.Type,
                Index = sourceHolding.Index,
                Currency = sourceHolding.Currency,
                CreatedAt = DateTime.UtcNow,
                LastUpdated = DateTime.UtcNow,
                IsDeleted = false
            };

            if (cloneEquities && sourceHolding.Equities.Any())
            {
                foreach (var sourceEquity in sourceHolding.Equities)
                {
                    //var clonedEquity = new Equity(sourceEquity)
                    //{
                    //    EquityId = 0, // Reset ID for new entity
                    //    HoldingId = 0 // Will be set when holding is saved
                    //};
                    clonedHolding.Equities.Add(new Equity(sourceEquity));
                }
            }

            _context.Holdings.Add(clonedHolding);
            await _context.SaveChangesAsync();

            return clonedHolding;
        }

        public async Task<Holding> CreateHoldingSnapshotAsync(int sourceHoldingId, string  name)
        {
            var source = await _context.Holdings
                .Include(h => h.Equities)
                .Include(h => h.Transactions)
                .FirstOrDefaultAsync(h => h.HoldingId == sourceHoldingId)
                ?? throw new InvalidOperationException($"Holding with ID {sourceHoldingId} not found.");

            var now = DateTime.UtcNow;

            var snapshot = new Holding
            {
                HoldingMasterId = source.HoldingId,
                Name = name,
                CallName = name,
                Comment = source.Comment,
                UserId = source.UserId,
                Type = HoldingType.Snapshot,
                Index = source.Index,
                Currency = source.Currency,
                CreatedAt = now,
                LastUpdated = now,
                IsDeleted = false
            };

            foreach (var equity in source.Equities)
            {
                snapshot.Equities.Add(new Equity(equity));
            }

            foreach (var t in source.Transactions)
            {
                snapshot.Transactions.Add(new Transaction
                {
                    Symbol = t.Symbol,
                    Type = t.Type,
                    Quantity = t.Quantity,
                    Price = t.Price,
                    MarketPrice = t.MarketPrice,
                    Market = t.Market,
                    Currency = t.Currency,
                    TotalAmount = t.TotalAmount,
                    Commission = t.Commission,
                    TransactionDate = t.TransactionDate,
                    Notes = t.Notes,
                    IsDeleted = t.IsDeleted
                });
            }

            _context.Holdings.Add(snapshot);
            await _context.SaveChangesAsync();

            return snapshot;
        }

        #endregion

        #region Equity Operations

        public async Task<List<Equity>> GetAllEquitiesAsync()  //, CancellationToken cancellationToken) int userId
        {

            //this._equities = await dbContext.Equities.Distinct().ToListAsync(cancellationToken);
            return await _context.Equities
                .OrderBy(e => e.Symbol)
                .ToListAsync();
        }


        public async Task<Equity?> GetEquityByIdAsync(int equityId)
        {
            return await _context.Equities
                .Include(e => e.Holding)
                .FirstOrDefaultAsync(e => e.EquityId == equityId);
        }

        public async Task<List<Equity>> GetEquitiesByHoldingIdAsync(int holdingId)
        {
            return await _context.Equities
                .Where(e => e.HoldingId == holdingId)
                .OrderBy(e => e.Symbol)
                .ToListAsync();
        }

        public async Task<List<Equity>> GetEquitiesBySymbolAsync(string symbol)
        {
            return await _context.Equities
                .Include(e => e.Holding)
                .Where(e => e.Symbol == symbol)
                .ToListAsync();
        }

        public async Task<Equity?> GetEquity(int holdingId, string symbol, string market)
        {
            return await _context.Equities
                .FirstOrDefaultAsync(e => e.HoldingId == holdingId && e.Symbol == symbol && e.Market == market);
        }

        public async Task<Equity> CreateEquityAsync(Equity equity)
        {
            _context.Equities.Add(equity);
            await _context.SaveChangesAsync();

            // Mark all index histories as deleted when equity composition changes
            await MarkIndexHistoriesAsDeletedAsync(equity.HoldingId);

            return equity;
        }

        public async Task<Equity> UpsertEquityAsync(Equity equity)
        {
            List<Equity> lst = await GetEquitiesBySymbolAsync(equity.Symbol);

            Equity existing = lst[0];

            if (existing != null)
            {
                // Update existing
                equity.CopyTo(existing);
                await _context.SaveChangesAsync();
                return existing;
            }
            else
            {
                // Create new
                return await CreateEquityAsync(equity);
            }
        }


        public async Task<Equity> UpdateEquityAsync(Equity equity)
        {
            equity.LastUpdated = TimeUtils.AdjustEquityTime(equity.LastUpdated);
            _context.Equities.Update(equity);
            await _context.SaveChangesAsync();
            return equity;
        }

        public async Task DeleteEquityAsync(int equityId)
        {
            var equity = await _context.Equities.FindAsync(equityId);
            if (equity != null)
            {
                var holdingId = equity.HoldingId;
                _context.Equities.Remove(equity);
                await _context.SaveChangesAsync();

                // Mark all index histories as deleted when equity composition changes
                await MarkIndexHistoriesAsDeletedAsync(holdingId);
            }
        }

        #endregion

        #region EquityMarket Operations

        public async Task<EquityMarket?> GetEquityMarketByIdAsync(int equityMarketId)
        {
            return await _context.EquityMarkets.FindAsync(equityMarketId);
        }

        public async Task<EquityMarket?> GetEquityMarketBySymbolAsync(string symbol) //, string market)
        {
            return await _context.EquityMarkets.FirstOrDefaultAsync(em => em.Symbol == symbol);
        }

        public async Task<List<EquityMarket>> GetAllEquityMarketsAsync()
        {
            return await _context.EquityMarkets
                .OrderBy(em => em.Symbol)
                .ToListAsync();
        }

        public async Task<List<EquityMarket>> GetEquityMarketsByMarketAsync(string market)
        {
            //return await _context.EquityMarkets
            //    .Where(em => em.Market == market)
            //    .OrderBy(em => em.Symbol)
            //    .ToListAsync();
            return new List<EquityMarket>();
        }

        public async Task<EquityMarket> CreateEquityMarketAsync(EquityMarket equityMarket)
        {
            _context.EquityMarkets.Add(equityMarket);
            await _context.SaveChangesAsync();
            return equityMarket;
        }

        public async Task<EquityMarket> UpdateEquityMarketAsync(EquityMarket equityMarket)
        {
            _context.EquityMarkets.Update(equityMarket);
            await _context.SaveChangesAsync();
            return equityMarket;
        }

        public async Task DeleteEquityMarketAsync(int equityMarketId)
        {
            var equityMarket = await _context.EquityMarkets.FindAsync(equityMarketId);
            if (equityMarket != null)
            {
                _context.EquityMarkets.Remove(equityMarket);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<EquityMarket> UpsertEquityMarketAsync(EquityMarket equityMarket)
        {
            EquityMarket? existing = await GetEquityMarketBySymbolAsync(equityMarket.Symbol);

            if (existing != null)
            {
                // Update existing
                existing.Currency = equityMarket.Currency;
                existing.CurrentPrice = equityMarket.CurrentPrice;
                existing.PreviousClose = equityMarket.PreviousClose;
                existing.OpenPrice = equityMarket.OpenPrice;
                existing.DayHigh = equityMarket.DayHigh;
                existing.DayLow = equityMarket.DayLow;
                existing.Volume = equityMarket.Volume;
                existing.MarketCap = equityMarket.MarketCap;
                existing.Week52High = equityMarket.Week52High;
                existing.Week52Low = equityMarket.Week52Low;
                existing.LastUpdated = equityMarket.LastUpdated;
                existing.LastTradeTime = equityMarket.LastTradeTime;

                await _context.SaveChangesAsync();
                return existing;
            }
            else
            {
                // Create new
                return await CreateEquityMarketAsync(equityMarket);
            }
        }

        #endregion

        #region Flag Operations

        public async Task<List<Flags>> GetAllFlagsAsync()
        {
            return await _context.Flags
                .AsNoTracking()
                .Where(f => !f.IsDeleted)
                .ToListAsync();
        }

        public async Task<List<Flags>> GetAllHoldingsFlagsAsync()
        {
            return await _context.Flags
                .AsNoTracking()
                .Where(f => !f.IsDeleted && f.EntityType == FlagEntityType.Holding)
                .ToListAsync();
        }

        public async Task<Flags?> GetFlagForEquityId(int equityId)
        {
            return await _context.Flags
                .AsNoTracking()
                .FirstOrDefaultAsync(f => !f.IsDeleted && f.EntityType == FlagEntityType.Equity && f.EntityId == equityId);
        }

        public async Task<Flags?> GetFlagForHoldingId(int holdingId)
        {
            return await _context.Flags
                .AsNoTracking()
                .FirstOrDefaultAsync(f => !f.IsDeleted && f.EntityType == FlagEntityType.Holding && f.EntityId == holdingId);
        }


        public async Task<List<Flags>> GetFlagsForHoldingId(int holdingId)
        {
            return await _context.Flags
                .AsNoTracking()
                .Where(f => !f.IsDeleted && f.EntityType == FlagEntityType.Equity && f.ParentId == holdingId)
                .ToListAsync();
        }


        public async Task<Flags> UpsertFlag(Flags flag)
        {
            var existing = await _context.Flags
                .FirstOrDefaultAsync(f => f.FlagId == flag.FlagId && 
                                     flag.FlagId != 0 ||
                                     f.EntityType == flag.EntityType && 
                                     f.EntityId == flag.EntityId &&
                                     f.ParentId == flag.ParentId &&
                                     !f.IsDeleted);

            if (existing == null)
            {
                _context.Flags.Add(flag);
            }
            else
            {
                existing.FlagOn = flag.FlagOn;
                existing.FlagDate = flag.FlagDate;
                existing.FlagMax = flag.FlagMax;
                existing.FlagMin = flag.FlagMin;
                existing.DayPercentageThreshold = flag.DayPercentageThreshold;
                existing.AllTimeHighLow = flag.AllTimeHighLow;
                existing.MaxReminderDays = flag.MaxReminderDays;
                existing.ReminderDays = flag.ReminderDays;
                existing.FlagMessage = flag.FlagMessage;
                existing.IsDeleted = flag.IsDeleted;
                flag = existing;
            }

            await _context.SaveChangesAsync();
            return flag;
        }

        #endregion

        #region Transaction Operations

        public async Task<Transaction?> GetTransactionByIdAsync(int transactionId)
        {
            return await _context.Transactions
                .Include(t => t.Holding)
                .FirstOrDefaultAsync(t => t.TransactionId == transactionId);
        }

        public async Task<List<Transaction>> GetTransactionsByHoldingIdAsync(int holdingId)
        {
            return await _context.Transactions
                .Where(t => t.HoldingId == holdingId)
                .OrderByDescending(t => t.TransactionDate)
                .ToListAsync();
        }

        public async Task<Transaction> CreateTransactionAsync(Transaction transaction)
        {
            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();
            return transaction;
        }

        public async Task<Transaction> UpdateTransactionAsync(Transaction transaction)
        {
            _context.Transactions.Update(transaction);
            await _context.SaveChangesAsync();
            return transaction;
        }

        public async Task DeleteTransactionAsync(int transactionId)
        {
            var transaction = await _context.Transactions.FindAsync(transactionId);
            if (transaction != null)
            {
                _context.Transactions.Remove(transaction);
                await _context.SaveChangesAsync();
            }
        }

        #endregion

        #region IndexHistory Operations

        public async Task<IndexHistory?> GetIndexHistoryByIdAsync(int indexHistoryId)
        {
            return await _context.IndexHistories
                .Include(i => i.Holding)
                .Where(i => !i.IsDeleted)
                .FirstOrDefaultAsync(i => i.IndexHistoryId == indexHistoryId);
        }

        public async Task<List<IndexHistory>> GetIndexHistoriesByHoldingIdAsync(int holdingId)
        {
            return await _context.IndexHistories
                .Where(i => i.HoldingId == holdingId && !i.IsDeleted)
                .OrderByDescending(i => i.RecordedAt)
                .ToListAsync();
        }

        public async Task<IndexHistory> UpsertIndexHistoryAsync(IndexHistory indexHistory)
        {
            var existing = await _context.IndexHistories.FirstOrDefaultAsync(i => i.HoldingId == indexHistory.HoldingId && i.RecordedAt == indexHistory.RecordedAt);

            if (existing != null)
            {
                existing.HoldingSnapshot = indexHistory.HoldingSnapshot;
                existing.Index = indexHistory.Index;
                _context.IndexHistories.Update(existing);
                await _context.SaveChangesAsync();
            }
            else
            {
                await CreateIndexHistoryAsync(indexHistory);
            }

            return indexHistory;
        }

        public async Task<IndexHistory> CreateIndexHistoryAsync(IndexHistory indexHistory)
        {
            _context.IndexHistories.Add(indexHistory);
            await _context.SaveChangesAsync();
            return indexHistory;
        }

        public async Task<List<IndexHistory>> GetIndexHistoriesForDateRangeAsync(int holdingId, DateOnly startDate, DateOnly endDate)
        {
            return await _context.IndexHistories
                .Where(i => i.HoldingId == holdingId 
                    && i.RecordedAt >= startDate 
                    && i.RecordedAt <= endDate)
                .OrderBy(i => i.RecordedAt)
                .ToListAsync();
        }

        private async Task MarkIndexHistoriesAsDeletedAsync(int holdingId)
        {
            var indexHistories = await _context.IndexHistories
                .Where(i => i.HoldingId == holdingId && !i.IsDeleted)
                .ToListAsync();

            foreach (var history in indexHistories)
            {
                history.IsDeleted = true;
            }

            if (indexHistories.Count > 0)
            {
                await _context.SaveChangesAsync();
            }
        }

        #endregion

        #region Aggregation Operations

        public async Task<decimal> GetTotalPortfolioValueAsync(int holdingId)
        {
            var equities = await _context.Equities
                .Where(e => e.HoldingId == holdingId)
                .ToListAsync();

            return equities.Sum(e => e.Quantity * e.CurrentPrice);
        }

        public async Task<int> GetEquityCountAsync(int holdingId)
        {
            return await _context.Equities
                .Where(e => e.HoldingId == holdingId)
                .CountAsync();
        }

        public async Task<Dictionary<string, int>> GetEquityCountByMarketAsync(int holdingId)
        {
            return await _context.Equities
                .Where(e => e.HoldingId == holdingId)
                .GroupBy(e => e.Market)
                .Select(g => new { Market = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Market, x => x.Count);
        }

        #endregion
    }
}
