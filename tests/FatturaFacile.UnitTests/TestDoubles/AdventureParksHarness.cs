// <copyright file="AdventureParksHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AdventureParks.DailyChecks;
using FatturaFacile.Application.AdventureParks.Ppe;
using FatturaFacile.Application.AdventureParks.Workshops;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The adventure parks over in-memory stores, on Monday 15 June 2026 at 09:00 UTC.
/// </summary>
public sealed class AdventureParksHarness
{
    public AdventureParksHarness()
    {
        Clock.SetupGet(c => c.UtcNow).Returns(new DateTime(2026, 6, 15, 9, 0, 0, DateTimeKind.Utc));
        Tenants.SetupGet(t => t.TenantId).Returns(TenantId);
        UnitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).Callback(() => Saves++).ReturnsAsync(1);
        Serials = new FakePpeSerialRegistry(Assets);
        Lookup = new PpeLookup(Assets);
        Registrar = new PpeRegistrar(Assets);
        Checks = new DailyCheckReader(DailyChecks);
        Catalogue = new WorkshopCatalogue(Workshops);
    }

    public static DateOnly Today { get; } = new(2026, 6, 15);

    public Guid TenantId { get; } = Guid.CreateVersion7();

    public int Saves { get; private set; }

    public Mock<IDateTimeProvider> Clock { get; } = new();

    public Mock<ITenantProvider> Tenants { get; } = new();

    public Mock<IUnitOfWork> UnitOfWork { get; } = new();

    public Mock<IPpeUsageChecker> PpeUsage { get; } = new();

    public Mock<IWorkshopUsageChecker> WorkshopUsage { get; } = new();

    public FakeQueryExecutor Executor { get; } = new();

    public InMemoryRepository<PpeAsset> Assets { get; } = new();

    public InMemoryRepository<PpeInspectionLog> Inspections { get; } = new();

    public InMemoryRepository<DailyCourseCheck> DailyChecks { get; } = new();

    public InMemoryRepository<EducationalWorkshop> Workshops { get; } = new();

    public FakePpeSerialRegistry Serials { get; }

    public PpeLookup Lookup { get; }

    public PpeRegistrar Registrar { get; }

    public DailyCheckReader Checks { get; }

    public WorkshopCatalogue Catalogue { get; }

    public PpeAsset AddAsset(string serial, string category = PpeCategories.Harness, DateOnly? lifespan = null, Action<PpeAsset>? configure = null)
    {
        var asset = new PpeAsset(serial, category, lifespan ?? new DateOnly(2030, 12, 31));
        asset.AssignTenant(TenantId);
        configure?.Invoke(asset);
        Assets.Items.Add(asset);
        return asset;
    }

    public EducationalWorkshop AddWorkshop(string code, bool own = false, Action<EducationalWorkshop>? configure = null)
    {
        var workshop = new EducationalWorkshop(code)
        {
            DurationMinutes = 90,
            MaxParticipants = 20,
            PricePerStudent = 7m,
            NameTranslations = new Dictionary<string, string?>(StringComparer.Ordinal) { ["en"] = code + " EN", ["it"] = code + " IT" },
        };
        if (own)
        {
            workshop.AssignTenant(TenantId);
        }

        configure?.Invoke(workshop);
        Workshops.Items.Add(workshop);
        return workshop;
    }
}
