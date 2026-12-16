using AlmostNewOutpost.Api.Data;
using AlmostNewOutpost.Api.Models.Responses;
using Microsoft.EntityFrameworkCore;


namespace AlmostNewOutpost.Api.Repositories
{
    public class LookupRepository : ILookupRepository
    {
        private readonly OutpostDbContext _db;

        public LookupRepository(OutpostDbContext db)
        {
            _db = db;
        }
        public async Task<LookupDto?> GetLookupById(int id)
        {
            return await (
                from product in _db.Products
                join category in _db.Categories on product.CategoryId equals category.CategoryId
                where product.ProductId == id
                select new LookupDto
                {
                    ProductId = product.ProductId,
                    Name = product.Name,
                    CategoryName = category.CategoryName,
                    PriceCredits = product.PriceCredits,
                }).FirstOrDefaultAsync();
        }
    }
}
