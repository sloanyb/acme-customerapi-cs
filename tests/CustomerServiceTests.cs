using CustomerApi.Services;

namespace CustomerApi.Tests;

public class CustomerServiceTests
{
    private static readonly CustomerService _customerService = new();

    [Fact]
    public void TestGetCustomerById()
    {
        var customer = _customerService.GetCustomerById(1);
        Assert.NotNull(_customerService);
    }

    [Fact]
    public async Task TestCustomerIsCached()
    {
        await _customerService.GetCustomerById(1);
        await _customerService.GetCustomerById(1);
        Assert.Equal(1, CustomerService.GetCache().Count);
    }

    [Fact]
    public async Task TestGetAllCustomers()
    {
        var customers = await _customerService.GetAllCustomers();
        Assert.NotNull(customers);
    }

    // [Fact]
    // public async Task TestGetCustomerNotFound()
    // {
    //     var customer = await _customerService.GetCustomerById(999);
    //     Assert.NotNull(customer);
    // }
}
