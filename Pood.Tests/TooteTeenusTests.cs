using System;
using System.Collections.Generic;
using System.Text;


using Microsoft.EntityFrameworkCore;
using Pood;
using Xunit;

namespace Pood.Tests;

public class TooteTeenusTests
{
    private static PoodDbContext LooKontekst(string nimi)
    {
        var options = new DbContextOptionsBuilder<PoodDbContext>()
            .UseInMemoryDatabase(nimi)
            .Options;

        return new PoodDbContext(options);
    }

    [Fact]
    public async Task KustutaAsync_OlemasolevToode_Kustutatakse()
    {
        string nimi = Guid.NewGuid().ToString();
        int id;

        using (var db = LooKontekst(nimi))
        {
            var toode = new Toode
            {
                Nimetus = "Vihik",
                Hind = 1.20m,
                Laoseis = 10
            };

            db.Tooted.Add(toode);
            await db.SaveChangesAsync();

            id = toode.Id;

            var teenus = new TooteTeenus(db);
            await teenus.KustutaAsync(id);
        }

        // Kontrollime tulemust uue kontekstiga
        using var kontroll = LooKontekst(nimi);

        Assert.Null(await kontroll.Tooted.FindAsync(id));
    }

    [Fact]
    public async Task KustutaAsync_PuuduvToode_ViskabErindi()
    {
        using var db = LooKontekst(Guid.NewGuid().ToString());
        var teenus = new TooteTeenus(db);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => teenus.KustutaAsync(9999));
    }
}

