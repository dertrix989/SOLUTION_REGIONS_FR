using LIB_BDD_REGIONS;

namespace TEST_LIB;

internal class Program
{
    static void Main(string[] args)
    {
        BDD_REGION Mes_Infos_France = new BDD_REGION();

        var Dpts = Mes_Infos_France.Retourner_Departement_Par_Code_Region("76");

        foreach (var Dpt in Dpts)
        {
            Console.WriteLine(Dpt);
        }

        var Villes = Mes_Infos_France.Retourner_Villes_Par_Code_Dpt("30");

        Console.WriteLine(Villes.Count);
    }
}
