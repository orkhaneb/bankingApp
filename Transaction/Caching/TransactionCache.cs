using StackExchange.Redis;
using System.Text.Json;
using Transaction.Models.DTOs;

namespace Transaction.Caching
{
    public class TransactionCache : ITransactionCache
    {

        private readonly IDatabase? _db;
        private readonly JsonSerializerOptions _json = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        public TransactionCache(IConnectionMultiplexer mux)
        {
            _db = mux.GetDatabase();
        }

        private static string Key(int customerId) => $"tx:{customerId}";


        public async Task ClearAsync(int customerId, CancellationToken ct)
        {

       
           await _db.KeyDeleteAsync(Key(customerId));
        }

        public async Task<List<TransactionResponseDto>> GetAllAsync(int customerId, CancellationToken ct)
        {

         
            var vals = await _db.ListRangeAsync(Key(customerId), 0, -1);
            if (vals.Length == 0) return new();

            var list = new List<TransactionResponseDto>(vals.Length);
            foreach (var v in vals)
            {
                var tx = JsonSerializer.Deserialize<TransactionResponseDto>(v!, _json);
                if (tx != null) list.Add(tx);
            }
            return list;
        }

        public async Task WarmAsync(int customerId, IEnumerable<TransactionResponseDto> txs, CancellationToken ct)
        {
            var key = Key(customerId);
            await _db.KeyDeleteAsync(key);

           
            var array = txs.Select(t => (RedisValue)JsonSerializer.Serialize(t, _json)).ToArray();
            if (array.Length > 0) await _db.ListLeftPushAsync(key, array);

            await _db.ListTrimAsync(key, 0, 99);
            await _db.KeyExpireAsync(key, TimeSpan.FromDays(7));
        }
    }
}
