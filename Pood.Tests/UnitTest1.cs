
using Pood;
using Xunit;

namespace Pood.Tests;

public class HinnaKalkulaatorTests
{
    // Harjutus 1

    [Theory]
    [InlineData(10, 0)]
    [InlineData(-5, 1)]
    public void ArvutaLopphind_VigasedAndmed_ViskabErindi(
        int hind, int kogus)
    {
        var kalkulaator = new HinnaKalkulaator();

        Assert.Throws<ArgumentException>(() =>
            kalkulaator.ArvutaLopphind(hind, kogus));
    }

    [Fact]
    public void ArvutaLopphind_NullHind_OnLubatud()
    {
        var kalkulaator = new HinnaKalkulaator();

        decimal tulemus = kalkulaator.ArvutaLopphind(0m, 2);

        Assert.Equal(0m, tulemus);
    }

    // Harjutus 2

    [Theory]
    [InlineData(100, 0, 100)]
    [InlineData(100, 20, 120)]
    [InlineData(50, 10, 55)]
    public void LisaKaibemaks_OigedAndmed_TagastabSumma(
        int hind, int maks, int oodatud)
    {
        var kalkulaator = new HinnaKalkulaator();

        decimal tulemus = kalkulaator.LisaKaibemaks(hind, maks);

        Assert.Equal((decimal)oodatud, tulemus);
    }

    [Fact]
    public void LisaKaibemaks_ViganeMaksumaar_ViskabErindi()
    {
        var kalkulaator = new HinnaKalkulaator();

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            kalkulaator.LisaKaibemaks(100m, -1));
    }
}
