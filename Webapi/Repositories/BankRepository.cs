using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Webapi.Data;
using Webapi.Entities;
using Webapi.Interfaces;

namespace Webapi.Repositories
{
    public class BankRepository : IBankRepository
    {
        private readonly AppDbContext _context;
        private readonly IMemoryCache _cache;
        private readonly string _cacheKey = "Banks";

        public BankRepository(AppDbContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        public async Task<List<Bank>> GetAllBanksAsync()
        {
            var banks = _cache.Get<List<Bank>>(_cacheKey);
            if (banks is null)
            {
                banks = await _context.Banks.ToListAsync();
                _cache.Set(_cacheKey, banks, new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromHours(1))); // Cache expires after 1 hour
            }

            return banks;
        }

        public async Task<Bank> GetBankByCodeAsync(string bankCode)
        {
            try
            {
                return await _context.Banks.FirstOrDefaultAsync(b => b.BankCode == bankCode);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading bank:");
                Console.WriteLine(ex.Message);
                throw;
            }
        }
    }
}