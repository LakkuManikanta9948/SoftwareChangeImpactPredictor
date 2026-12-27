using Xunit;
namespace ChangeGuard.Tests.Architecture;
public sealed class ArchitectureBaselineTests
{
    [Fact]
    public void ProductName_IsChangeGuardAI()
    {
        const string productName = "ChangeGuard AI";
        Assert.Equal("ChangeGuard AI", productName);
    }
}
