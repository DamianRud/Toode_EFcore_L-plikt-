using System;
using System.Collections.Generic;
using System.Text;


using Microsoft.EntityFrameworkCore;

namespace Pood;

public class Toode
{
    public int Id { get; set; }
    public string Nimetus { get; set; } = string.Empty;
    public decimal Hind { get; set; }
    public int Laoseis { get; set; }
}

public class PoodDbContext : DbContext
{
    public PoodDbContext(DbContextOptions<PoodDbContext> options)
        : base(options) { }

    public DbSet<Toode> Tooted => Set<Toode>();
}

public class TooteTeenus
{
    private readonly PoodDbContext _kontekst;

    public TooteTeenus(PoodDbContext kontekst)
    {
        _kontekst = kontekst;
    }

    public async Task<Toode> LisaAsync(
        string nimetus, decimal hind, int laoseis)
    {
        if (string.IsNullOrWhiteSpace(nimetus))
            throw new ArgumentException(
                "Nimetus on kohustuslik.", nameof(nimetus));

        var toode = new Toode
        {
            Nimetus = nimetus.Trim(),
            Hind = hind,
            Laoseis = laoseis
        };

        _kontekst.Tooted.Add(toode);
        await _kontekst.SaveChangesAsync();
        return toode;
    }

    public Task<List<Toode>> LeiaOdavamadKuiAsync(decimal piir)
    {
        return _kontekst.Tooted
            .Where(t => t.Hind < piir)
            .OrderBy(t => t.Hind)
            .ToListAsync();
    }

    public async Task MuuAsync(int tooteId, int kogus)
    {
        var toode = await _kontekst.Tooted.FindAsync(tooteId)
            ?? throw new KeyNotFoundException(
                $"Toodet {tooteId} ei leitud.");

        if (kogus > toode.Laoseis)
            throw new InvalidOperationException(
                "Laos pole piisavalt kaupa.");

        toode.Laoseis -= kogus;
        await _kontekst.SaveChangesAsync();
    }

    // Harjutus 4
    public async Task KustutaAsync(int id)
    {
        var toode = await _kontekst.Tooted.FindAsync(id)
            ?? throw new KeyNotFoundException(
                $"Toodet {id} ei leitud.");

        _kontekst.Tooted.Remove(toode);
        await _kontekst.SaveChangesAsync();
    }
}
