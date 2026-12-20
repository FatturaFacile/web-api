// <copyright file="DocumentTrustPackageRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.DocumentTrust;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.DocumentTrust;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The validators and the sealing rules of the preservation packages.</summary>
public sealed class DocumentTrustPackageRulesTests
{
    private static readonly GridRequest Grid = new();

    /// <summary>The list knows the classes, the two states of a live package and the page size.</summary>
    [Fact]
    public void List_ChecksTheFilters()
    {
        var validator = new ListPreservationPackagesQueryValidator();
        var none = new ListPreservationPackagesQuery(Grid, null, null, IpAddress: null);

        Assert.True(validator.Validate(none).IsValid);
        Assert.True(validator.Validate(none with { DocumentClass = "payslip", Status = "open" }).IsValid);
        Assert.True(validator.Validate(none with { Status = "closed" }).IsValid);
        Assert.Equal("document_class", Assert.Single(validator.Validate(none with { DocumentClass = "letters" }).Errors).PropertyName);
        Assert.Equal("status", Assert.Single(validator.Validate(none with { Status = "disposed" }).Errors).PropertyName);
        Assert.Equal("per_page", Assert.Single(validator.Validate(none with { Grid = new GridRequest(1, 150) }).Errors).PropertyName);
    }

    /// <summary>A package needs a class and a name of at most 200 characters, and a period in order.</summary>
    [Fact]
    public void Create_ChecksTheFields()
    {
        var validator = new CreatePreservationPackageCommandValidator();
        var valid = new CreatePreservationPackageCommand("payslip", "Payslips", null, null);

        Assert.True(validator.Validate(valid).IsValid);
        Assert.True(validator.Validate(valid with { Name = new string('n', 200), PeriodFrom = new DateOnly(2024, 1, 1), PeriodTo = new DateOnly(2024, 1, 1) }).IsValid);
        Assert.Equal("document_class", Assert.Single(validator.Validate(valid with { DocumentClass = null }).Errors).PropertyName);
        Assert.Equal("document_class", Assert.Single(validator.Validate(valid with { DocumentClass = "letters" }).Errors).PropertyName);
        Assert.Equal("name", Assert.Single(validator.Validate(valid with { Name = null }).Errors).PropertyName);
        Assert.Equal("name", Assert.Single(validator.Validate(valid with { Name = "  " }).Errors).PropertyName);
        Assert.Equal("name", Assert.Single(validator.Validate(valid with { Name = new string('n', 201) }).Errors).PropertyName);
        Assert.Equal("period_to", Assert.Single(validator.Validate(valid with { PeriodFrom = new DateOnly(2024, 2, 2), PeriodTo = new DateOnly(2024, 2, 1) }).Errors).PropertyName);
    }

    /// <summary>A document needs a source and short texts.</summary>
    [Fact]
    public void AddItem_ChecksTheFields()
    {
        var validator = new AddPreservationItemCommandValidator();
        var package = Guid.NewGuid();
        var valid = new AddPreservationItemCommand(package, Guid.NewGuid(), null, null, null, null);

        Assert.True(validator.Validate(valid).IsValid);
        Assert.True(validator.Validate(valid with { DocumentNumber = new string('n', 100), CounterpartName = new string('c', 255), CounterpartVatNumber = new string('v', 40) }).IsValid);
        Assert.Equal("source_id", Assert.Single(validator.Validate(valid with { SourceId = null }).Errors).PropertyName);
        Assert.Equal("source_id", Assert.Single(validator.Validate(valid with { SourceId = Guid.Empty }).Errors).PropertyName);
        Assert.Equal("document_number", Assert.Single(validator.Validate(valid with { DocumentNumber = new string('n', 101) }).Errors).PropertyName);
        Assert.Equal("counterpart_name", Assert.Single(validator.Validate(valid with { CounterpartName = new string('c', 256) }).Errors).PropertyName);
        Assert.Equal("counterpart_vat_number", Assert.Single(validator.Validate(valid with { CounterpartVatNumber = new string('v', 41) }).Errors).PropertyName);
    }

    /// <summary>A legal hold needs a reason of at most 500 characters.</summary>
    [Fact]
    public void Hold_NeedsAReason()
    {
        var validator = new PlacePreservationHoldCommandValidator();
        var package = Guid.NewGuid();

        Assert.True(validator.Validate(new PlacePreservationHoldCommand(package, "Audit")).IsValid);
        Assert.True(validator.Validate(new PlacePreservationHoldCommand(package, new string('r', 500))).IsValid);
        Assert.Equal("reason", Assert.Single(validator.Validate(new PlacePreservationHoldCommand(package, null)).Errors).PropertyName);
        Assert.Equal("reason", Assert.Single(validator.Validate(new PlacePreservationHoldCommand(package, " ")).Errors).PropertyName);
        Assert.Equal("reason", Assert.Single(validator.Validate(new PlacePreservationHoldCommand(package, new string('r', 501))).Errors).PropertyName);
    }

    /// <summary>The retention counts ten years from the end of the period, or from today without one.</summary>
    [Fact]
    public void Retention_CountsFromThePeriodOrFromToday()
    {
        var today = new DateOnly(2026, 3, 1);

        Assert.Equal(new DateOnly(2030, 12, 31), PreservationRetention.Until(new DateOnly(2020, 12, 31), today));
        Assert.Equal(new DateOnly(2036, 3, 1), PreservationRetention.Until(periodTo: null, today));
        Assert.Equal(new DateOnly(2034, 2, 28), PreservationRetention.Until(new DateOnly(2024, 2, 29), today));
    }

    /// <summary>The manifest lists the documents in sequence and its hash changes with any of them.</summary>
    [Fact]
    public void Manifest_ListsTheDocumentsAndSealsThem()
    {
        var package = new PreservationPackage { DocumentClass = "dms_document", Name = "Contracts", PeriodFrom = new DateOnly(2024, 1, 1) };
        var second = Item(2, "b.pdf");
        var first = Item(1, "a.pdf");

        var manifest = PreservationManifest.Build(package, [second, first]);
        var read = PreservationJson.ReadManifest(manifest);
        var changed = PreservationManifest.Build(package, [second, Item(1, "a.pdf", sha: new string('9', 64))]);

        Assert.NotNull(read);
        Assert.Equal("Contracts", read.Name);
        Assert.Equal(new DateOnly(2024, 1, 1), read.PeriodFrom);
        Assert.Null(read.PeriodTo);
        Assert.Equal([1, 2], read.Items.Select(i => i.Sequence));
        Assert.True(read.Items.SequenceEqual(PreservationManifest.Entries([first, second])));
        Assert.Equal(64, PreservationManifest.HashOf(manifest).Length);
        Assert.Equal(PreservationManifest.HashOf(manifest), PreservationManifest.HashOf(manifest));
        Assert.NotEqual(PreservationManifest.HashOf(manifest), PreservationManifest.HashOf(changed));
        Assert.Throws<ArgumentNullException>(() => PreservationManifest.Build(null!, []));
        Assert.Throws<ArgumentNullException>(() => PreservationManifest.Build(package, null!));
        Assert.Throws<ArgumentNullException>(() => PreservationManifest.Entries(null!));
        Assert.Throws<ArgumentNullException>(() => PreservationManifest.HashOf(null!));
    }

    /// <summary>The JSON columns that hold failures and manifests read what was written and survive garbage.</summary>
    [Fact]
    public void Json_ReadsFailuresAndManifests()
    {
        var failures = PreservationJson.Write(new[] { new PreservationFailureDto(1, "a.pdf", "missing"), new PreservationFailureDto(Sequence: null, FileName: null, "manifest_mismatch") });

        var read = PreservationJson.ReadFailures(failures);

        Assert.Equal(2, read.Count);
        Assert.Equal(new PreservationFailureDto(1, "a.pdf", "missing"), read[0]);
        Assert.Null(read[1].Sequence);
        Assert.Empty(PreservationJson.ReadFailures(null));
        Assert.Empty(PreservationJson.ReadFailures(" "));
        Assert.Empty(PreservationJson.ReadFailures("not json"));
        Assert.Empty(PreservationJson.ReadFailures("null"));
        Assert.Null(PreservationJson.ReadManifest(null));
        Assert.Null(PreservationJson.ReadManifest(" "));
        Assert.Null(PreservationJson.ReadManifest("not json"));
        Assert.Null(PreservationJson.ReadManifest("null"));
    }

    /// <summary>An inspection is intact when it found no failure.</summary>
    [Fact]
    public void Inspection_IsIntactWithoutFailures()
    {
        Assert.True(new PreservationInspection(ManifestOk: true, CheckedItems: 1, [], []).IsIntact);
        Assert.False(new PreservationInspection(ManifestOk: false, CheckedItems: 1, [new PreservationFailureDto(Sequence: null, FileName: null, "manifest_mismatch")], []).IsIntact);
    }

    /// <summary>Each business error has its own code.</summary>
    [Fact]
    public void Errors_HaveTheirOwnCodes()
    {
        var codes = new[]
        {
            TrustErrors.PackageNotOpen().Code,
            TrustErrors.PackageNotClosed().Code,
            TrustErrors.PackageEmpty().Code,
            TrustErrors.ItemNotFound().Code,
            TrustErrors.ItemDuplicate().Code,
            TrustErrors.SourceUnsupported().Code,
            TrustErrors.HoldActive().Code,
            TrustErrors.PackageDisposed().Code,
            TrustErrors.IntegrityFailed().Code,
            TrustErrors.PackageHeld().Code,
        };

        Assert.Equal(codes.Length, codes.Distinct(StringComparer.Ordinal).Count());
        Assert.All(codes, code => Assert.StartsWith("preservation_", code, StringComparison.Ordinal));
    }

    private static PreservationItem Item(int sequence, string name, string? sha = null) => new()
    {
        Sequence = sequence,
        FileName = name,
        MimeType = "application/pdf",
        SizeBytes = 10 * sequence,
        Sha256 = sha ?? new string('a', 64),
        SourceType = "dms_document",
        SourceId = Guid.Parse("00000000-0000-0000-0000-00000000000" + sequence.ToString(CultureInfo.InvariantCulture)),
        DocumentDate = new DateOnly(2024, 5, 6),
    };
}
