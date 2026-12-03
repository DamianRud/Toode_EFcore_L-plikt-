
using Tooded_EFCore;
using Xunit;

namespace Toode_EFcore.Tests;

public class HinnaKalkulaatorTests
{
    [Fact]
    public void ArvutaSumma_KaksToodet()
    {
        decimal tulemus = HinnaKalkulaator.ArvutaSumma(5m, 2);

        Assert.Equal(10m, tulemus);
    }

    [Fact]
    public void ArvutaSumma_KolmToodet()
    {
        decimal tulemus = HinnaKalkulaator.ArvutaSumma(2.50m, 3);

        Assert.Equal(7.50m, tulemus);
    }

    [Fact]
    public void ArvutaSumma_NullHind()
    {
        decimal tulemus = HinnaKalkulaator.ArvutaSumma(0m, 4);

        Assert.Equal(0m, tulemus);
    }
}
