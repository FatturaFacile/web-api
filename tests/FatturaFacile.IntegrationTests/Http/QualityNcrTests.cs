// <copyright file="QualityNcrTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>NCRs, certificates and quality analytics over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class QualityNcrTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const HttpStatusCode Invalid = HttpStatusCode.UnprocessableEntity;

    private static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00];

    /// <summary>A lot is quarantined, scrapped and the critical NCR is closed once it is downgraded.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Ncr_Quarantines_Scraps_AndCloses()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("NcrScrap");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var product = await factory.AddQualityProductAsync(world.Tenant);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var (lot, _) = await factory.ReceiveLotAsync(client, world, "NCR-S1");

        await client.QualityAsync(HttpMethod.Post, "ncrs", Invalid, new { quantity = -1, currency = "CHFF", product_id = Guid.NewGuid() });
        var opened = await client.QualityAsync(HttpMethod.Post, "ncrs", HttpStatusCode.Created, new
        {
            title = "Cracked",
            source_type = "supplier_defect",
            severity = "critical",
            product_id = product,
            lot_id = lot,
            lot_code = "NCR-S1",
            supplier_id = world.Supplier,
            quantity = 5,
            unit_cost = 10,
            origin_location_id = world.Bin,
        });
        var id = opened.Id();
        Assert.Equal("open", opened.GetProperty("status").GetString());
        Assert.True(opened.GetProperty("is_quarantined").GetBoolean());
        Assert.Equal(StockLot.ComplianceQuarantine, await LotStatusAsync(lot));
        Assert.Equal(0m, await factory.OnHandAsync(world.LotItem, world.Bin));

        await client.QualityAsync(HttpMethod.Post, $"ncrs/{id}/close", Invalid);
        await reader.QualityAsync(HttpMethod.Post, $"ncrs/{id}/disposition", HttpStatusCode.Forbidden, new { disposition = "scrap" });
        await client.QualityAsync(HttpMethod.Post, $"ncrs/{id}/disposition", Invalid, new { disposition = "pending" });
        var changed = await client.QualityAsync(HttpMethod.Put, $"ncrs/{id}", HttpStatusCode.OK, new { admin_cost = 7 });
        Assert.Equal(7, changed.GetProperty("copq").GetProperty("total").GetDecimal());
        var scrapped = await client.QualityAsync(HttpMethod.Post, $"ncrs/{id}/disposition", HttpStatusCode.OK, new { disposition = "scrap" });
        Assert.Equal("dispositioned", scrapped.GetProperty("status").GetString());
        Assert.Equal(57, scrapped.GetProperty("copq").GetProperty("total").GetDecimal());
        Assert.NotEqual(JsonValueKind.Null, scrapped.GetProperty("documents").GetProperty("scrap_writeoff_id").ValueKind);
        await client.QualityAsync(HttpMethod.Post, $"ncrs/{id}/disposition", Invalid, new { disposition = "scrap" });
        await client.QualityAsync(HttpMethod.Post, $"ncrs/{id}/close", Invalid);
        await client.QualityAsync(HttpMethod.Put, $"ncrs/{id}", HttpStatusCode.OK, new { severity = "minor" });
        var closed = await client.QualityAsync(HttpMethod.Post, $"ncrs/{id}/close", HttpStatusCode.OK);
        Assert.Equal("closed", closed.GetProperty("status").GetString());
        await client.QualityAsync(HttpMethod.Put, $"ncrs/{id}", Invalid, new { title = "late" });
        await client.QualityAsync(HttpMethod.Get, $"ncrs/{Guid.NewGuid()}", HttpStatusCode.NotFound);

        var listed = await reader.QualityAsync(HttpMethod.Get, $"ncrs?status=closed&source_type=supplier_defect&supplier_id={world.Supplier}&lot_id={lot}&severity=minor&disposition=scrap&product_id={product}&q=crack", HttpStatusCode.OK);
        Assert.Equal(1, listed.GetArrayLength());
        foreach (var status in new[] { "open", "dispositioned", "cancelled" })
        {
            Assert.Equal(0, (await reader.QualityAsync(HttpMethod.Get, $"ncrs?status={status}", HttpStatusCode.OK)).GetArrayLength());
        }

        var copq = await reader.QualityAsync(HttpMethod.Get, $"copq-analytics?from=2000-01-01&supplier_id={world.Supplier}", HttpStatusCode.OK);
        Assert.Equal(57, copq.GetProperty("kpis").GetProperty("total_copq").GetDecimal());
        Assert.Equal(50, copq.GetProperty("breakdown").GetProperty("scrap").GetDecimal());
        await reader.QualityAsync(HttpMethod.Get, "copq-analytics?from=x", Invalid);
        await reader.QualityAsync(HttpMethod.Get, "copq-analytics?from=2030-01-02&to=2030-01-01", Invalid);
    }

    /// <summary>A failed inbound inspection is returned to the supplier or used as it is.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Ncr_ReturnsToTheSupplier_OrUsesAsIs()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("NcrReturn");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var product = await factory.AddQualityProductAsync(world.Tenant);
        var plan = await client.QualityAsync(HttpMethod.Post, "control-plans", HttpStatusCode.Created, new
        {
            code = "R-1",
            name = "Inbound",
            product_id = product,
            trigger_stage = "inbound_goods_receipt",
            sampling_method = "every_unit",
            parameters = new[] { new { name = "Look", check_type = "pass_fail_visual" } },
        });
        var parameter = plan.GetProperty("parameters")[0].Id();

        async Task<(Guid Lot, string Ncr)> FailAsync(string lotNumber)
        {
            var (lot, receipt) = await factory.ReceiveLotAsync(client, world, lotNumber);
            var inspections = await client.QualityAsync(HttpMethod.Post, "inspections", HttpStatusCode.Created, new { trigger_stage = "inbound_goods_receipt", product_id = product, quantity = 1, lot_id = lot, lot_code = lotNumber, source_type = "purchase_receipt", source_id = receipt, supplier_id = world.Supplier });
            var failed = await client.QualityAsync(HttpMethod.Post, $"inspections/{inspections[0].Id()}/measurements", HttpStatusCode.OK, new { complete = true, measurements = new[] { new { parameter_id = parameter, passed = false } } });
            return (lot, failed.GetProperty("ncr_id").GetString()!);
        }

        var (_, returned) = await FailAsync("NCR-R1");
        await client.QualityAsync(HttpMethod.Post, $"ncrs/{returned}/disposition", Invalid, new { disposition = "rework" });
        await client.QualityAsync(HttpMethod.Put, $"ncrs/{returned}", HttpStatusCode.OK, new { quantity = 2 });
        var sent = await client.QualityAsync(HttpMethod.Post, $"ncrs/{returned}/disposition", HttpStatusCode.OK, new { disposition = "return_to_vendor", return_cost = 12 });
        Assert.NotEqual(JsonValueKind.Null, sent.GetProperty("documents").GetProperty("supplier_return_id").ValueKind);

        var (usedLot, used) = await FailAsync("NCR-R2");
        await client.QualityAsync(HttpMethod.Post, $"ncrs/{used}/disposition", Invalid, new { disposition = "use_as_is" });
        var accepted = await client.QualityAsync(HttpMethod.Post, $"ncrs/{used}/disposition", HttpStatusCode.OK, new { disposition = "use_as_is", disposition_notes = "Cosmetic" });
        Assert.True(accepted.GetProperty("concession_granted").GetBoolean());
        Assert.Equal(StockLot.ComplianceReleased, await LotStatusAsync(usedLot));

        var manual = await client.QualityAsync(HttpMethod.Post, "ncrs", HttpStatusCode.Created, new { title = "No source", source_type = "internal_production", severity = "minor", quantity = 1 });
        foreach (var disposition in new[] { "scrap", "return_to_vendor", "rework" })
        {
            await client.QualityAsync(HttpMethod.Post, $"ncrs/{manual.Id()}/disposition", Invalid, new { disposition });
        }
    }

    /// <summary>Evidence is uploaded, a certificate is issued and downloaded, and the chart is computed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Evidence_Certificates_AndControlCharts()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("NcrCert");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var product = await factory.AddQualityProductAsync(world.Tenant);
        var plan = await client.QualityAsync(HttpMethod.Post, "control-plans", HttpStatusCode.Created, new
        {
            code = "C-1",
            name = "Shipment",
            product_id = product,
            trigger_stage = "pre_shipment",
            sampling_method = "every_unit",
            parameters = new object[]
            {
                new { name = "Diameter", check_type = "quantitative_measurement", lower_limit = 9m, upper_limit = 11m },
                new { name = "Photo", check_type = "photo_evidence" },
            },
        });
        var parameters = plan.GetProperty("parameters");
        var (diameter, photo) = (parameters[0].Id(), parameters[1].Id());
        var opened = await client.QualityAsync(HttpMethod.Post, "inspections", HttpStatusCode.Created, new { trigger_stage = "pre_shipment", product_id = product, quantity = 2 });
        var id = opened[0].Id();

        await client.QualityAsync(HttpMethod.Post, $"inspections/{id}/certificates", Invalid, new { locale = "it" });
        Assert.Equal(Invalid, await client.UploadEvidenceAsync(id, photo, "a.exe", Png));
        Assert.Equal(Invalid, await client.UploadEvidenceAsync(id, photo, "a.png", [1, 2, 3]));
        Assert.Equal(Invalid, await client.UploadEvidenceAsync(id, diameter, "a.png", Png));
        Assert.Equal(HttpStatusCode.Created, await client.UploadEvidenceAsync(id, photo, "a.png", Png));
        Assert.Equal(HttpStatusCode.Created, await client.UploadEvidenceAsync(id, photo, "b.png", Png));
        await client.QualityAsync(HttpMethod.Post, $"inspections/{id}/measurements", HttpStatusCode.OK, new
        {
            complete = true,
            measurements = new[] { new { parameter_id = diameter, sample_index = 1, measured_value = 9.5m }, new { parameter_id = diameter, sample_index = 2, measured_value = 10.5m } },
        });

        await client.QualityAsync(HttpMethod.Post, $"inspections/{id}/certificates", Invalid, new { locale = "xx", delivery_note_id = Guid.NewGuid() });
        var full = await client.QualityAsync(HttpMethod.Post, $"inspections/{id}/certificates", HttpStatusCode.Created, new { locale = "de" });
        await client.QualityAsync(HttpMethod.Post, $"inspections/{id}/certificates", HttpStatusCode.Created, new { locale = "fr-CH", certificate_type = "2.1" });
        Assert.Equal(2, (await client.QualityAsync(HttpMethod.Get, $"inspections/{id}/certificates", HttpStatusCode.OK)).GetArrayLength());
        using var pdf = await client.GetAtAsync($"{QualityNcrTestSupport.Root}/certificates/{full.Id()}/download");
        Assert.Equal("application/pdf", pdf.Content.Headers.ContentType?.MediaType);
        await client.QualityAsync(HttpMethod.Get, $"certificates/{Guid.NewGuid()}/download", HttpStatusCode.NotFound);

        var chart = await client.QualityAsync(HttpMethod.Get, $"spc-charts?parameter_id={diameter}&product_id={product}&from=2000-01-01&to=2100-01-01&limit=5", HttpStatusCode.OK);
        Assert.Equal(10m, chart.GetProperty("mean").GetDecimal());
        Assert.Equal(1, chart.GetProperty("subgroup_count").GetInt32());
        await client.QualityAsync(HttpMethod.Get, $"spc-charts?parameter_id={photo}", Invalid);
        await client.QualityAsync(HttpMethod.Get, "spc-charts?limit=0", Invalid);
        await client.QualityAsync(HttpMethod.Get, $"spc-charts?parameter_id={Guid.NewGuid()}", HttpStatusCode.NotFound);
    }

    private Task<string?> LotStatusAsync(Guid lot) =>
        factory.InGlobalScopeAsync(async ctx => (await ctx.StockLots.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == lot))!.ComplianceStatus);
}
