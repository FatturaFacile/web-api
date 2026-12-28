// <copyright file="BorderMunicipalitySeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// The Italian municipalities within 20 km of the cantons of Ticino, Grisons and Valais (Laravel "BorderMunicipalitySeeder"),
/// copied from the legacy list, which has to be compared with the official one. A municipality that exists (also a deleted
/// one) is left as it is.
/// </summary>
/// <param name="context">The database context.</param>
public sealed class BorderMunicipalitySeeder(ApplicationDbContext context) : IDataSeeder
{
    private const string ListVersion = "2024";

    private static readonly (string Code, string Name, string Province, string Canton)[] Municipalities =
    [
        ("012025", "Brissago-Valtravaglia", "VA", "TI"),
        ("012032", "Cadegliano-Viconago", "VA", "TI"),
        ("012034", "Cantevria", "VA", "TI"),
        ("012042", "Clivio", "VA", "TI"),
        ("012054", "Cremenaga", "VA", "TI"),
        ("012061", "Dumenza", "VA", "TI"),
        ("012071", "Gaggiolo", "VA", "TI"),
        ("012084", "Induno Olona", "VA", "TI"),
        ("012089", "Lavena Ponte Tresa", "VA", "TI"),
        ("012092", "Luino", "VA", "TI"),
        ("012095", "Maccagno con Pino e Veddasca", "VA", "TI"),
        ("012096", "Malnate", "VA", "TI"),
        ("012104", "Marchirolo", "VA", "TI"),
        ("012113", "Porto Ceresio", "VA", "TI"),
        ("012119", "Saltrio", "VA", "TI"),
        ("012133", "Varese", "VA", "TI"),
        ("012136", "Viggiù", "VA", "TI"),
        ("013019", "Bizzarone", "CO", "TI"),
        ("013037", "Campione d'Italia", "CO", "TI"),
        ("013050", "Cernobbio", "CO", "TI"),
        ("013075", "Como", "CO", "TI"),
        ("013095", "Faloppio", "CO", "TI"),
        ("013118", "Gravedona ed Uniti", "CO", "GR"),
        ("013144", "Maslianico", "CO", "TI"),
        ("013163", "Olgiate Comasco", "CO", "TI"),
        ("013188", "Porlezza", "CO", "TI"),
        ("013199", "Ronago", "CO", "TI"),
        ("013205", "San Fermo della Battaglia", "CO", "TI"),
        ("013227", "Uggiate-Trevano", "CO", "TI"),
        ("013236", "Valsolda", "CO", "TI"),
        ("103006", "Baceno", "VB", "VS"),
        ("103016", "Cannobio", "VB", "TI"),
        ("103025", "Crevoladossola", "VB", "VS"),
        ("103027", "Crodo", "VB", "VS"),
        ("103028", "Domodossola", "VB", "VS"),
        ("103031", "Formazza", "VB", "VS"),
        ("103042", "Malesco", "VB", "TI"),
        ("103057", "Re", "VB", "TI"),
        ("103064", "Santa Maria Maggiore", "VB", "TI"),
        ("103066", "Trasquera", "VB", "VS"),
        ("103071", "Varzo", "VB", "VS"),
        ("103072", "Verbania", "VB", "TI"),
        ("014007", "Bormio", "SO", "GR"),
        ("014018", "Chiavenna", "SO", "GR"),
        ("014037", "Livigno", "SO", "GR"),
        ("014061", "Sondrio", "SO", "GR"),
        ("014066", "Tirano", "SO", "GR"),
        ("014073", "Villa di Chiavenna", "SO", "GR"),
        ("014074", "Villa di Tirano", "SO", "GR"),
        ("097023", "Colico", "LC", "GR"),
        ("097029", "Dervio", "LC", "GR"),
    ];

    /// <inheritdoc/>
    public int Order => 89;

    /// <inheritdoc/>
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var existing = await context.Set<BorderMunicipality>().IgnoreQueryFilters()
            .Select(m => m.IstatCode)
            .ToListAsync(cancellationToken).ConfigureAwait(false);
        foreach (var (code, name, province, canton) in Municipalities.Where(m => !existing.Contains(m.Code, StringComparer.Ordinal)))
        {
            _ = context.Set<BorderMunicipality>().Add(new BorderMunicipality
            {
                IstatCode = code,
                MunicipalityName = name,
                ProvinceCode = province,
                CantonCode = canton,
                IsWithin20Km = true,
                AgreementListVersion = ListVersion,
            });
        }

        _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
