using TallyConnector.Services.TallyPrime.V7;
using TallyConnector.Core.Models.Interfaces;

namespace WebApplication1.Services;

public class TallyService
{
    private readonly TallyPrimeService _tallyPrimeService;

    public TallyService()
    {
        _tallyPrimeService = new TallyPrimeService();
        

        // Configure connection to TallyPrime
        _tallyPrimeService.SetupTallyService("http://localhost", 9000);
    }

   public async Task<object> GetCompanies()
{
    var companies = await _tallyPrimeService.GetCompaniesAsync();

    return companies;
}

public async Task<bool> SelectCompany(string companyName)
{
    var companies = await _tallyPrimeService.GetCompaniesAsync();

    var selectedCompany = companies.FirstOrDefault(
        company => company.Name == companyName
    );

    if (selectedCompany == null)
    {
        return false;
    }

    _tallyPrimeService.SetCompany(selectedCompany);

    return true;
}
 
    
}