// <copyright file="BondedWarehouseRegisterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.BondedWarehousesTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// HTTP integration tests of the guarantee ledger, the IVA warehouse register, the AEO console and the exports.
/// </summary>
/// <param name="factory">The API factory.</param>
public sealed class BondedWarehouseRegisterTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Register = Root + "/vat-register";

    private const string Extraction = Register + "/extraction";

    private const string Audits = Root + "/aeo/audits";

    private const string Reconciliation = Root + "/aeo/reconciliation";

    /// <summary>Loads and extractions keep the register balance and issue the self-invoice.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task VatRegister_LoadPreviewAndExtraction()
    {
        var world = await factory.SeedInvoicingWorldAsync("BondVatA");
        var other = await factory.SeedInvoicingWorldAsync("BondVatB");
        var (warehouse, product) = await factory.SeedBondedMasterDataAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var otherClient = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var anonymous = factory.CreateClient();
        var self = await factory.AddPartyContactAsync(world.Tenant, ContactTypes.Customer, "Own company");

        // The self-invoice of an extraction is dated on the movement, and needs an open fiscal period there.
        var year = await client.CreateFiscalYearAsync(2030);
        _ = await client.CreateFiscalPeriodAsync(year.Id(), 2030, 3);
        var depot = (await CreatedAsync(client, $"{Root}/authorizations", AuthorizationBody(warehouse, "IT-VAT-1", "VatDepot_Art50Bis"))).Id();
        var customs = (await CreatedAsync(client, $"{Root}/authorizations", AuthorizationBody(warehouse, "IT-CUS-1"))).Id();

        var load = await CreatedAsync(client, Register + "/inbound", Load(depot, product));
        Assert.Equal(1, load.GetProperty("register_progressive_number").GetInt32());

        using var wrongRegime = await client.PostJsonAsync(Register + "/inbound", Load(customs, product));
        using var badType = await client.PostJsonAsync(Register + "/inbound", new { authorization_id = depot, movement_type = "nope" });
        using var foreign = await otherClient.PostJsonAsync(Register + "/inbound", Load(depot, product));
        using var forbidden = await reader.PostJsonAsync(Register + "/inbound", Load(depot, product));
        using var unauthorized = await anonymous.GetAtAsync(Register);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongRegime.StatusCode);
        Assert.Contains("regime_not_vat_depot", await wrongRegime.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badType.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);

        using var preview = await client.PostJsonAsync(Extraction + "/preview", Extract(depot, product, self, 4));
        var previewed = (await preview.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data");
        Assert.Equal("1100.00", previewed.GetProperty("total_taxable_extraction_base").GetString());
        Assert.Equal("242.00", previewed.GetProperty("vat_amount").GetString());
        Assert.True(previewed.GetProperty("sufficient_stock").GetBoolean());

        using var noF24 = await client.PostJsonAsync(Extraction, Extract(depot, product, self, 4, "Extraction_TD23"));
        using var tooMuch = await client.PostJsonAsync(Extraction, Extract(depot, product, self, 40));
        using var noContact = await client.PostJsonAsync(Extraction, Extract(depot, product, Guid.NewGuid(), 4));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noF24.StatusCode);
        Assert.Contains("insufficient_depot_stock", await tooMuch.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Contains("self_contact_missing", await noContact.Content.ReadAsStringAsync(), StringComparison.Ordinal);

        var extracted = await CreatedAsync(client, Extraction, Extract(depot, product, self, 4));
        Assert.Equal(2, extracted.GetProperty("register_progressive_number").GetInt32());
        Assert.Equal("TD22", extracted.GetProperty("sdi_document_type").GetString());
        Assert.NotEqual(Guid.Empty, extracted.GetProperty("self_invoice_id").GetGuid());

        var rows = await ReadDataAsync(client, $"{Register}?authorization_id={depot}&date_from=2030-01-01&date_to=2030-12-31");
        var foreignRows = await ReadDataAsync(otherClient, Register);
        Assert.Equal(2, rows.GetArrayLength());
        Assert.Equal(0, foreignRows.GetArrayLength());
    }

    /// <summary>The guarantee ledger and plafond follow the entries; the reconciliation writes the audit log.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task GuaranteeAndAeoConsole()
    {
        var world = await factory.SeedInvoicingWorldAsync("BondAeoA");
        var other = await factory.SeedInvoicingWorldAsync("BondAeoB");
        var (warehouse, product) = await factory.SeedBondedMasterDataAsync(world.Tenant);
        await SeedStockAsync(world.Tenant, warehouse, product, 9m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var otherClient = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var customs = (await CreatedAsync(client, $"{Root}/authorizations", AuthorizationBody(warehouse, "IT-AEO-1", ceiling: 400m))).Id();
        var depot = (await CreatedAsync(client, $"{Root}/authorizations", AuthorizationBody(warehouse, "IT-AEO-2", "VatDepot_Art50Bis"))).Id();
        var lot = (await CreatedAsync(client, $"{Root}/mrn-lots", LotBody(Guid.Parse(customs), product, "30IT00000000000101"))).Id();
        _ = await CreatedAsync(client, $"{Root}/mrn-lots/discharge", new
        {
            authorization_id = customs,
            discharge_type = "UsualHandling_Annex71_03",
            allocation_method = "Specific_MRN",
            discharge_date = "2030-01-11",
            allocations = new[] { new { mrn_lot_id = lot, quantity = 1 } },
            usual_handling_code = "Labeling",
        });

        var plafond = await ReadDataAsync(client, $"{Root}/cgu/plafond");
        var ledger = await ReadDataAsync(client, $"{Root}/cgu/ledger?authorization_id={customs}&direction=Engage&date_to=2999-01-01");
        var foreignLedger = await ReadDataAsync(otherClient, $"{Root}/cgu/ledger");
        Assert.Equal("IT-AEO-1", Assert.Single(plafond.EnumerateArray()).GetProperty("authorization_code").GetString());
        Assert.Equal(1, ledger.GetArrayLength());
        Assert.Equal(0, foreignLedger.GetArrayLength());

        var body = new
        {
            authorization_id = customs,
            audit_date = "2030-04-01",
            partner_checks = new object[]
            {
                new { partner_or_carrier_name = "Secure", partner_aeo_status = "AEOF", security_seal_verified = true },
                new { partner_or_carrier_name = "Plain", partner_aeo_status = "None", security_seal_verified = true },
                new { partner_or_carrier_name = "Broken", partner_aeo_status = "AEOS", security_seal_verified = false },
            },
        };
        var result = await CreatedAsync(client, Reconciliation, body);
        Assert.Equal(6, result.GetProperty("audits").GetArrayLength());

        using var vatDepot = await client.PostJsonAsync(Reconciliation, new { authorization_id = depot });
        using var foreign = await otherClient.PostJsonAsync(Reconciliation, new { authorization_id = customs });
        using var forbidden = await reader.PostJsonAsync(Reconciliation, body);
        using var badCheck = await client.PostJsonAsync(Reconciliation, new { authorization_id = customs, partner_checks = new object[] { new { } } });
        Assert.Contains("regime_not_customs_warehouse", await vatDepot.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badCheck.StatusCode);

        var audits = await ReadDataAsync(client, $"{Audits}?authorization_id={customs}&audit_type=Security_Partner_Check&discrepancy_status=Critical_Alert_ADM_UDSC");
        var dashboard = await ReadDataAsync(client, $"{Root}/aeo/dashboard");
        Assert.Equal(1, audits.GetArrayLength());
        Assert.True(dashboard.GetProperty("audits_last_90_days").GetInt32() >= 0);
    }

    /// <summary>Every register exports as CSV and PDF; unknown names are not found.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Exports_AreCsvOrPdf()
    {
        var world = await factory.SeedInvoicingWorldAsync("BondExport");
        var (warehouse, product) = await factory.SeedBondedMasterDataAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var customs = (await CreatedAsync(client, $"{Root}/authorizations", AuthorizationBody(warehouse, "IT-EXP-1"))).Id();
        _ = await CreatedAsync(client, $"{Root}/mrn-lots", LotBody(Guid.Parse(customs), product, "30IT00000000000201"));

        foreach (var dataset in new[] { "mrn-lots", "cgu-ledger", "vat-register", "aeo-audits" })
        {
            using var csv = await client.GetAtAsync($"{Root}/exports/{dataset}.csv");
            using var pdf = await client.GetAtAsync($"{Root}/exports/{dataset}.pdf");
            Assert.Equal(HttpStatusCode.OK, csv.StatusCode);
            Assert.Equal("text/csv", csv.Content.Headers.ContentType?.MediaType);
            Assert.Equal(HttpStatusCode.OK, pdf.StatusCode);
            Assert.Equal("application/pdf", pdf.Content.Headers.ContentType?.MediaType);
        }

        using var lots = await client.GetAtAsync($"{Root}/exports/mrn-lots.csv");
        using var unknown = await client.GetAtAsync($"{Root}/exports/other.csv");
        using var badFormat = await client.GetAtAsync($"{Root}/exports/mrn-lots.xlsx");
        Assert.Contains("30IT00000000000201", await lots.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, badFormat.StatusCode);
    }

    private static object Load(string authorization, Guid product) => new
    {
        authorization_id = authorization,
        movement_type = "Inbound_FreeCirculation",
        movement_date = "2030-02-01",
        product_id = product,
        lot_reference = "L1",
        quantity = 10,
        base_goods_value = 2500,
    };

    private static object Extract(string authorization, Guid product, Guid contact, int quantity, string type = "Extraction_TD22") => new
    {
        authorization_id = authorization,
        movement_type = type,
        movement_date = "2030-03-01",
        product_id = product,
        lot_reference = "L1",
        quantity,
        base_goods_value = 1000,
        storage_and_processing_services_value = 100,
        self_contact_id = contact,
    };

    private Task<bool> SeedStockAsync(Guid tenant, Guid warehouse, Guid product, decimal onHand) =>
        factory.InGlobalScopeAsync(async context =>
        {
            T Add<T>(T entity)
                where T : class, Domain.Primitives.ITenantEntity
            {
                entity.AssignTenant(tenant);
                _ = context.Add(entity);
                return entity;
            }

            var zone = Add(new WarehouseZone(warehouse, "BZ", "Storage"));
            var aisle = Add(new WarehouseAisle(zone.Id, "A1"));
            var rack = Add(new WarehouseRack(aisle.Id, "R1"));
            var bin = Add(new WarehouseBin(rack.Id, "B1", "BIN-BOND"));
            var category = Add(new StockItemCategory("BCAT", "Bonded"));
            var item = new StockItem(category.Id, "BITEM", "Bonded item");
            item.Link(null, product);
            _ = Add(item);
            var quant = new StockQuant(bin.Id, item.Id, lotId: null);
            quant.Add(onHand);
            _ = Add(quant);
            _ = await context.SaveChangesAsync();
            return true;
        });
}
