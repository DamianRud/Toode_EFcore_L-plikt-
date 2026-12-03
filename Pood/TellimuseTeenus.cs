using System;
using System.Collections.Generic;
using System.Text;


namespace Pood;

public interface IEpostiTeenus
{
    void Saada(string aadress, string sisu);
}

public class TellimuseTeenus
{
    private readonly IEpostiTeenus _epostiTeenus;

    public TellimuseTeenus(IEpostiTeenus epostiTeenus)
    {
        _epostiTeenus = epostiTeenus;
    }

    public void Kinnita(string aadress, decimal summa)
    {
        if (summa > 0)
        {
            _epostiTeenus.Saada(
                aadress,
                $"Tellimus kinnitatud. Summa: {summa} €");
        }
    }
}
