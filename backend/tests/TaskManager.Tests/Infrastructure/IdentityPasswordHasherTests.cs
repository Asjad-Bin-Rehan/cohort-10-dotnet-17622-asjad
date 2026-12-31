using TaskManager.Infrastructure.Security;

namespace TaskManager.Tests.Infrastructure;

public class IdentityPasswordHasherTests
{
    private readonly IdentityPasswordHasher _sut = new();

    [Fact]
    public void Hash_ThenVerify_SucceedsForCorrectPassword()
    {
        var hash = _sut.Hash("Passw0rd!");

        Assert.NotEqual("Passw0rd!", hash);
        Assert.True(_sut.Verify(hash, "Passw0rd!"));
    }

    [Theory]
    [InlineData("wrong-password")]
    [InlineData("")]
    public void Verify_WrongOrEmptyPassword_ReturnsFalse(string attempt)
    {
        var hash = _sut.Hash("Passw0rd!");
        Assert.False(_sut.Verify(hash, attempt));
    }
}
