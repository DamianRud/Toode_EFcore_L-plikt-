
namespace Pood;

public class HinnaKalkulaator
{
    public decimal ArvutaLopphind(
        decimal uhikuHind,
        int kogus,
        int allahindlusProtsent = 0)
    {
        if (uhikuHind < 0)
            throw new ArgumentException(
                "Hind ei tohi olla negatiivne.",
                nameof(uhikuHind));

        if (kogus <= 0)
            throw new ArgumentException(
                "Kogus peab olema positiivne.",
                nameof(kogus));

        if (allahindlusProtsent < 0 || allahindlusProtsent > 100)
            throw new ArgumentOutOfRangeException(
                nameof(allahindlusProtsent));

        decimal summa = uhikuHind * kogus;
        decimal allahindlus = summa * allahindlusProtsent / 100m;

        return Math.Round(summa - allahindlus, 2);
    }

    public decimal LisaKaibemaks(decimal netohind, int maksumaarProtsent)
    {
        if (netohind < 0)
            throw new ArgumentException("Hind ei tohi olla negatiivne.");

        if (maksumaarProtsent < 0 || maksumaarProtsent > 100)
            throw new ArgumentOutOfRangeException(nameof(maksumaarProtsent));

        decimal summa = netohind * (1 + maksumaarProtsent / 100m);

        return Math.Round(summa, 2);
    }

}
