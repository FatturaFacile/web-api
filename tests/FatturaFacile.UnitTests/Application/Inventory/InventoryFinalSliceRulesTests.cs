// <copyright file="InventoryFinalSliceRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Lots;
using FatturaFacile.Application.Inventory.SafetySheets;
using FatturaFacile.Application.Inventory.Warehouses;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Inventory;

public sealed class InventoryFinalSliceRulesTests
{
    [Theory]
    [InlineData("receiving", "receiving")]
    [InlineData("picking", "picking")]
    [InlineData("packing", "staging")]
    [InlineData("shipping", "shipping")]
    [InlineData("quarantine", "quarantine")]
    [InlineData("transit", "transit")]
    [InlineData("cold", "storage")]
    public void BinTypeOfZone_MapsZoneTypes(string zone, string expected) =>
        Assert.Equal(expected, WarehouseLocationBuilder.BinTypeOfZone(zone));

    [Fact]
    public void ZoneTypeLists_AreConsistent()
    {
        Assert.Equal(5000, WarehouseLocationRules.MaxBulkBins);
        Assert.All(WarehouseLocationRules.StoreZoneTypes, t => Assert.Contains(t, WarehouseLocationRules.BulkZoneTypes));
        Assert.Contains("scrap_expired", WarehouseLocationRules.UpdateZoneTypes);
    }

    [Theory]
    [InlineData("a.pdf", "application/pdf")]
    [InlineData("a.PNG", "image/png")]
    [InlineData("a.jpg", "image/jpeg")]
    [InlineData("a.jpeg", "image/jpeg")]
    public void MimeTypeOf_FollowsTheExtension(string name, string mime) =>
        Assert.Equal(mime, LotCoaUploadRules.MimeTypeOf(name));

    [Fact]
    public void Check_AcceptsRealFilesOfEveryType()
    {
        Assert.Empty(Run(File("a.pdf", "%PDF-1.4"u8.ToArray())));
        Assert.Empty(Run(File("a.png", [0x89, 0x50, 0x4E, 0x47, 1])));
        Assert.Empty(Run(File("a.jpg", [0xFF, 0xD8, 0xFF, 1])));
        Assert.Empty(Run(File("a.jpeg", [0xFF, 0xD8, 0xFF, 1])));
    }

    [Fact]
    public void Check_RejectsMissingWrongAndOversizedFiles()
    {
        Assert.Single(Run(null));
        Assert.Single(Run(File("a.pdf", [1, 2, 3])));
        Assert.Single(Run(File("a.exe", [1, 2, 3])));
        var big = new byte[(LotCoaUploadRules.MaxKilobytes * 1024) + 1];
        "%PDF-"u8.CopyTo(big);
        Assert.Single(Run(File("a.pdf", big)));
    }

    [Fact]
    public void Check_RejectsNullArguments()
    {
        Assert.Throws<ArgumentNullException>(() => LotCoaUploadRules.Check<object>(null!, "file", null));
        var context = new ValidationContext<object>(new object());
        Assert.Throws<ArgumentNullException>(() => LotCoaUploadRules.Check(context, null!, null));
    }

    private static SafetySheetFile File(string name, byte[] bytes) => new(name, "application/octet-stream", bytes);

    private static List<ValidationFailure> Run(SafetySheetFile? file)
    {
        var validator = new InlineValidator<object>();
        validator.RuleFor(x => x).Custom((_, context) => LotCoaUploadRules.Check(context, "file", file));
        return validator.Validate(new object()).Errors;
    }
}
