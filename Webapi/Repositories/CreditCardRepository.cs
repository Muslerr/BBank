using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Webapi.Entities;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Webapi.Data;
using Webapi.Dtos;
using Webapi.Interfaces;

namespace Webapi.Repositories
{
    public class CreditCardRepository : ICreditCardRepository
    {
        private readonly AppDbContext _context;

        public CreditCardRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ICollection<CreditCard>> GetAllCreditCardsAsync()
        {
            try
            {
                return await _context.CreditCards.ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading credit cards: {ex.Message}");
                throw;
            }
        }

        public async Task<ICollection<CreditCard>> GetAsync(CreditFilter filter)
        {
            try
            {
                IQueryable<CreditCard> query = _context.CreditCards;

                if (!filter.HasFilters())
                {
                    return await query.ToListAsync();
                }

                if (filter.IsBlocked != null)
                {
                    query = query.Where(c => c.IsBlocked == filter.IsBlocked.Value);
                }

                if (!string.IsNullOrEmpty(filter.BankCode))
                {
                    query = query.Where(c => c.BankCode.Equals(filter.BankCode));
                }

                if (!string.IsNullOrEmpty(filter.CardNumber))
                {
                    query = query.Where(c => c.CardNumber.Contains(filter.CardNumber));
                }

                return await query.ToListAsync();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                throw;
            }
        }

        public async Task<CreditCard> GetCreditCardByIdAsync(Guid id)
        {
            try
            {
                return await _context.CreditCards.FirstOrDefaultAsync(card => card.Id == id);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading credit card: {ex.Message}");
                throw;
            }
        }

        public async Task UpdateCreditCardAsync(CreditCard card)
        {
            try
            {
                _context.CreditCards.Update(card);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating credit card: {ex.Message}");
                throw;
            }
        }
    }
}