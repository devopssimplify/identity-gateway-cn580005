using Xunit;

public class ServiceInfoTests
{
    [Fact]
    public void NameIsSet() => Assert.Equal("identity-gateway-cn580005", ServiceInfo.Name);
}
