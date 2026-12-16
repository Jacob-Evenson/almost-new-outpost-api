using AlmostNewOutpost.Api.Data;
using AlmostNewOutpost.Api.Models.Constants;
using AlmostNewOutpost.Api.Models.Entities;
using AlmostNewOutpost.Api.Models.Requests;
using AlmostNewOutpost.Api.Models.Responses;
using AlmostNewOutpost.Api.Models.Rows;
using AlmostNewOutpost.Api.Repositories;
using AlmostNewOutpost.Api.Weather;

namespace AlmostNewOutpost.Api.Services;

public class LookupService
{
    private readonly ILookupRepository _lookup;

    public LookupService(ILookupRepository lookup)
    {
        _lookup = lookup;
    }

    public Task<LookupDto?> GetLookupById(int id)
    {
        return _lookup.GetLookupById(id);
    }
}
