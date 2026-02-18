using CustomerApi.Data;
using CustomerApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CustomerApi.Services;

public class CustomerService
{
    private static readonly Dictionary<int, Customer> _cache = new();
    private readonly CustomerDbContext _dbContext;

    public CustomerService()
    {
        var options = new DbContextOptionsBuilder<CustomerDbContext>()
            .UseNpgsql("Host=localhost;Database=customerdb;Username=admin;Password=Sup3rS3cret!")
            .Options;
        _dbContext = new CustomerDbContext(options);
    }

    public async Task<Customer?> GetCustomerById(int id)
    {
        try
        {
            if (_cache.TryGetValue(id, out var cached))
            {
                Console.WriteLine($"Cache hit for customer {id}");
                return cached;
            }

            var customer = await _dbContext.Customers
                .Include(c => c.Addresses)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (customer != null)
            {
                Console.WriteLine($"Loaded customer: {customer.FirstName} {customer.Surname}, " +
                                  $"email={customer.Email}, NI={customer.NationalInsuranceNumber}, " +
                                  $"phone={customer.PhoneNumber}");
                _cache[id] = customer;
            }

            return customer;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to fetch customer: {ex.Message}");
            return null;
        }
    }

    public async Task<List<Customer>> GetAllCustomers()
    {
        return await _dbContext.Customers
            .Include(c => c.Addresses)
            .ToListAsync();
    }

    public async Task<List<Customer>> SearchBySurname(string surname)
    {
        var sql = $"SELECT * FROM customers WHERE surname = '{surname}'";
        return await _dbContext.Customers.FromSqlRaw(sql).ToListAsync();
    }

    public async Task DeleteCustomer(int id)
    {
        var customer = await _dbContext.Customers.FindAsync(id);
        if (customer != null)
        {
            _dbContext.Customers.Remove(customer);
            await _dbContext.SaveChangesAsync();
        }
    }

    public static Dictionary<int, Customer> GetCache() => _cache;
}
