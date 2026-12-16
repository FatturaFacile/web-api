// <copyright file="DebtCollectionLegalHelpersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.IO.Compression;
using System.Text;
using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Application.DebtCollection.Dossiers;
using FatturaFacile.Application.DebtCollection.Exclusions;
using FatturaFacile.Application.DebtCollection.MessaInMora;
using FatturaFacile.Application.DebtCollection.PaymentPlans;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.DebtCollection;

/// <summary>The helpers and validators behind the legal side of the dunning module.</summary>
public sealed class DebtCollectionLegalHelpersTests
{
    [Fact]
    public async Task Holds_ListTheActiveExclusionsAndTheActivePlans_Only()
    {
        var customer = Guid.NewGuid();
        var item = Guid.NewGuid();
        var covered = Guid.NewGuid();
        var exclusions = new InMemoryRepository<DunningExclusion>(
            new DunningExclusion { CustomerId = customer, Type = "dispute", Reason = "Damaged" },
            new DunningExclusion { CustomerId = customer, ReceivableItemId = item, Type = "legal_hold", Reason = "Lawyer" },
            new DunningExclusion { CustomerId = customer, Type = "manual", Reason = "Lifted", ReleasedAt = DateTime.UtcNow });
        var plans = new InMemoryRepository<DunningPaymentPlan>(
            new DunningPaymentPlan { CustomerId = customer, Status = DunningPlanStatuses.Active, ReceivableItemIds = DunningJson.Write(new[] { covered }) },
            new DunningPaymentPlan { CustomerId = customer, Status = DunningPlanStatuses.Completed });
        var source = new RegisteredDunningHolds(exclusions, plans);

        var holds = await source.ListAsync(CancellationToken.None);

        Assert.Equal(3, holds.Count);
        Assert.Equal(["dispute", "legal_hold", RegisteredDunningHolds.PaymentPlanReason], holds.Select(h => h.Reason));
        Assert.True(holds[0].Covers(customer, Guid.NewGuid()));
        Assert.True(holds[1].Covers(customer, item));
        Assert.False(holds[1].Covers(customer, Guid.NewGuid()));
        Assert.True(holds[2].Covers(customer, covered));
        Assert.False(holds[2].Covers(customer, item));
    }

    [Fact]
    public void Json_RoundTripsTheStoredShapes_AndTreatsGarbageAsEmpty()
    {
        var id = Guid.NewGuid();
        var written = DunningJson.Write(new[] { id });
        var installments = DunningJson.Read<List<PlanInstallmentDto>>(DunningJson.Write(new List<PlanInstallmentDto> { new(new DateOnly(2025, 3, 1), 12.5m) }));

        Assert.Equal([id], DunningJson.Ids(written));
        Assert.Empty(DunningJson.Ids(null));
        Assert.Empty(DunningJson.Ids("  "));
        Assert.Empty(DunningJson.Ids("{not json"));
        Assert.Null(DunningJson.Read<DossierOfficeSnapshot>(null));
        Assert.Null(DunningJson.Read<DossierOfficeSnapshot>("["));
        Assert.Contains("\"due_date\"", DunningJson.Write(new PlanInstallmentDto(new DateOnly(2025, 3, 1), 1m)), StringComparison.Ordinal);
        Assert.Equal(12.5m, Assert.Single(installments!).Amount);
    }

    [Fact]
    public void Snapshot_OfADossierWithoutOne_IsEmpty_AndOtherwiseRoundTrips()
    {
        var bare = new DunningDossier { GeneratedAt = new DateTime(2025, 2, 5, 0, 0, 0, DateTimeKind.Utc) };
        var party = new DossierParty("Debitore", "CHE-1", "Strasse 1", "8001", "Zürich", "ZH", "CH");
        var claim = new DossierClaim(Guid.NewGuid(), null, "INV-1", new DateOnly(2024, 12, 1), new DateOnly(2025, 1, 1), 500m, 500m, 3.4m, 35, 5m, [new DossierSettlement("payment", "REF", 10m, new DateOnly(2025, 1, 15))]);
        var full = new DunningDossier { Snapshot = DunningJson.Write(new DossierSnapshot(new DateOnly(2025, 2, 5), party, party, [claim], [], "act_365")) };

        var empty = DossierRenderer.SnapshotOf(bare);
        var read = DossierRenderer.SnapshotOf(full);

        Assert.Empty(empty.Claims);
        Assert.Equal(new DateOnly(2025, 2, 5), empty.AsOf);
        Assert.Equal("INV-1", Assert.Single(read.Claims).DocumentNumber);
        Assert.Equal("payment", read.Claims[0].Settlements[0].Type);
        Assert.Equal("Zürich", read.Debtor.City);
        Assert.Throws<ArgumentNullException>(() => DossierRenderer.SnapshotOf(null!));
    }

    [Fact]
    public void Bundle_HoldsTheRequest_TheNotices_AndAManifest()
    {
        var dossier = new DunningDossier { Number = "BB-2025-00001" };
        var party = new DossierParty("Debitore", null, "Strasse 1", "8001", "Zürich", null, "CH");
        var claim = new DossierClaim(Guid.NewGuid(), null, "INV-1", new DateOnly(2024, 12, 1), new DateOnly(2025, 1, 1), 500m, 500m, 3.4m, 35, 5m, []);
        var snapshot = new DossierSnapshot(new DateOnly(2025, 2, 5), party, party, [claim], [], "act_365");
        var notices = new Dictionary<string, byte[]>(StringComparer.Ordinal) { ["DC-2025-000002"] = [2], ["DC-2025-000001"] = [1] };

        var bytes = DossierBundleBuilder.Build(dossier, snapshot, [37, 80], notices);

        using var zip = new ZipArchive(new MemoryStream(bytes));
        Assert.Equal(
            ["01-betreibungsbegehren-BB-2025-00001.pdf", "notices/DC-2025-000001.pdf", "notices/DC-2025-000002.pdf", "manifest.json"],
            zip.Entries.Select(e => e.FullName));
        using var reader = new StreamReader(zip.GetEntry("manifest.json")!.Open(), Encoding.UTF8);
        var manifest = reader.ReadToEnd();
        Assert.Contains("BB-2025-00001", manifest, StringComparison.Ordinal);
        Assert.Contains(DossierBundleBuilder.NotAvailable, manifest, StringComparison.Ordinal);
        Assert.Throws<ArgumentNullException>(() => DossierBundleBuilder.Build(null!, snapshot, [], notices));
        Assert.Throws<ArgumentNullException>(() => DossierBundleBuilder.Build(dossier, null!, [], notices));
        Assert.Throws<ArgumentNullException>(() => DossierBundleBuilder.Build(dossier, snapshot, null!, notices));
        Assert.Throws<ArgumentNullException>(() => DossierBundleBuilder.Build(dossier, snapshot, [], null!));
    }

    [Fact]
    public async Task Finder_PicksTheOfficeOfThePostalCode_OrTheChosenOne()
    {
        var zurich = new EnforcementOffice { Name = "Zürich", PostalCodeFrom = "8000", PostalCodeTo = "8099" };
        var wide = new EnforcementOffice { Name = "Open ended", PostalCodeFrom = "9000" };
        var narrow = new EnforcementOffice { Name = "Narrow", PostalCodeFrom = "9001", PostalCodeTo = "9001" };
        var unscoped = new EnforcementOffice { Name = "No range" };
        foreach (var office in new[] { zurich, wide, narrow, unscoped })
        {
            office.EnsureIdentity();
        }

        var finder = new EnforcementOfficeFinder(new InMemoryRepository<EnforcementOffice>(zurich, wide, narrow, unscoped));

        var inRange = await finder.FindAsync(null, "8003", CancellationToken.None);
        var openEnded = await finder.FindAsync(null, "9500", CancellationToken.None);
        var closest = await finder.FindAsync(null, "9001", CancellationToken.None);
        var outside = await finder.FindAsync(null, "1000", CancellationToken.None);
        var unknownCode = await finder.FindAsync(null, null, CancellationToken.None);
        var blankCode = await finder.FindAsync(null, string.Empty, CancellationToken.None);

        Assert.Equal("Zürich", inRange!.Name);
        Assert.Equal("Open ended", openEnded!.Name);
        Assert.Equal("Narrow", closest!.Name);
        Assert.Null(outside);
        Assert.Null(unknownCode);
        Assert.Null(blankCode);
        Assert.Same(unscoped, await finder.FindAsync(unscoped.Id, "8003", CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => finder.FindAsync(Guid.NewGuid(), null, CancellationToken.None));
    }

    [Fact]
    public void SubmissionResults_AreAcceptedWithAReference_OrRefusedWithAReason()
    {
        var accepted = EnforcementSubmissionResult.Accept("PROT-1");
        var refused = EnforcementSubmissionResult.Refuse("Unknown office");

        Assert.True(accepted.Accepted);
        Assert.Equal("PROT-1", accepted.Reference);
        Assert.False(refused.Accepted);
        Assert.Equal("Unknown office", refused.Error);
    }

    [Fact]
    public void Errors_CarryTheirCodes()
    {
        Assert.Equal("debt_collection_dossier_not_found", DebtLegalErrors.DossierNotFound().Code);
        Assert.Equal("debt_collection_exclusion_not_found", DebtLegalErrors.ExclusionNotFound().Code);
        Assert.Equal("debt_collection_plan_not_found", DebtLegalErrors.PlanNotFound().Code);
        Assert.Equal("debt_collection_not_swiss_debtor", DebtLegalErrors.NotSwissDebtor().Code);
        Assert.Equal("debt_collection_not_italian_debtor", DebtLegalErrors.NotItalianDebtor().Code);
        Assert.Equal("debt_collection_item_not_overdue", DebtLegalErrors.ItemNotOverdue().Code);
        Assert.Equal("debt_collection_mixed_currency", DebtLegalErrors.MixedCurrency().Code);
        Assert.Equal("debt_collection_exclusion_already_released", DebtLegalErrors.ExclusionAlreadyReleased().Code);
        Assert.Equal("debt_collection_plan_invalid_schedule", DebtLegalErrors.PlanInvalidSchedule().Code);
        Assert.Equal("debt_collection_plan_not_active", DebtLegalErrors.PlanNotActive().Code);
        Assert.Equal("debt_collection_dossier_not_submittable", DebtLegalErrors.DossierNotSubmittable().Code);
        Assert.Contains("Unknown office", DebtLegalErrors.SubmissionFailed("Unknown office").Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Validators_AcceptACompleteRequest_AndNameEveryMissingField()
    {
        var customer = new Optional<Guid?>(Guid.NewGuid());
        IReadOnlyList<string> ids = [Guid.NewGuid().ToString()];
        var plan = new CreatePaymentPlanCommand
        {
            CustomerId = customer,
            Currency = new Optional<string?>("EUR"),
            TotalAmount = new Optional<decimal?>(100m),
            StartDate = new Optional<DateOnly?>(new DateOnly(2025, 2, 1)),
            EndDate = new Optional<DateOnly?>(new DateOnly(2025, 3, 1)),
            Installments = new Optional<IReadOnlyList<PlanInstallmentFields>?>([new PlanInstallmentFields { DueDate = new Optional<DateOnly?>(new DateOnly(2025, 3, 1)), Amount = new Optional<decimal?>(100m) }]),
        };

        Assert.True(new CreatePaymentPlanCommandValidator().Validate(plan).IsValid);
        Assert.False(new CreatePaymentPlanCommandValidator().Validate(new CreatePaymentPlanCommand()).IsValid);
        Assert.True(new CreateExclusionCommandValidator().Validate(new CreateExclusionCommand { CustomerId = customer, Type = new Optional<string?>("manual"), Reason = new Optional<string?>("Because") }).IsValid);
        Assert.False(new CreateExclusionCommandValidator().Validate(new CreateExclusionCommand()).IsValid);
        Assert.True(new ReleaseExclusionCommandValidator().Validate(new ReleaseExclusionCommand { Note = new Optional<string?>("Done") }).IsValid);
        Assert.False(new ReleaseExclusionCommandValidator().Validate(new ReleaseExclusionCommand()).IsValid);
        Assert.True(new GenerateDossierCommandValidator().Validate(new GenerateDossierCommand { CustomerId = customer, ReceivableItemIds = new Optional<IReadOnlyList<string>?>(ids) }).IsValid);
        Assert.False(new GenerateDossierCommandValidator().Validate(new GenerateDossierCommand()).IsValid);
        Assert.True(new IssueMessaInMoraCommandValidator().Validate(new IssueMessaInMoraCommand { CustomerId = customer, ReceivableItemIds = new Optional<IReadOnlyList<string>?>(ids) }).IsValid);
        Assert.False(new IssueMessaInMoraCommandValidator().Validate(new IssueMessaInMoraCommand { CustomerId = customer, ReceivableItemIds = new Optional<IReadOnlyList<string>?>([]) }).IsValid);
    }
}
