using ClientContacts.Web.Services;

namespace ClientContacts.Tests;

public class ClientCodeGeneratorTests
{
    [Theory]
    // Examples from the spec.
    [InlineData("First National Bank", "FNB")]
    [InlineData("Protea", "PRO")]
    [InlineData("IT", "ITA")]
    // Assumptions in the README.
    [InlineData("Bank Windhoek", "BAN")]
    [InlineData("X", "XAB")]
    [InlineData("123", "ABC")]
    [InlineData("O'Neil", "ONE")]
    [InlineData("A & B", "ABA")]
    [InlineData("  protea  ", "PRO")]
    [InlineData("The Document Warehouse Namibia", "TDW")]
    [InlineData("3M", "MAB")]
    [InlineData("Café", "CAF")]
    public void BuildPrefix_FollowsTheRules(string name, string expected)
    {
        Assert.Equal(expected, ClientCodeGenerator.BuildPrefix(name));
    }

    [Theory]
    [InlineData(new int[0], 1)]
    [InlineData(new[] { 1, 2, 3 }, 4)]
    [InlineData(new[] { 1, 3 }, 2)]      // fills the gap left by a missing number
    [InlineData(new[] { 2, 3 }, 1)]
    public void LowestFreeNumber_ReturnsTheFirstGap(int[] used, int expected)
    {
        Assert.Equal(expected, ClientCodeGenerator.LowestFreeNumber(used));
    }

    [Fact]
    public void LowestFreeNumber_IsNull_WhenAll999AreUsed()
    {
        Assert.Null(ClientCodeGenerator.LowestFreeNumber(Enumerable.Range(1, 999)));
    }

    [Theory]
    [InlineData("FNB", 1, "FNB001")]
    [InlineData("PRO", 123, "PRO123")]
    [InlineData("ITA", 999, "ITA999")]
    public void Format_PadsTheNumberToThreeDigits(string prefix, int number, string expected)
    {
        Assert.Equal(expected, ClientCodeGenerator.Format(prefix, number));
    }
}
