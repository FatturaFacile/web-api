// <copyright file="AdventureParksWorkshopSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// Seeds the standard (global) catalogue of the educational farm workshops with its names and descriptions in it, en, de and fr.
/// Running it again updates the rows by their code.
/// </summary>
/// <param name="context">The context.</param>
public sealed class AdventureParksWorkshopSeeder(ApplicationDbContext context) : IDataSeeder
{
    /// <inheritdoc/>
    public int Order => 75;

    /// <inheritdoc/>
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var existing = await context.Set<EducationalWorkshop>()
            .IgnoreQueryFilters()
            .Where(w => w.TenantId == null && w.DeletedAt == null)
            .ToDictionaryAsync(w => w.Code, StringComparer.Ordinal, cancellationToken)
            .ConfigureAwait(false);

        foreach (var (code, minutes, participants, price, it, en, de, fr) in Definitions())
        {
            if (!existing.TryGetValue(code, out var workshop))
            {
                workshop = new EducationalWorkshop(code);
                _ = context.Set<EducationalWorkshop>().Add(workshop);
            }

            workshop.DurationMinutes = minutes;
            workshop.MaxParticipants = participants;
            workshop.PricePerStudent = price;
            workshop.NameTranslations = Languages(it.Name, en.Name, de.Name, fr.Name);
            workshop.DescriptionTranslations = Languages(it.Description, en.Description, de.Description, fr.Description);
            workshop.IsActive = true;
        }

        _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private static Dictionary<string, string?> Languages(string it, string en, string de, string fr) =>
        new(StringComparer.Ordinal) { ["it"] = it, ["en"] = en, ["de"] = de, ["fr"] = fr };

    private static IEnumerable<(string Code, int Minutes, int Participants, decimal Price, (string Name, string Description) It, (string Name, string Description) En, (string Name, string Description) De, (string Name, string Description) Fr)> Definitions() =>
    [
        ("BREAD_GRAIN", 120, 30, 8.00m,
            ("Dal grano al pane", "I bambini macinano il grano, impastano e cuociono il proprio pane nel forno a legna."),
            ("From grain to bread", "Children grind the grain, knead and bake their own bread in the wood-fired oven."),
            ("Vom Korn zum Brot", "Die Kinder mahlen das Korn, kneten den Teig und backen ihr eigenes Brot im Holzofen."),
            ("Du grain au pain", "Les enfants moulent le grain, pétrissent la pâte et cuisent leur propre pain dans le four à bois.")),
        ("BEES", 90, 25, 7.00m,
            ("Il mondo delle api", "Alla scoperta dell'alveare e del lavoro delle api, con assaggio di miele e tuta protettiva."),
            ("The world of bees", "Discovering the hive and the work of bees, with honey tasting and protective suits."),
            ("Die Welt der Bienen", "Entdeckung des Bienenstocks und der Arbeit der Bienen, mit Honigverkostung und Schutzanzug."),
            ("Le monde des abeilles", "À la découverte de la ruche et du travail des abeilles, avec dégustation de miel et combinaison de protection.")),
        ("GARDEN", 90, 30, 6.00m,
            ("Orto didattico", "Semina, cura e raccolta degli ortaggi di stagione nell'orto della fattoria."),
            ("Educational vegetable garden", "Sowing, tending and harvesting seasonal vegetables in the farm garden."),
            ("Lerngarten", "Säen, pflegen und ernten von saisonalem Gemüse im Garten des Bauernhofs."),
            ("Potager pédagogique", "Semis, entretien et récolte des légumes de saison dans le potager de la ferme.")),
        ("JUNIOR_ADVENTURE", 120, 20, 12.00m,
            ("Percorso avventura junior", "Percorso sospeso a bassa quota pensato per i più piccoli, con imbracatura e istruttore."),
            ("Junior adventure course", "Low-level suspended course designed for the youngest, with harness and instructor."),
            ("Junior-Abenteuerparcours", "Niedriger Hängeparcours für die Kleinsten, mit Gurt und Instruktor."),
            ("Parcours aventure junior", "Parcours suspendu à faible hauteur conçu pour les plus petits, avec harnais et moniteur.")),
    ];
}
