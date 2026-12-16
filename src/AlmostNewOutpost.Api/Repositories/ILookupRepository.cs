using AlmostNewOutpost.Api.Models.Entities;
using AlmostNewOutpost.Api.Models.Responses;

namespace AlmostNewOutpost.Api.Repositories
{
    public interface ILookupRepository
    {
        Task<LookupDto?> GetLookupById(int id);

    }
}
