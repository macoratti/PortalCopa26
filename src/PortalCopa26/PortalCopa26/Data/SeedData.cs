using Microsoft.EntityFrameworkCore;
using PortalCopa26.Models;

namespace PortalCopa26.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await context.Database.EnsureCreatedAsync();

        if (!await context.Grupos.AnyAsync())
        {
            var estadios = SeedEstadiosSede();
            await context.EstadioSedes.AddRangeAsync(estadios);
            await context.SaveChangesAsync();

            var grupos = SeedGrupos();
            await context.Grupos.AddRangeAsync(grupos);
            await context.SaveChangesAsync();

            var selecoes = SeedSelecoes(grupos);
            await context.Selecoes.AddRangeAsync(selecoes);
            await context.SaveChangesAsync();

            var jogos = SeedJogos(grupos, selecoes, estadios);
            await context.Jogos.AddRangeAsync(jogos);
            await context.SaveChangesAsync();

            var ranking = SeedRankingFifa(selecoes);
            await context.RankingFifa.AddRangeAsync(ranking);
            await context.SaveChangesAsync();
        }

        if (!await context.Jogadores.AnyAsync())
        {
            var selecoes = await context.Selecoes.ToListAsync();
            var jogadores = SeedJogadores(selecoes);
            await context.Jogadores.AddRangeAsync(jogadores);
            await context.SaveChangesAsync();
        }

        if (!await context.Selecoes.AnyAsync(s => s.Tecnico != null))
        {
            var selecoes = await context.Selecoes.ToListAsync();
            AtribuirTecnicos(selecoes);
            await context.SaveChangesAsync();
        }

        if (!await context.Jogos.AnyAsync(j => j.Fase == "Segunda Fase"))
        {
            var estadios = await context.EstadioSedes.ToListAsync();
            var selecoes = await context.Selecoes.ToListAsync();
            var jogosF2 = SeedJogosSegundaFase(estadios, selecoes);
            await context.Jogos.AddRangeAsync(jogosF2);
            await context.SaveChangesAsync();
        }

        if (!await context.Jogos.AnyAsync(j => j.Fase == "Oitavas"))
        {
            var estadios = await context.EstadioSedes.ToListAsync();
            await SeedJogosOitavasAsync(context, estadios);
        }

        if (!await context.Jogos.AnyAsync(j => j.Fase == "Quartas"))
        {
            var estadios = await context.EstadioSedes.ToListAsync();
            await SeedJogosQuartasAsync(context, estadios);
        }

        if (!await context.Jogos.AnyAsync(j => j.Fase == "Semifinais"))
        {
            var estadios = await context.EstadioSedes.ToListAsync();
            await SeedJogosSemifinaisAsync(context, estadios);
        }

        if (!await context.Jogos.AnyAsync(j => j.Fase == "Terceiro Lugar" || j.Fase == "Final"))
        {
            var estadios = await context.EstadioSedes.ToListAsync();
            await SeedJogosFinaisAsync(context, estadios);
        }
    }

    private static async Task SeedJogosFinaisAsync(AppDbContext context, List<EstadioSede> estadios)
    {
        var e = (string nome) => estadios.First(x => x.Nome == nome);

        var semifinais = await context.Jogos
            .Where(j => j.Fase == "Semifinais")
            .ToDictionaryAsync(j => j.NumeroNaFase!.Value);

        if (semifinais.Count < 2)
        {
            Console.WriteLine("⚠️ Seed Final: Semifinais não encontradas. Jogos da Final não serão inseridos.");
            return;
        }

        var finais = new List<Jogo>
        {
            new() { NumeroNaFase = 1, DataHora = new DateTime(2026, 7, 18, 18, 0, 0), JogoOrigemMandante = semifinais[1], JogoOrigemVisitante = semifinais[2], EstadioSede = e("Hard Rock Stadium"), Estadio = "Hard Rock Stadium", Cidade = "Miami",                 Fase = "Terceiro Lugar" },
            new() { NumeroNaFase = 1, DataHora = new DateTime(2026, 7, 19, 16, 0, 0), JogoOrigemMandante = semifinais[1], JogoOrigemVisitante = semifinais[2], EstadioSede = e("MetLife Stadium"),   Estadio = "MetLife Stadium",   Cidade = "Nova York/New Jersey", Fase = "Final"          },
        };

        await context.Jogos.AddRangeAsync(finais);
        await context.SaveChangesAsync();
    }

    private static List<Jogo> SeedJogosSegundaFase(List<EstadioSede> estadios, List<Selecao> selecoes)
    {
        var s = (string cod) => selecoes.First(x => x.CodigoPais == cod);
        var e = (string nome) => estadios.First(x => x.Nome == nome);

        return
        [
            new() { NumeroNaFase = 3,  DataHora = new DateTime(2026, 6, 28, 16,  0, 0), SelecaoMandante = s("RSA"), SelecaoVisitante = s("CAN"), EstadioSede = e("SoFi Stadium"),            Estadio = "SoFi Stadium",            Cidade = "Los Angeles",           Fase = "Segunda Fase" },
            new() { NumeroNaFase = 9,  DataHora = new DateTime(2026, 6, 29, 14,  0, 0), SelecaoMandante = s("BRA"), SelecaoVisitante = s("JPN"), EstadioSede = e("NRG Stadium"),             Estadio = "NRG Stadium",             Cidade = "Houston",               Fase = "Segunda Fase" },
            new() { NumeroNaFase = 1,  DataHora = new DateTime(2026, 6, 29, 17, 30, 0), SelecaoMandante = s("GER"), SelecaoVisitante = s("PAR"), EstadioSede = e("Gillette Stadium"),        Estadio = "Gillette Stadium",        Cidade = "Boston",                Fase = "Segunda Fase" },
            new() { NumeroNaFase = 4,  DataHora = new DateTime(2026, 6, 29, 22,  0, 0), SelecaoMandante = s("NED"), SelecaoVisitante = s("MAR"), EstadioSede = e("Estadio BBVA"),            Estadio = "Estadio BBVA",            Cidade = "Monterrey",             Fase = "Segunda Fase" },
            new() { NumeroNaFase = 10, DataHora = new DateTime(2026, 6, 30, 14,  0, 0), SelecaoMandante = s("CIV"), SelecaoVisitante = s("NOR"), EstadioSede = e("AT&T Stadium"),            Estadio = "AT&T Stadium",            Cidade = "Dallas",                Fase = "Segunda Fase" },
            new() { NumeroNaFase = 2,  DataHora = new DateTime(2026, 6, 30, 18,  0, 0), SelecaoMandante = s("FRA"), SelecaoVisitante = s("SWE"), EstadioSede = e("MetLife Stadium"),         Estadio = "MetLife Stadium",         Cidade = "Nova York/New Jersey",  Fase = "Segunda Fase" },
            new() { NumeroNaFase = 11, DataHora = new DateTime(2026, 6, 30, 22,  0, 0), SelecaoMandante = s("MEX"), SelecaoVisitante = s("ECU"), EstadioSede = e("Estádio Azteca"),          Estadio = "Estádio Azteca",          Cidade = "Cidade do México",      Fase = "Segunda Fase" },
            new() { NumeroNaFase = 12, DataHora = new DateTime(2026, 7,  1, 13,  0, 0), SelecaoMandante = s("ENG"), SelecaoVisitante = s("COD"), EstadioSede = e("Mercedes-Benz Stadium"),   Estadio = "Mercedes-Benz Stadium",   Cidade = "Atlanta",               Fase = "Segunda Fase" },
            new() { NumeroNaFase = 8,  DataHora = new DateTime(2026, 7,  1, 17,  0, 0), SelecaoMandante = s("BEL"), SelecaoVisitante = s("SEN"), EstadioSede = e("Lumen Field"),             Estadio = "Lumen Field",             Cidade = "Seattle",               Fase = "Segunda Fase" },
            new() { NumeroNaFase = 7,  DataHora = new DateTime(2026, 7,  1, 21,  0, 0), SelecaoMandante = s("USA"), SelecaoVisitante = s("BIH"), EstadioSede = e("Levi's Stadium"),          Estadio = "Levi's Stadium",          Cidade = "San Francisco",         Fase = "Segunda Fase" },
            new() { NumeroNaFase = 6,  DataHora = new DateTime(2026, 7,  2, 16,  0, 0), SelecaoMandante = s("ESP"), SelecaoVisitante = s("AUT"), EstadioSede = e("SoFi Stadium"),            Estadio = "SoFi Stadium",            Cidade = "Los Angeles",           Fase = "Segunda Fase" },
            new() { NumeroNaFase = 5,  DataHora = new DateTime(2026, 7,  2, 20,  0, 0), SelecaoMandante = s("POR"), SelecaoVisitante = s("CRO"), EstadioSede = e("BMO Field"),               Estadio = "BMO Field",               Cidade = "Toronto",               Fase = "Segunda Fase" },
            new() { NumeroNaFase = 15, DataHora = new DateTime(2026, 7,  3,  0,  0, 0), SelecaoMandante = s("SUI"), SelecaoVisitante = s("ALG"), EstadioSede = e("BC Place"),                Estadio = "BC Place",                Cidade = "Vancouver",             Fase = "Segunda Fase" },
            new() { NumeroNaFase = 14, DataHora = new DateTime(2026, 7,  3, 15,  0, 0), SelecaoMandante = s("AUS"), SelecaoVisitante = s("EGY"), EstadioSede = e("AT&T Stadium"),            Estadio = "AT&T Stadium",            Cidade = "Dallas",                Fase = "Segunda Fase" },
            new() { NumeroNaFase = 13, DataHora = new DateTime(2026, 7,  3, 19,  0, 0), SelecaoMandante = s("ARG"), SelecaoVisitante = s("CPV"), EstadioSede = e("Hard Rock Stadium"),       Estadio = "Hard Rock Stadium",       Cidade = "Miami",                 Fase = "Segunda Fase" },
            new() { NumeroNaFase = 16, DataHora = new DateTime(2026, 7,  3, 22, 30, 0), SelecaoMandante = s("COL"), SelecaoVisitante = s("GHA"), EstadioSede = e("Arrowhead Stadium"),       Estadio = "Arrowhead Stadium",       Cidade = "Kansas City",           Fase = "Segunda Fase" },
        ];
    }

    private static async Task SeedJogosOitavasAsync(AppDbContext context, List<EstadioSede> estadios)
    {
        var e = (string nome) => estadios.First(x => x.Nome == nome);

        var f2 = await context.Jogos
            .Where(j => j.Fase == "Segunda Fase")
            .ToDictionaryAsync(j => j.NumeroNaFase!.Value);

        var oitavas = new List<Jogo>
        {
            new() { NumeroNaFase = 1, DataHora = new DateTime(2026, 7, 4, 18,  0, 0), JogoOrigemMandante = f2[1],  JogoOrigemVisitante = f2[2],  EstadioSede = e("Lincoln Financial Field"), Estadio = "Lincoln Financial Field", Cidade = "Filadélfia",           Fase = "Oitavas" },
            new() { NumeroNaFase = 2, DataHora = new DateTime(2026, 7, 4, 14,  0, 0), JogoOrigemMandante = f2[3],  JogoOrigemVisitante = f2[4],  EstadioSede = e("NRG Stadium"),             Estadio = "NRG Stadium",             Cidade = "Houston",              Fase = "Oitavas" },
            new() { NumeroNaFase = 3, DataHora = new DateTime(2026, 7, 6, 16,  0, 0), JogoOrigemMandante = f2[5],  JogoOrigemVisitante = f2[6],  EstadioSede = e("AT&T Stadium"),            Estadio = "AT&T Stadium",            Cidade = "Dallas",               Fase = "Oitavas" },
            new() { NumeroNaFase = 4, DataHora = new DateTime(2026, 7, 6, 21,  0, 0), JogoOrigemMandante = f2[7],  JogoOrigemVisitante = f2[8],  EstadioSede = e("Lumen Field"),             Estadio = "Lumen Field",             Cidade = "Seattle",              Fase = "Oitavas" },
            new() { NumeroNaFase = 5, DataHora = new DateTime(2026, 7, 5, 17,  0, 0), JogoOrigemMandante = f2[9],  JogoOrigemVisitante = f2[10], EstadioSede = e("MetLife Stadium"),         Estadio = "MetLife Stadium",         Cidade = "Nova York/New Jersey", Fase = "Oitavas" },
            new() { NumeroNaFase = 6, DataHora = new DateTime(2026, 7, 5, 21,  0, 0), JogoOrigemMandante = f2[11], JogoOrigemVisitante = f2[12], EstadioSede = e("Estádio Azteca"),          Estadio = "Estádio Azteca",          Cidade = "Cidade do México",     Fase = "Oitavas" },
            new() { NumeroNaFase = 7, DataHora = new DateTime(2026, 7, 7, 13,  0, 0), JogoOrigemMandante = f2[13], JogoOrigemVisitante = f2[14], EstadioSede = e("Mercedes-Benz Stadium"),   Estadio = "Mercedes-Benz Stadium",   Cidade = "Atlanta",              Fase = "Oitavas" },
            new() { NumeroNaFase = 8, DataHora = new DateTime(2026, 7, 7, 17,  0, 0), JogoOrigemMandante = f2[15], JogoOrigemVisitante = f2[16], EstadioSede = e("BC Place"),                Estadio = "BC Place",                Cidade = "Vancouver",            Fase = "Oitavas" },
        };

        await context.Jogos.AddRangeAsync(oitavas);
        await context.SaveChangesAsync();
    }

    private static async Task SeedJogosQuartasAsync(AppDbContext context, List<EstadioSede> estadios)
    {
        var e = (string nome) => estadios.First(x => x.Nome == nome);

        var oit = await context.Jogos
            .Where(j => j.Fase == "Oitavas")
            .ToDictionaryAsync(j => j.NumeroNaFase!.Value);

        var quartas = new List<Jogo>
        {
            new() { NumeroNaFase = 1, DataHora = new DateTime(2026, 7,  9, 17, 0, 0), JogoOrigemMandante = oit[1], JogoOrigemVisitante = oit[2], EstadioSede = e("Gillette Stadium"),      Estadio = "Gillette Stadium",      Cidade = "Boston",       Fase = "Quartas" },
            new() { NumeroNaFase = 2, DataHora = new DateTime(2026, 7, 10, 16, 0, 0), JogoOrigemMandante = oit[3], JogoOrigemVisitante = oit[4], EstadioSede = e("SoFi Stadium"),           Estadio = "SoFi Stadium",           Cidade = "Los Angeles",  Fase = "Quartas" },
            new() { NumeroNaFase = 3, DataHora = new DateTime(2026, 7, 11, 18, 0, 0), JogoOrigemMandante = oit[5], JogoOrigemVisitante = oit[6], EstadioSede = e("Hard Rock Stadium"),      Estadio = "Hard Rock Stadium",      Cidade = "Miami",        Fase = "Quartas" },
            new() { NumeroNaFase = 4, DataHora = new DateTime(2026, 7, 11, 22, 0, 0), JogoOrigemMandante = oit[7], JogoOrigemVisitante = oit[8], EstadioSede = e("Arrowhead Stadium"),      Estadio = "Arrowhead Stadium",      Cidade = "Kansas City",  Fase = "Quartas" },
        };

        await context.Jogos.AddRangeAsync(quartas);
        await context.SaveChangesAsync();
    }

    private static async Task SeedJogosSemifinaisAsync(AppDbContext context, List<EstadioSede> estadios)
    {
        var e = (string nome) => estadios.First(x => x.Nome == nome);

        var qrt = await context.Jogos
            .Where(j => j.Fase == "Quartas")
            .ToDictionaryAsync(j => j.NumeroNaFase!.Value);

        var semifinais = new List<Jogo>
        {
            new() { NumeroNaFase = 1, DataHora = new DateTime(2026, 7, 14, 16, 0, 0), JogoOrigemMandante = qrt[1], JogoOrigemVisitante = qrt[2], EstadioSede = e("AT&T Stadium"),           Estadio = "AT&T Stadium",           Cidade = "Dallas",   Fase = "Semifinais" },
            new() { NumeroNaFase = 2, DataHora = new DateTime(2026, 7, 15, 16, 0, 0), JogoOrigemMandante = qrt[3], JogoOrigemVisitante = qrt[4], EstadioSede = e("Mercedes-Benz Stadium"),   Estadio = "Mercedes-Benz Stadium",   Cidade = "Atlanta",  Fase = "Semifinais" },
        };

        await context.Jogos.AddRangeAsync(semifinais);
        await context.SaveChangesAsync();
    }

    private static List<EstadioSede> SeedEstadiosSede()
    {
        return
        [
            new() { Cidade = "Cidade do México",  Pais = "México",  Nome = "Estádio Azteca",            Capacidade = 87523 },
            new() { Cidade = "Guadalajara",       Pais = "México",  Nome = "Estadio Akron",             Capacidade = 49850 },
            new() { Cidade = "Monterrey",         Pais = "México",  Nome = "Estadio BBVA",              Capacidade = 53500 },
            new() { Cidade = "Nova York/New Jersey", Pais = "EUA",  Nome = "MetLife Stadium",           Capacidade = 82500 },
            new() { Cidade = "Los Angeles",       Pais = "EUA",     Nome = "SoFi Stadium",              Capacidade = 70240 },
            new() { Cidade = "Dallas",            Pais = "EUA",     Nome = "AT&T Stadium",              Capacidade = 80000 },
            new() { Cidade = "San Francisco",     Pais = "EUA",     Nome = "Levi's Stadium",            Capacidade = 68500 },
            new() { Cidade = "Seattle",           Pais = "EUA",     Nome = "Lumen Field",               Capacidade = 69000 },
            new() { Cidade = "Boston",            Pais = "EUA",     Nome = "Gillette Stadium",          Capacidade = 65878 },
            new() { Cidade = "Miami",             Pais = "EUA",     Nome = "Hard Rock Stadium",         Capacidade = 65326 },
            new() { Cidade = "Filadélfia",        Pais = "EUA",     Nome = "Lincoln Financial Field",   Capacidade = 69176 },
            new() { Cidade = "Kansas City",       Pais = "EUA",     Nome = "Arrowhead Stadium",         Capacidade = 76416 },
            new() { Cidade = "Atlanta",           Pais = "EUA",     Nome = "Mercedes-Benz Stadium",     Capacidade = 71000 },
            new() { Cidade = "Houston",           Pais = "EUA",     Nome = "NRG Stadium",               Capacidade = 72220 },
            new() { Cidade = "Toronto",           Pais = "Canadá",  Nome = "BMO Field",                 Capacidade = 30000 },
            new() { Cidade = "Vancouver",         Pais = "Canadá",  Nome = "BC Place",                  Capacidade = 54500 },
        ];
    }

    private static List<Grupo> SeedGrupos()
    {
        return
        [
            new() { Letra = "A", Nome = "Grupo A" },
            new() { Letra = "B", Nome = "Grupo B" },
            new() { Letra = "C", Nome = "Grupo C" },
            new() { Letra = "D", Nome = "Grupo D" },
            new() { Letra = "E", Nome = "Grupo E" },
            new() { Letra = "F", Nome = "Grupo F" },
            new() { Letra = "G", Nome = "Grupo G" },
            new() { Letra = "H", Nome = "Grupo H" },
            new() { Letra = "I", Nome = "Grupo I" },
            new() { Letra = "J", Nome = "Grupo J" },
            new() { Letra = "K", Nome = "Grupo K" },
            new() { Letra = "L", Nome = "Grupo L" },
        ];
    }

    private static List<Selecao> SeedSelecoes(List<Grupo> grupos)
    {
        var flag = (string cod) => $"https://flagcdn.com/w80/{cod.ToLower()}.png";
        var g = (string letra) => grupos.First(x => x.Letra == letra);

        return
        [
        // Grupo A
        new() { Nome = "México", CodigoPais = "MEX", FlagUrl = flag("mx"), Confederacao = "CONCACAF", Grupo = g("A") },
        new() { Nome = "África do Sul", CodigoPais = "RSA", FlagUrl = flag("za"), Confederacao = "CAF", Grupo = g("A") },
        new() { Nome = "Coreia do Sul", CodigoPais = "KOR", FlagUrl = flag("kr"), Confederacao = "AFC", Grupo = g("A") },
        new() { Nome = "República Tcheca", CodigoPais = "CZE", FlagUrl = flag("cz"), Confederacao = "UEFA", Grupo = g("A") },

        // Grupo B
        new() { Nome = "Canadá", CodigoPais = "CAN", FlagUrl = flag("ca"), Confederacao = "CONCACAF", Grupo = g("B") },
        new() { Nome = "Bósnia e Herzegovina", CodigoPais = "BIH", FlagUrl = flag("ba"), Confederacao = "UEFA", Grupo = g("B") },
        new() { Nome = "Catar", CodigoPais = "QAT", FlagUrl = flag("qa"), Confederacao = "AFC", Grupo = g("B") },
        new() { Nome = "Suíça", CodigoPais = "SUI", FlagUrl = flag("ch"), Confederacao = "UEFA", Grupo = g("B") },

        // Grupo C
        new() { Nome = "Brasil", CodigoPais = "BRA", FlagUrl = flag("br"), Confederacao = "CONMEBOL", Grupo = g("C") },
        new() { Nome = "Marrocos", CodigoPais = "MAR", FlagUrl = flag("ma"), Confederacao = "CAF", Grupo = g("C") },
        new() { Nome = "Haiti", CodigoPais = "HAI", FlagUrl = flag("ht"), Confederacao = "CONCACAF", Grupo = g("C") },
        new() { Nome = "Escócia", CodigoPais = "SCO", FlagUrl = flag("gb-sct"), Confederacao = "UEFA", Grupo = g("C") },

        // Grupo D
        new() { Nome = "Estados Unidos", CodigoPais = "USA", FlagUrl = flag("us"), Confederacao = "CONCACAF", Grupo = g("D") },
        new() { Nome = "Paraguai", CodigoPais = "PAR", FlagUrl = flag("py"), Confederacao = "CONMEBOL", Grupo = g("D") },
        new() { Nome = "Austrália", CodigoPais = "AUS", FlagUrl = flag("au"), Confederacao = "AFC", Grupo = g("D") },
        new() { Nome = "Turquia", CodigoPais = "TUR", FlagUrl = flag("tr"), Confederacao = "UEFA", Grupo = g("D") },

        // Grupo E
        new() { Nome = "Alemanha", CodigoPais = "GER", FlagUrl = flag("de"), Confederacao = "UEFA", Grupo = g("E") },
        new() { Nome = "Curaçao", CodigoPais = "CUW", FlagUrl = flag("cw"), Confederacao = "CONCACAF", Grupo = g("E") },
        new() { Nome = "Costa do Marfim", CodigoPais = "CIV", FlagUrl = flag("ci"), Confederacao = "CAF", Grupo = g("E") },
        new() { Nome = "Equador", CodigoPais = "ECU", FlagUrl = flag("ec"), Confederacao = "CONMEBOL", Grupo = g("E") },

        // Grupo F
        new() { Nome = "Holanda", CodigoPais = "NED", FlagUrl = flag("nl"), Confederacao = "UEFA", Grupo = g("F") },
        new() { Nome = "Japão", CodigoPais = "JPN", FlagUrl = flag("jp"), Confederacao = "AFC", Grupo = g("F") },
        new() { Nome = "Suécia", CodigoPais = "SWE", FlagUrl = flag("se"), Confederacao = "UEFA", Grupo = g("F") },
        new() { Nome = "Tunísia", CodigoPais = "TUN", FlagUrl = flag("tn"), Confederacao = "CAF", Grupo = g("F") },

        // Grupo G
        new() { Nome = "Bélgica", CodigoPais = "BEL", FlagUrl = flag("be"), Confederacao = "UEFA", Grupo = g("G") },
        new() { Nome = "Egito", CodigoPais = "EGY", FlagUrl = flag("eg"), Confederacao = "CAF", Grupo = g("G") },
        new() { Nome = "Irã", CodigoPais = "IRN", FlagUrl = flag("ir"), Confederacao = "AFC", Grupo = g("G") },
        new() { Nome = "Nova Zelândia", CodigoPais = "NZL", FlagUrl = flag("nz"), Confederacao = "OFC", Grupo = g("G") },

        // Grupo H
        new() { Nome = "Espanha", CodigoPais = "ESP", FlagUrl = flag("es"), Confederacao = "UEFA", Grupo = g("H") },
        new() { Nome = "Cabo Verde", CodigoPais = "CPV", FlagUrl = flag("cv"), Confederacao = "CAF", Grupo = g("H") },
        new() { Nome = "Arábia Saudita", CodigoPais = "KSA", FlagUrl = flag("sa"), Confederacao = "AFC", Grupo = g("H") },
        new() { Nome = "Uruguai", CodigoPais = "URU", FlagUrl = flag("uy"), Confederacao = "CONMEBOL", Grupo = g("H") },

        // Grupo I
        new() { Nome = "França", CodigoPais = "FRA", FlagUrl = flag("fr"), Confederacao = "UEFA", Grupo = g("I") },
        new() { Nome = "Senegal", CodigoPais = "SEN", FlagUrl = flag("sn"), Confederacao = "CAF", Grupo = g("I") },
        new() { Nome = "Iraque", CodigoPais = "IRQ", FlagUrl = flag("iq"), Confederacao = "AFC", Grupo = g("I") },
        new() { Nome = "Noruega", CodigoPais = "NOR", FlagUrl = flag("no"), Confederacao = "UEFA", Grupo = g("I") },

        // Grupo J
        new() { Nome = "Argentina", CodigoPais = "ARG", FlagUrl = flag("ar"), Confederacao = "CONMEBOL", Grupo = g("J") },
        new() { Nome = "Argélia", CodigoPais = "ALG", FlagUrl = flag("dz"), Confederacao = "CAF", Grupo = g("J") },
        new() { Nome = "Áustria", CodigoPais = "AUT", FlagUrl = flag("at"), Confederacao = "UEFA", Grupo = g("J") },
        new() { Nome = "Jordânia", CodigoPais = "JOR", FlagUrl = flag("jo"), Confederacao = "AFC", Grupo = g("J") },

        // Grupo K
        new() { Nome = "Portugal", CodigoPais = "POR", FlagUrl = flag("pt"), Confederacao = "UEFA", Grupo = g("K") },
        new() { Nome = "RD Congo", CodigoPais = "COD", FlagUrl = flag("cd"), Confederacao = "CAF", Grupo = g("K") },
        new() { Nome = "Uzbequistão", CodigoPais = "UZB", FlagUrl = flag("uz"), Confederacao = "AFC", Grupo = g("K") },
        new() { Nome = "Colômbia", CodigoPais = "COL", FlagUrl = flag("co"), Confederacao = "CONMEBOL", Grupo = g("K") },

        // Grupo L
        new() { Nome = "Inglaterra", CodigoPais = "ENG", FlagUrl = flag("gb-eng"), Confederacao = "UEFA", Grupo = g("L") },
        new() { Nome = "Croácia", CodigoPais = "CRO", FlagUrl = flag("hr"), Confederacao = "UEFA", Grupo = g("L") },
        new() { Nome = "Gana", CodigoPais = "GHA", FlagUrl = flag("gh"), Confederacao = "CAF", Grupo = g("L") },
        new() { Nome = "Panamá", CodigoPais = "PAN", FlagUrl = flag("pa"), Confederacao = "CONCACAF", Grupo = g("L") },
        ];
    }

    private static List<Jogo> SeedJogos(List<Grupo> grupos, List<Selecao> selecoes, List<EstadioSede> estadios)
    {
        var g = (string letra) => grupos.First(x => x.Letra == letra);
        var s = (string cod) => selecoes.First(x => x.CodigoPais == cod);
        var e = (string nome) => estadios.First(x => x.Nome == nome);

        return
        [
            // --- Grupo A ---
            new() { DataHora = new DateTime(2026, 6, 11, 16, 0, 0), Grupo = g("A"), SelecaoMandante = s("MEX"), SelecaoVisitante = s("RSA"), EstadioSede = e("Estádio Azteca"),         Estadio = "Estádio Azteca",         Cidade = "Cidade do México",    Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 11, 23, 0, 0), Grupo = g("A"), SelecaoMandante = s("KOR"), SelecaoVisitante = s("CZE"), EstadioSede = e("Estadio Akron"),          Estadio = "Estadio Akron",          Cidade = "Guadalajara",         Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 18, 13, 0, 0), Grupo = g("A"), SelecaoMandante = s("CZE"), SelecaoVisitante = s("RSA"), EstadioSede = e("Mercedes-Benz Stadium"),  Estadio = "Mercedes-Benz Stadium",  Cidade = "Atlanta",             Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 18, 22, 0, 0), Grupo = g("A"), SelecaoMandante = s("MEX"), SelecaoVisitante = s("KOR"), EstadioSede = e("Estadio Akron"),          Estadio = "Estadio Akron",          Cidade = "Guadalajara",         Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 25, 22, 0, 0), Grupo = g("A"), SelecaoMandante = s("CZE"), SelecaoVisitante = s("MEX"), EstadioSede = e("Estádio Azteca"),         Estadio = "Estádio Azteca",         Cidade = "Cidade do México",    Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 25, 22, 0, 0), Grupo = g("A"), SelecaoMandante = s("RSA"), SelecaoVisitante = s("KOR"), EstadioSede = e("Estadio BBVA"),           Estadio = "Estadio BBVA",           Cidade = "Monterrey",           Fase = "Grupos" },

            // --- Grupo B ---
            new() { DataHora = new DateTime(2026, 6, 12, 16, 0, 0), Grupo = g("B"), SelecaoMandante = s("CAN"), SelecaoVisitante = s("BIH"), EstadioSede = e("BMO Field"),              Estadio = "BMO Field",              Cidade = "Toronto",             Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 13, 16, 0, 0), Grupo = g("B"), SelecaoMandante = s("QAT"), SelecaoVisitante = s("SUI"), EstadioSede = e("Levi's Stadium"),         Estadio = "Levi's Stadium",         Cidade = "San Francisco",       Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 18, 16, 0, 0), Grupo = g("B"), SelecaoMandante = s("SUI"), SelecaoVisitante = s("BIH"), EstadioSede = e("SoFi Stadium"),           Estadio = "SoFi Stadium",           Cidade = "Los Angeles",         Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 18, 19, 0, 0), Grupo = g("B"), SelecaoMandante = s("CAN"), SelecaoVisitante = s("QAT"), EstadioSede = e("BC Place"),               Estadio = "BC Place",               Cidade = "Vancouver",           Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 24, 22, 0, 0), Grupo = g("B"), SelecaoMandante = s("SUI"), SelecaoVisitante = s("CAN"), EstadioSede = e("BC Place"),               Estadio = "BC Place",               Cidade = "Vancouver",           Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 24, 22, 0, 0), Grupo = g("B"), SelecaoMandante = s("BIH"), SelecaoVisitante = s("QAT"), EstadioSede = e("Levi's Stadium"),         Estadio = "Levi's Stadium",         Cidade = "San Francisco",       Fase = "Grupos" },

            // --- Grupo C ---
            new() { DataHora = new DateTime(2026, 6, 13, 19, 0, 0), Grupo = g("C"), SelecaoMandante = s("BRA"), SelecaoVisitante = s("MAR"), EstadioSede = e("MetLife Stadium"),        Estadio = "MetLife Stadium",        Cidade = "Nova York/New Jersey", Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 13, 21, 30, 0), Grupo = g("C"), SelecaoMandante = s("HAI"), SelecaoVisitante = s("SCO"), EstadioSede = e("Gillette Stadium"),      Estadio = "Gillette Stadium",       Cidade = "Boston",              Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 19, 21, 30, 0), Grupo = g("C"), SelecaoMandante = s("BRA"), SelecaoVisitante = s("HAI"), EstadioSede = e("Lincoln Financial Field"), Estadio = "Lincoln Financial Field", Cidade = "Filadélfia",        Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 20, 16, 0, 0), Grupo = g("C"), SelecaoMandante = s("SCO"), SelecaoVisitante = s("MAR"), EstadioSede = e("Hard Rock Stadium"),      Estadio = "Hard Rock Stadium",      Cidade = "Miami",               Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 27, 19, 0, 0), Grupo = g("C"), SelecaoMandante = s("SCO"), SelecaoVisitante = s("BRA"), EstadioSede = e("Hard Rock Stadium"),      Estadio = "Hard Rock Stadium",      Cidade = "Miami",               Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 27, 19, 0, 0), Grupo = g("C"), SelecaoMandante = s("MAR"), SelecaoVisitante = s("HAI"), EstadioSede = e("Gillette Stadium"),       Estadio = "Gillette Stadium",       Cidade = "Boston",              Fase = "Grupos" },

            // --- Grupo D ---
            new() { DataHora = new DateTime(2026, 6, 12, 22, 0, 0), Grupo = g("D"), SelecaoMandante = s("USA"), SelecaoVisitante = s("PAR"), EstadioSede = e("SoFi Stadium"),           Estadio = "SoFi Stadium",           Cidade = "Los Angeles",         Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 13, 22, 0, 0), Grupo = g("D"), SelecaoMandante = s("AUS"), SelecaoVisitante = s("TUR"), EstadioSede = e("BC Place"),               Estadio = "BC Place",               Cidade = "Vancouver",           Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 19, 16, 0, 0), Grupo = g("D"), SelecaoMandante = s("USA"), SelecaoVisitante = s("AUS"), EstadioSede = e("SoFi Stadium"),           Estadio = "SoFi Stadium",           Cidade = "Los Angeles",         Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 19, 22, 0, 0), Grupo = g("D"), SelecaoMandante = s("TUR"), SelecaoVisitante = s("PAR"), EstadioSede = e("BC Place"),               Estadio = "BC Place",               Cidade = "Vancouver",           Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 26, 22, 0, 0), Grupo = g("D"), SelecaoMandante = s("TUR"), SelecaoVisitante = s("USA"), EstadioSede = e("SoFi Stadium"),           Estadio = "SoFi Stadium",           Cidade = "Los Angeles",         Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 26, 22, 0, 0), Grupo = g("D"), SelecaoMandante = s("PAR"), SelecaoVisitante = s("AUS"), EstadioSede = e("BC Place"),               Estadio = "BC Place",               Cidade = "Vancouver",           Fase = "Grupos" },

            // --- Grupo E ---
            new() { DataHora = new DateTime(2026, 6, 14, 19, 0, 0), Grupo = g("E"), SelecaoMandante = s("GER"), SelecaoVisitante = s("CUW"), EstadioSede = e("NRG Stadium"),            Estadio = "NRG Stadium",            Cidade = "Houston",             Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 14, 20, 0, 0), Grupo = g("E"), SelecaoMandante = s("CIV"), SelecaoVisitante = s("ECU"), EstadioSede = e("Lincoln Financial Field"), Estadio = "Lincoln Financial Field", Cidade = "Filadélfia",         Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 20, 20, 0, 0), Grupo = g("E"), SelecaoMandante = s("GER"), SelecaoVisitante = s("CIV"), EstadioSede = e("NRG Stadium"),            Estadio = "NRG Stadium",            Cidade = "Houston",             Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 20, 23, 0, 0), Grupo = g("E"), SelecaoMandante = s("ECU"), SelecaoVisitante = s("CUW"), EstadioSede = e("Arrowhead Stadium"),      Estadio = "Arrowhead Stadium",      Cidade = "Kansas City",         Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 29, 22, 0, 0), Grupo = g("E"), SelecaoMandante = s("CUW"), SelecaoVisitante = s("CIV"), EstadioSede = e("NRG Stadium"),            Estadio = "NRG Stadium",            Cidade = "Houston",             Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 29, 22, 0, 0), Grupo = g("E"), SelecaoMandante = s("ECU"), SelecaoVisitante = s("GER"), EstadioSede = e("Arrowhead Stadium"),      Estadio = "Arrowhead Stadium",      Cidade = "Kansas City",         Fase = "Grupos" },

            // --- Grupo F ---
            new() { DataHora = new DateTime(2026, 6, 14, 20, 0, 0), Grupo = g("F"), SelecaoMandante = s("NED"), SelecaoVisitante = s("JPN"), EstadioSede = e("AT&T Stadium"),           Estadio = "AT&T Stadium",           Cidade = "Dallas",              Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 14, 23, 0, 0), Grupo = g("F"), SelecaoMandante = s("SWE"), SelecaoVisitante = s("TUN"), EstadioSede = e("Arrowhead Stadium"),      Estadio = "Arrowhead Stadium",      Cidade = "Kansas City",         Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 20, 19, 0, 0), Grupo = g("F"), SelecaoMandante = s("NED"), SelecaoVisitante = s("SWE"), EstadioSede = e("AT&T Stadium"),           Estadio = "AT&T Stadium",           Cidade = "Dallas",              Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 22, 20, 0, 0), Grupo = g("F"), SelecaoMandante = s("JPN"), SelecaoVisitante = s("TUN"), EstadioSede = e("AT&T Stadium"),           Estadio = "AT&T Stadium",           Cidade = "Dallas",              Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 29, 20, 0, 0), Grupo = g("F"), SelecaoMandante = s("JPN"), SelecaoVisitante = s("SWE"), EstadioSede = e("AT&T Stadium"),           Estadio = "AT&T Stadium",           Cidade = "Dallas",              Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 29, 20, 0, 0), Grupo = g("F"), SelecaoMandante = s("TUN"), SelecaoVisitante = s("NED"), EstadioSede = e("Arrowhead Stadium"),      Estadio = "Arrowhead Stadium",      Cidade = "Kansas City",         Fase = "Grupos" },

            // --- Grupo G ---
            new() { DataHora = new DateTime(2026, 6, 15, 16, 0, 0), Grupo = g("G"), SelecaoMandante = s("BEL"), SelecaoVisitante = s("EGY"), EstadioSede = e("NRG Stadium"),            Estadio = "NRG Stadium",            Cidade = "Houston",             Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 16, 16, 0, 0), Grupo = g("G"), SelecaoMandante = s("IRN"), SelecaoVisitante = s("NZL"), EstadioSede = e("BC Place"),               Estadio = "BC Place",               Cidade = "Vancouver",           Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 21, 19, 0, 0), Grupo = g("G"), SelecaoMandante = s("BEL"), SelecaoVisitante = s("IRN"), EstadioSede = e("Lumen Field"),            Estadio = "Lumen Field",            Cidade = "Seattle",             Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 22, 17, 0, 0), Grupo = g("G"), SelecaoMandante = s("EGY"), SelecaoVisitante = s("NZL"), EstadioSede = e("BC Place"),               Estadio = "BC Place",               Cidade = "Vancouver",           Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 30, 23, 0, 0), Grupo = g("G"), SelecaoMandante = s("NZL"), SelecaoVisitante = s("BEL"), EstadioSede = e("BC Place"),               Estadio = "BC Place",               Cidade = "Vancouver",           Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 30, 23, 0, 0), Grupo = g("G"), SelecaoMandante = s("EGY"), SelecaoVisitante = s("IRN"), EstadioSede = e("Lumen Field"),            Estadio = "Lumen Field",            Cidade = "Seattle",             Fase = "Grupos" },

            // --- Grupo H ---
            new() { DataHora = new DateTime(2026, 6, 15, 17, 0, 0), Grupo = g("H"), SelecaoMandante = s("ESP"), SelecaoVisitante = s("CPV"), EstadioSede = e("Lumen Field"),            Estadio = "Lumen Field",            Cidade = "Seattle",             Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 15, 20, 0, 0), Grupo = g("H"), SelecaoMandante = s("KSA"), SelecaoVisitante = s("URU"), EstadioSede = e("Hard Rock Stadium"),      Estadio = "Hard Rock Stadium",      Cidade = "Miami",               Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 21, 20, 0, 0), Grupo = g("H"), SelecaoMandante = s("ESP"), SelecaoVisitante = s("KSA"), EstadioSede = e("Hard Rock Stadium"),      Estadio = "Hard Rock Stadium",      Cidade = "Miami",               Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 22, 22, 0, 0), Grupo = g("H"), SelecaoMandante = s("CPV"), SelecaoVisitante = s("URU"), EstadioSede = e("Hard Rock Stadium"),      Estadio = "Hard Rock Stadium",      Cidade = "Miami",               Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 27, 21, 0, 0), Grupo = g("H"), SelecaoMandante = s("URU"), SelecaoVisitante = s("ESP"), EstadioSede = e("Lumen Field"),            Estadio = "Lumen Field",            Cidade = "Seattle",             Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 27, 21, 0, 0), Grupo = g("H"), SelecaoMandante = s("CPV"), SelecaoVisitante = s("KSA"), EstadioSede = e("Hard Rock Stadium"),      Estadio = "Hard Rock Stadium",      Cidade = "Miami",               Fase = "Grupos" },

            // --- Grupo I ---
            new() { DataHora = new DateTime(2026, 6, 16, 13, 0, 0), Grupo = g("I"), SelecaoMandante = s("FRA"), SelecaoVisitante = s("SEN"), EstadioSede = e("Mercedes-Benz Stadium"),  Estadio = "Mercedes-Benz Stadium",  Cidade = "Atlanta",             Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 16, 17, 0, 0), Grupo = g("I"), SelecaoMandante = s("IRQ"), SelecaoVisitante = s("NOR"), EstadioSede = e("Lincoln Financial Field"), Estadio = "Lincoln Financial Field", Cidade = "Filadélfia",         Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 23, 19, 0, 0), Grupo = g("I"), SelecaoMandante = s("FRA"), SelecaoVisitante = s("IRQ"), EstadioSede = e("Mercedes-Benz Stadium"),  Estadio = "Mercedes-Benz Stadium",  Cidade = "Atlanta",             Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 23, 20, 0, 0), Grupo = g("I"), SelecaoMandante = s("NOR"), SelecaoVisitante = s("SEN"), EstadioSede = e("Lincoln Financial Field"), Estadio = "Lincoln Financial Field", Cidade = "Filadélfia",         Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 28, 20, 0, 0), Grupo = g("I"), SelecaoMandante = s("NOR"), SelecaoVisitante = s("FRA"), EstadioSede = e("Mercedes-Benz Stadium"),  Estadio = "Mercedes-Benz Stadium",  Cidade = "Atlanta",             Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 28, 20, 0, 0), Grupo = g("I"), SelecaoMandante = s("SEN"), SelecaoVisitante = s("IRQ"), EstadioSede = e("Lincoln Financial Field"), Estadio = "Lincoln Financial Field", Cidade = "Filadélfia",         Fase = "Grupos" },

            // --- Grupo J ---
            new() { DataHora = new DateTime(2026, 6, 16, 20, 0, 0), Grupo = g("J"), SelecaoMandante = s("ARG"), SelecaoVisitante = s("ALG"), EstadioSede = e("Arrowhead Stadium"),      Estadio = "Arrowhead Stadium",      Cidade = "Kansas City",         Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 16, 23, 0, 0), Grupo = g("J"), SelecaoMandante = s("AUT"), SelecaoVisitante = s("JOR"), EstadioSede = e("AT&T Stadium"),           Estadio = "AT&T Stadium",           Cidade = "Dallas",              Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 23, 23, 0, 0), Grupo = g("J"), SelecaoMandante = s("ARG"), SelecaoVisitante = s("AUT"), EstadioSede = e("Arrowhead Stadium"),      Estadio = "Arrowhead Stadium",      Cidade = "Kansas City",         Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 28, 23, 0, 0), Grupo = g("J"), SelecaoMandante = s("JOR"), SelecaoVisitante = s("ARG"), EstadioSede = e("Arrowhead Stadium"),      Estadio = "Arrowhead Stadium",      Cidade = "Kansas City",         Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 28, 23, 0, 0), Grupo = g("J"), SelecaoMandante = s("ALG"), SelecaoVisitante = s("AUT"), EstadioSede = e("AT&T Stadium"),           Estadio = "AT&T Stadium",           Cidade = "Dallas",              Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 7, 1, 23, 0, 0),  Grupo = g("J"), SelecaoMandante = s("ALG"), SelecaoVisitante = s("JOR"), EstadioSede = e("Arrowhead Stadium"),      Estadio = "Arrowhead Stadium",      Cidade = "Kansas City",         Fase = "Grupos" },

            // --- Grupo K ---
            new() { DataHora = new DateTime(2026, 6, 17, 13, 0, 0), Grupo = g("K"), SelecaoMandante = s("POR"), SelecaoVisitante = s("COD"), EstadioSede = e("NRG Stadium"),            Estadio = "NRG Stadium",            Cidade = "Houston",             Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 17, 17, 0, 0), Grupo = g("K"), SelecaoMandante = s("UZB"), SelecaoVisitante = s("COL"), EstadioSede = e("Estádio Azteca"),         Estadio = "Estádio Azteca",         Cidade = "Cidade do México",    Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 24, 19, 0, 0), Grupo = g("K"), SelecaoMandante = s("POR"), SelecaoVisitante = s("UZB"), EstadioSede = e("NRG Stadium"),            Estadio = "NRG Stadium",            Cidade = "Houston",             Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 26, 20, 0, 0), Grupo = g("K"), SelecaoMandante = s("COL"), SelecaoVisitante = s("COD"), EstadioSede = e("NRG Stadium"),            Estadio = "NRG Stadium",            Cidade = "Houston",             Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 7, 1, 21, 0, 0),  Grupo = g("K"), SelecaoMandante = s("UZB"), SelecaoVisitante = s("POR"), EstadioSede = e("NRG Stadium"),            Estadio = "NRG Stadium",            Cidade = "Houston",             Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 7, 1, 21, 0, 0),  Grupo = g("K"), SelecaoMandante = s("COD"), SelecaoVisitante = s("COL"), EstadioSede = e("Estádio Azteca"),         Estadio = "Estádio Azteca",         Cidade = "Cidade do México",    Fase = "Grupos" },

            // --- Grupo L ---
            new() { DataHora = new DateTime(2026, 6, 17, 16, 0, 0), Grupo = g("L"), SelecaoMandante = s("ENG"), SelecaoVisitante = s("CRO"), EstadioSede = e("AT&T Stadium"),           Estadio = "AT&T Stadium",           Cidade = "Dallas",              Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 17, 20, 0, 0), Grupo = g("L"), SelecaoMandante = s("GHA"), SelecaoVisitante = s("PAN"), EstadioSede = e("BMO Field"),              Estadio = "BMO Field",              Cidade = "Toronto",             Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 24, 20, 0, 0), Grupo = g("L"), SelecaoMandante = s("ENG"), SelecaoVisitante = s("GHA"), EstadioSede = e("AT&T Stadium"),           Estadio = "AT&T Stadium",           Cidade = "Dallas",              Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 26, 20, 0, 0), Grupo = g("L"), SelecaoMandante = s("PAN"), SelecaoVisitante = s("CRO"), EstadioSede = e("BMO Field"),              Estadio = "BMO Field",              Cidade = "Toronto",             Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 30, 21, 0, 0), Grupo = g("L"), SelecaoMandante = s("GHA"), SelecaoVisitante = s("ENG"), EstadioSede = e("AT&T Stadium"),           Estadio = "AT&T Stadium",           Cidade = "Dallas",              Fase = "Grupos" },
            new() { DataHora = new DateTime(2026, 6, 30, 21, 0, 0), Grupo = g("L"), SelecaoMandante = s("CRO"), SelecaoVisitante = s("PAN"), EstadioSede = e("BMO Field"),              Estadio = "BMO Field",              Cidade = "Toronto",             Fase = "Grupos" },
        ];
    }

    private static List<RankingFifa> SeedRankingFifa(List<Selecao> selecoes)
    {
        var s = (string cod) => selecoes.FirstOrDefault(x => x.CodigoPais == cod);

        var rankingData = new[]
        {
            ("ARG",   1, 1877.72m, 0),
            ("ESP",   2, 1874.71m, 0),
            ("FRA",   3, 1870.70m, 0),
            ("ENG",   4, 1828.02m, 0),
            ("POR",   5, 1767.85m, 0),
            ("BRA",   6, 1765.86m, 0),
            ("MAR",   7, 1755.10m, 0),
            ("NED",   8, 1753.57m, 0),
            ("BEL",   9, 1742.24m, 0),
            ("GER",  10, 1735.77m, 0),
            ("CRO",  11, 1720.07m, 0),
            ("URU",  13, 1702.35m, 0),
            ("COL",  14, 1697.92m, 0),
            ("MEX",  15, 1685.68m, 0),
            ("SEN",  16, 1682.54m, 0),
            ("USA",  17, 1678.82m, 0),
            ("JPN",  18, 1661.38m, 0),
            ("SUI",  19, 1652.43m, 0),
            ("ECU",  20, 1635.64m, 0),
            ("TUR",  22, 1602.95m, 0),
            ("IRN",  23, 1600.01m, 0),
            ("CAN",  24, 1599.20m, 0),
            ("KOR",  25, 1590.69m, 0),
            ("AUT",  27, 1587.22m, 0),
            ("AUS",  28, 1582.72m, 0),
            ("ALG",  29, 1571.65m, 0),
            ("EGY",  31, 1560.23m, 0),
            ("NOR",  32, 1551.81m, 0),
            ("PAN",  33, 1550.44m, 0),
            ("CIV",  35, 1532.00m, 0),
            ("SWE",  38, 1515.88m, 0),
            ("CZE",  39, 1510.15m, 0),
            ("TUN",  40, 1504.92m, 0),
            ("SCO",  42, 1497.93m, 0),
            ("PAR",  44, 1485.42m, 0),
            ("COD",  50, 1473.00m, 0),
            ("QAT",  55, 1419.02m, 0),
            ("JOR",  61, 1397.90m, 0),
            ("HAI",  63, 1388.38m, 0),
            ("IRQ",  67, 1368.99m, 0),
            ("RSA",  74, 1332.99m, 0),
            ("UZB",  80, 1307.62m, 0),
            ("CPV",  85, 1290.06m, 0),
            ("KSA",  56, 1415.44m, 0),
            ("GHA",  60, 1400.03m, 0),
            ("BIH",  65, 1372.56m, 0),
            ("NZL",  95, 1247.63m, 0),
            ("CUW",  98, 1239.57m, 0),
        };

        var result = new List<RankingFifa>();
        foreach (var (cod, pos, pts, var) in rankingData)
        {
            var selecao = s(cod);
            if (selecao is null) continue;
            result.Add(new RankingFifa
            {
                Selecao = selecao,
                Posicao = pos,
                Pontuacao = pts,
                Variacao = var
            });
        }
        return result;
    }

    private static readonly Dictionary<string, string> CodigoPorSelecaoArquivo = new()
    {
        ["Argélia"] = "ALG",
        ["Argentina"] = "ARG",
        ["Austrália"] = "AUS",
        ["Áustria"] = "AUT",
        ["Bélgica"] = "BEL",
        ["Bósnia e Herzegovina"] = "BIH",
        ["Brasil"] = "BRA",
        ["Cabo Verde"] = "CPV",
        ["Canadá"] = "CAN",
        ["Colômbia"] = "COL",
        ["República Democrática do Congo"] = "COD",
        ["Côte d'Ivoire"] = "CIV",
        ["Croácia"] = "CRO",
        ["Curaçao"] = "CUW",
        ["Tchéquia"] = "CZE",
        ["Equador"] = "ECU",
        ["Egito"] = "EGY",
        ["Inglaterra"] = "ENG",
        ["França"] = "FRA",
        ["Alemanha"] = "GER",
        ["Gana"] = "GHA",
        ["Haiti"] = "HAI",
        ["República Islâmica do Irã"] = "IRN",
        ["Iraque"] = "IRQ",
        ["Japão"] = "JPN",
        ["Jordânia"] = "JOR",
        ["República da Coreia"] = "KOR",
        ["México"] = "MEX",
        ["Marrocos"] = "MAR",
        ["Holanda"] = "NED",
        ["Países Baixos"] = "NED",
        ["Nova Zelândia"] = "NZL",
        ["Noruega"] = "NOR",
        ["Panamá"] = "PAN",
        ["Paraguai"] = "PAR",
        ["Portugal"] = "POR",
        ["Catar"] = "QAT",
        ["Arábia Saudita"] = "KSA",
        ["Escócia"] = "SCO",
        ["Senegal"] = "SEN",
        ["África do Sul"] = "RSA",
        ["Espanha"] = "ESP",
        ["Suécia"] = "SWE",
        ["Suíça"] = "SUI",
        ["Tunísia"] = "TUN",
        ["Turquia"] = "TUR",
        ["Uruguai"] = "URU",
        ["Estados Unidos"] = "USA",
        ["Uzbequistão"] = "UZB",
    };

    private static List<Jogador> SeedJogadores(List<Selecao> selecoes)
    {
        var selecaoPorCodigo = selecoes.ToDictionary(x => x.CodigoPais);
        var jogadores = new List<Jogador>();
        Selecao? selecaoAtual = null;

        foreach (var linha in File.ReadLines(ResolveFontesFilePath("copa2026_selecoes_jogadores.txt")))
        {
            if (linha.Length == 0) continue;

            if (linha.StartsWith('#'))
            {
                var nomeSelecao = linha[1..].Trim();
                selecaoAtual = selecaoPorCodigo[CodigoPorSelecaoArquivo[nomeSelecao]];
                continue;
            }

            var campos = linha.Split('|');
            jogadores.Add(new Jogador
            {
                Nome = campos[0],
                Idade = int.Parse(campos[1]),
                Posicao = campos[2],
                GolsSelecao = int.Parse(campos[3]),
                Selecao = selecaoAtual!,
            });
        }

        return jogadores;
    }

    private static void AtribuirTecnicos(List<Selecao> selecoes)
    {
        var selecaoPorCodigo = selecoes.ToDictionary(x => x.CodigoPais);

        foreach (var linha in File.ReadLines(ResolveFontesFilePath("copa2026_pais_tecnicos.txt")))
        {
            if (linha.Length == 0) continue;

            var campos = linha.Split('|');
            var pais = campos[0];
            var tecnico = campos[1];

            if (!CodigoPorSelecaoArquivo.TryGetValue(pais, out var codigoPais)) continue;
            if (!selecaoPorCodigo.TryGetValue(codigoPais, out var selecao)) continue;

            selecao.Tecnico = tecnico;
        }
    }

    private static string ResolveFontesFilePath(string fileName)
    {
        for (var dir = new DirectoryInfo(Directory.GetCurrentDirectory()); dir is not null; dir = dir.Parent)
        {
            var candidato = Path.Combine(dir.FullName, "fontes", fileName);
            if (File.Exists(candidato))
                return candidato;
        }

        throw new FileNotFoundException($"Arquivo '{fileName}' não encontrado na pasta 'fontes' a partir de '{Directory.GetCurrentDirectory()}'.");
    }
}
