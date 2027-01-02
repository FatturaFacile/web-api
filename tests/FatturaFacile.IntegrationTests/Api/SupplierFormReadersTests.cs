// <copyright file="SupplierFormReadersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.SupplierCatalogs;
using FatturaFacile.Api.SupplierPortals;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.SupplierPortals;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class SupplierFormReadersTests
{
    [Fact]
    public void CatalogFilter_ReadsEveryChoice()
    {
        var supplier = Guid.NewGuid();
        var query = new QueryCollection(new Dictionary<string, StringValues>(StringComparer.Ordinal)
        {
            ["q"] = "bolt",
            ["supplier_id"] = new StringValues([supplier.ToString("D"), "x"]),
            ["promoted"] = "true",
            ["price_min"] = "1.5",
            ["price_max"] = "much",
            ["etim_class"] = " ",
        });

        var filter = SupplierCatalogHttp.ReadFilter(query);
        var none = SupplierCatalogHttp.ReadFilter(new QueryCollection());

        Assert.Equal(("bolt", true, 1.5m, null, null), (filter.Search, filter.Promoted, filter.PriceMin, filter.PriceMax, filter.EtimClass));
        Assert.Equal([supplier], filter.SupplierIds);
        Assert.Empty(none.SupplierIds);
        Assert.Equal((null, null), (none.Search, none.Promoted));
        Assert.False(SupplierCatalogHttp.Flag("0"));
        Assert.Null(SupplierCatalogHttp.Flag("maybe"));
    }

    [Fact]
    public async Task CatalogImport_MergesTheMappingIntoTheOptions()
    {
        var form = new ImportForm
        {
            File = Upload("a.csv", 2),
            Options = /*lang=json,strict*/ """{ "delimiter": ";" }""",
            Mapping = /*lang=json,strict*/ """{ "columns": { "sku": "A" } }""",
        };

        var input = await SupplierCatalogHttp.ReadImportAsync(form, CancellationToken.None);
        var bare = await SupplierCatalogHttp.ReadImportAsync(new ImportForm { Options = "null" }, CancellationToken.None);

        Assert.Equal(("a.csv", 2, ";", "A"), (input.FileName, input.Content.Length, input.Options.Delimiter, input.Options.Columns!["sku"]));
        Assert.Equal((string.Empty, 0), (bare.FileName, bare.Content.Length));
        Assert.Null(bare.Options.Columns);
        _ = await Assert.ThrowsAsync<RequestValidationException>(() => SupplierCatalogHttp.ReadImportAsync(new ImportForm { Options = "{" }, CancellationToken.None));
    }

    [Fact]
    public async Task OriginDocument_CarriesTheItemsAndTheFileOnlyWhenSent()
    {
        var item = Guid.NewGuid();

        var full = await new OriginDocumentForm { ItemIds = [item], File = Upload("c.pdf", 3) }.ToInputAsync(CancellationToken.None);
        var empty = await new OriginDocumentForm { ItemIds = [] }.ToInputAsync(CancellationToken.None);
        var bare = await new OriginDocumentForm().ToInputAsync(CancellationToken.None);

        Assert.Equal([item], full.ItemIds);
        Assert.Equal(("c.pdf", 3), (full.File!.FileName, full.File.Content.Length));
        Assert.Null(empty.ItemIds);
        Assert.Null(bare.ItemIds);
        Assert.Null(bare.File);
    }

    [Fact]
    public async Task OrderAttachment_ReadsOnlyAFileWithinTheLimit()
    {
        var sent = await OrderAttachmentForm.ToCommandAsync(Guid.NewGuid(), new OrderAttachmentForm { Kind = "k", File = Upload("a.pdf", 2) }, CancellationToken.None);
        var empty = await OrderAttachmentForm.ToCommandAsync(Guid.NewGuid(), new OrderAttachmentForm { File = Upload("b.pdf", 0) }, CancellationToken.None);
        var none = await OrderAttachmentForm.ToCommandAsync(Guid.NewGuid(), form: null, CancellationToken.None);

        Assert.Equal(("k", "a.pdf", 2), (sent.Kind, sent.FileName, sent.Content.Length));
        Assert.Equal(("b.pdf", 0), (empty.FileName, empty.Content.Length));
        Assert.Equal((null, null, 0), (none.Kind, none.FileName, none.Content.Length));
    }

    [Fact]
    public async Task SupplierDocument_RefusesAFileOverTheLimit()
    {
        var requirement = Guid.NewGuid();

        var sent = await SupplierDocumentForm.ReadAsync(new SupplierDocumentForm { RequirementId = requirement, File = Upload("a.pdf", 2) }, CancellationToken.None);
        var none = await SupplierDocumentForm.ReadAsync(form: null, CancellationToken.None);

        Assert.Equal((requirement, "a.pdf", 2), (sent.RequirementId, sent.FileName, sent.File.Length));
        Assert.Equal((Guid.Empty, null, 0), (none.RequirementId, none.FileName, none.File.Length));
        _ = await Assert.ThrowsAsync<RequestValidationException>(() =>
            SupplierDocumentForm.ReadAsync(new SupplierDocumentForm { File = Upload("big.pdf", SupplierDocumentIntake.MaxBytes + 1) }, CancellationToken.None));
    }

    [Fact]
    public async Task SelfBillingAcceptance_RefusesAFileOverTheLimit()
    {
        var id = Guid.NewGuid();

        var sent = await SelfBillingAcceptanceForm.ReadAsync(id, new SelfBillingAcceptanceForm { Reference = "r", Document = Upload("a.pdf", 2) }, CancellationToken.None);
        var empty = await SelfBillingAcceptanceForm.ReadAsync(id, new SelfBillingAcceptanceForm { Document = Upload("a.pdf", 0) }, CancellationToken.None);
        var none = await SelfBillingAcceptanceForm.ReadAsync(id, form: null, CancellationToken.None);

        Assert.Equal((id, "r", 2), (sent.Id, sent.Reference, sent.Document.Length));
        Assert.Equal(0, empty.Document.Length);
        Assert.Equal(0, none.Document.Length);
        _ = await Assert.ThrowsAsync<RequestValidationException>(() =>
            SelfBillingAcceptanceForm.ReadAsync(id, new SelfBillingAcceptanceForm { Document = Upload("big.pdf", SupplierDocumentIntake.MaxBytes + 1) }, CancellationToken.None));
    }

    private static FormFile Upload(string name, int length) => new(new MemoryStream(new byte[length]), 0, length, "file", name);
}
