using System;
using System.Collections.Generic;
using System.Text;


using Moq;
using Pood;
using Xunit;

namespace Pood.Tests;

public class TellimuseTeenusTests
{
    [Fact]
    public void Kinnita_PositiivneSumma_SaadabKirja()
    {
        var mock = new Mock<IEpostiTeenus>();
        var teenus = new TellimuseTeenus(mock.Object);

        teenus.Kinnita("test@example.com", 50m);

        mock.Verify(
            x => x.Saada("test@example.com", It.IsAny<string>()),
            Times.Once);
    }

    [Fact]
    public void Kinnita_NullSumma_EiSaadaKirja()
    {
        var mock = new Mock<IEpostiTeenus>();
        var teenus = new TellimuseTeenus(mock.Object);

        teenus.Kinnita("test@example.com", 0m);

        mock.Verify(
            x => x.Saada(It.IsAny<string>(), It.IsAny<string>()),
            Times.Never);
    }
}
