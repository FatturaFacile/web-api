// <copyright file="SafetyDataSheetTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.UnitTests.Domain.Inventory;

public sealed class SafetyDataSheetTests
{
    [Fact]
    public void NewSheet_HasNoCurrentRevision_UntilOneIsMadeCurrent()
    {
        var product = Guid.CreateVersion7();
        var sheet = new SafetyDataSheet(product, "it", "Solvent");
        var tenant = Guid.CreateVersion7();
        var version = Guid.CreateVersion7();

        sheet.AssignTenant(tenant);

        Assert.Equal((product, "it", "Solvent", tenant), (sheet.ProductId, sheet.Language, sheet.Title, sheet.TenantId));
        Assert.Null(sheet.CurrentVersionId);
        sheet.MakeCurrent(version);
        Assert.Equal(version, sheet.CurrentVersionId);
    }

    [Fact]
    public void Version_StoresItsDescriptionAndFile()
    {
        var sheet = Guid.CreateVersion7();
        var version = new SafetyDataSheetVersion(sheet, 3);
        var tenant = Guid.CreateVersion7();
        List<string> classes = ["Flam. Liq. 2", "Eye Irrit. 2"];

        version.AssignTenant(tenant);
        version.Describe(new DateOnly(2026, 5, 1), classes, "Danger", "note");
        classes.Clear();
        version.AttachFile("safety-data-sheets/a/b.pdf", "b.pdf", "application/pdf", 1234);

        Assert.Equal((sheet, 3, tenant), (version.SafetyDataSheetId, version.VersionNumber, version.TenantId));
        Assert.Equal((new DateOnly(2026, 5, 1), "Danger", "note"), (version.RevisionDate, version.SignalWord, version.Notes));
        Assert.Equal(["Flam. Liq. 2", "Eye Irrit. 2"], version.HazardClasses);
        Assert.Equal(("safety-data-sheets/a/b.pdf", "b.pdf", "application/pdf", 1234L), (version.StoragePath, version.OriginalName, version.MimeType, version.Size));
    }

    [Fact]
    public void NewVersion_HasNoFileAndNoHazardClasses()
    {
        var version = new SafetyDataSheetVersion(Guid.CreateVersion7(), 1);

        Assert.Empty(version.HazardClasses);
        Assert.Equal(string.Empty, version.StoragePath);
        Assert.Equal(0L, version.Size);
    }

    [Fact]
    public void Describe_RejectsMissingHazardClasses() =>
        Assert.Throws<ArgumentNullException>(() => new SafetyDataSheetVersion(Guid.CreateVersion7(), 1).Describe(new DateOnly(2026, 5, 1), null!, null, null));

    [Theory]
    [InlineData(null, "a", "b")]
    [InlineData("", "a", "b")]
    [InlineData("p", " ", "b")]
    [InlineData("p", "a", null)]
    public void AttachFile_RefusesBlankValues(string? path, string? name, string? mime) =>
        Assert.ThrowsAny<ArgumentException>(() => new SafetyDataSheetVersion(Guid.CreateVersion7(), 1).AttachFile(path!, name!, mime!, 1));
}
