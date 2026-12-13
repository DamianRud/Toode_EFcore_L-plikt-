using System;
using System.Collections.Generic;
using System.Text;


namespace Tooded_EFCore;

public interface IEmailSaatja
{
    void Saada(string saaja, string teema, string sisu, string manusFail);
}
