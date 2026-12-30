// <copyright file="EsterometroRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The classification rules, the dashboard and the classification preview of the esterometro module, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class EsterometroRulesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Rules = EsterometroTestSupport.Root + "/rules";

    /// <summary>A rule is created, listed, changed and deleted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Rule_IsCreatedChangedListedAndDeleted()
    {
        var world = await factory.SeedSdiWorldAsync("EsterometroRule");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostJsonAsync(Rules, new
        {
            code = "CUSTOM_DE_GOODS",
            name = "German goods",
            document_type = "TD18",
            supplier_region = "EU",
            supplier_country_code = "DE",
            transaction_nature = "GOODS",
            default_vat_rate = 22,
            default_deductibility_percent = 100,
            priority = 5,
            legal_reference = "Art. 38",
        });
        var rule = await created.DataAsync(HttpStatusCode.Created);
        var id = rule.Id();

        using var changed = await client.PutJsonAsync($"{Rules}/{id}", new
        {
            code = "CUSTOM_DE_GOODS",
            name = "German goods renamed",
            document_type = "TD18",
            supplier_region = "EU",
            transaction_nature = "GOODS",
            default_vat_rate = 10,
            default_deductibility_percent = 50,
            supplier_country_code = (string?)null,
            is_active = false,
        });
        var updated = await changed.DataAsync();
        using var listed = await client.GetAtAsync(Rules);
        var rows = (await listed.DataAsync()).EnumerateArray().ToList();
        using var deleted = await client.DeleteAtAsync($"{Rules}/{id}");
        using var deletedAgain = await client.DeleteAtAsync($"{Rules}/{id}");

        Assert.Equal("DE", rule.GetProperty("supplier_country_code").GetString());
        Assert.False(rule.GetProperty("is_global").GetBoolean());
        Assert.Equal("German goods renamed", updated.GetProperty("name").GetString());
        Assert.Equal(10m, updated.GetProperty("default_vat_rate").AsDecimal());
        Assert.False(updated.GetProperty("is_active").GetBoolean());
        Assert.Contains(rows, r => string.Equals(r.Id(), id, StringComparison.Ordinal));
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, deletedAgain.StatusCode);
    }

    /// <summary>The body of a rule is validated and a rule that does not exist is not found.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Rule_IsValidated()
    {
        var world = await factory.SeedSdiWorldAsync("EsterometroRuleInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PostJsonAsync(Rules, new { });
        using var invalid = await client.PostJsonAsync(Rules, new
        {
            code = "X",
            name = "X",
            document_type = "TD99",
            supplier_region = "MARS",
            // As in the original rules, the nature is a free text of at most 30 characters
            transaction_nature = new string('N', 31),
            default_vat_rate = 500,
            default_deductibility_percent = 500,
        });
        using var typed = await client.PostJsonAsync(Rules, new { code = new { }, default_vat_rate = "many", is_active = "maybe", priority = "high" });
        using var missing = await client.PutJsonAsync($"{Rules}/{Guid.NewGuid()}", new
        {
            code = "X",
            name = "X",
            document_type = "TD17",
            supplier_region = "EU",
            transaction_nature = "SERVICES",
            default_vat_rate = 22,
            default_deductibility_percent = 100,
        });

        var emptyBody = await empty.ReadJsonAsync();
        var invalidBody = await invalid.ReadJsonAsync();
        var typedBody = await typed.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True(emptyBody.HasError("code") && emptyBody.HasError("name") && emptyBody.HasError("document_type"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.True(invalidBody.HasError("document_type") && invalidBody.HasError("supplier_region") && invalidBody.HasError("transaction_nature"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        Assert.True(typedBody.HasError("code") && typedBody.HasError("default_vat_rate"));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    /// <summary>The global rules are listed but cannot be changed or deleted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task GlobalRules_AreListedAndReadOnly()
    {
        var world = await factory.SeedSdiWorldAsync("EsterometroGlobal");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var listed = await client.GetAtAsync(Rules);
        var rows = (await listed.DataAsync()).EnumerateArray().ToList();
        var global = rows.First(r => r.GetProperty("is_global").GetBoolean());
        using var changed = await client.PutJsonAsync($"{Rules}/{global.Id()}", new
        {
            code = "X",
            name = "X",
            document_type = "TD17",
            supplier_region = "EU",
            transaction_nature = "SERVICES",
            default_vat_rate = 22,
            default_deductibility_percent = 100,
        });
        using var deleted = await client.DeleteAtAsync($"{Rules}/{global.Id()}");

        Assert.Contains(rows, r => string.Equals(r.GetProperty("code").GetString(), "TD17_EU_SERVICES", StringComparison.Ordinal));
        Assert.Equal(HttpStatusCode.NotFound, changed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, deleted.StatusCode);
    }

    /// <summary>The classification preview suggests a type and warns about overrides.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ClassifyPreview_SuggestsTheTypeOfTheOperation()
    {
        var world = await factory.SeedSdiWorldAsync("EsterometroClassify");
        var supplier = await factory.AddForeignSupplierAsync(world.Tenant, "DE", "Berlin GmbH");
        var passive = await factory.AddPassiveInvoiceAsync(world.Tenant, supplier, "DE-1");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        const string Path = EsterometroTestSupport.Root + "/classify-preview";

        using var services = await client.PostJsonAsync(Path, new { supplier_country_code = "DE", transaction_nature = "SERVICES" });
        using var goods = await client.PostJsonAsync(Path, new { supplier_country_code = "FR", transaction_nature = "GOODS" });
        using var customs = await client.PostJsonAsync(Path, new { supplier_country_code = "US", transaction_nature = "GOODS", has_customs_import_bill = true });
        using var domestic = await client.PostJsonAsync(Path, new { supplier_country_code = "IT", transaction_nature = "DOMESTIC_RC", source_vat_nature = "N6.3" });
        using var sanMarino = await client.PostJsonAsync(Path, new { supplier_country_code = "SM", transaction_nature = "SAN_MARINO", supplier_charged_italian_vat = true });
        using var regularization = await client.PostJsonAsync(Path, new { supplier_country_code = "DE", transaction_nature = "SERVICES", regularization_trigger = "manual" });
        using var overridden = await client.PostJsonAsync(Path, new { supplier_country_code = "DE", transaction_nature = "SERVICES", override_document_type = "TD16" });
        using var foreignType = await client.PostJsonAsync(Path, new { supplier_country_code = "IT", transaction_nature = "SERVICES", override_document_type = "TD17" });
        using var fromPassive = await client.PostJsonAsync(Path, new { passive_invoice_id = passive });
        using var unknownPassive = await client.PostJsonAsync(Path, new { passive_invoice_id = Guid.NewGuid() });
        using var invalid = await client.PostJsonAsync(Path, new { supplier_country_code = "GERMANY", transaction_nature = "NOPE", override_document_type = "TD99", has_customs_import_bill = "yes please" });

        var servicesData = await services.DataAsync();
        var goodsData = await goods.DataAsync();
        var customsData = await customs.DataAsync();
        var domesticData = await domestic.DataAsync();
        var sanMarinoData = await sanMarino.DataAsync();
        var regularizationData = await regularization.DataAsync();
        var overriddenData = await overridden.DataAsync();
        var foreignTypeData = await foreignType.DataAsync();
        var passiveData = await fromPassive.DataAsync();
        Assert.Equal("TD17", servicesData.GetProperty("suggested_document_type").GetString());
        Assert.Equal("TD18", goodsData.GetProperty("suggested_document_type").GetString());
        Assert.False(customsData.GetProperty("requires_self_invoice").GetBoolean());
        Assert.Equal("TD16", domesticData.GetProperty("suggested_document_type").GetString());
        Assert.Equal("TD28", sanMarinoData.GetProperty("suggested_document_type").GetString());
        Assert.NotEmpty(sanMarinoData.GetProperty("compliance_warnings").EnumerateArray());
        Assert.Equal("TD20", regularizationData.GetProperty("suggested_document_type").GetString());
        Assert.True(overriddenData.GetProperty("is_type_overridden").GetBoolean());
        Assert.NotEmpty(foreignTypeData.GetProperty("compliance_warnings").EnumerateArray());
        Assert.Equal("DE", passiveData.GetProperty("supplier_country_code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, unknownPassive.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
    }

    /// <summary>The dashboard counts the self-invoices of the company.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Dashboard_SummarizesTheSelfInvoices()
    {
        var world = await factory.SeedSdiWorldAsync("EsterometroDashboard");
        var supplier = await factory.AddForeignSupplierAsync(world.Tenant, "DE", "Berlin GmbH");
        var passive = await factory.AddPassiveInvoiceAsync(world.Tenant, supplier, "DE-2");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.GetAtAsync(EsterometroTestSupport.Root + "/dashboard");
        using var generated = await client.PostJsonAsync($"{EsterometroTestSupport.Root}/self-invoices/from-passive/{passive}", new { });
        using var filled = await client.GetAtAsync(EsterometroTestSupport.Root + "/dashboard");

        var emptyData = await empty.DataAsync();
        var filledData = await filled.DataAsync();
        Assert.Equal(HttpStatusCode.Created, generated.StatusCode);
        Assert.Equal(0, emptyData.GetProperty("counts").GetProperty("total").GetInt32());
        Assert.Equal(1, filledData.GetProperty("counts").GetProperty("total").GetInt32());
        Assert.NotEmpty(filledData.GetProperty("by_document_type").EnumerateArray());
    }

    /// <summary>The routes need a session and the module, and writes need write access.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Routes_AreProtected()
    {
        var world = await factory.SeedSdiWorldAsync("EsterometroAccess");
        var deniedEmail = await factory.AddEsterometroDeniedMemberAsync(world.Tenant);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var unauthenticated = await anonymous.GetAtAsync(Rules);
        using var forbidden = await denied.GetAtAsync(Rules);
        using var forbiddenDashboard = await denied.GetAtAsync(EsterometroTestSupport.Root + "/dashboard");
        using var forbiddenPreview = await denied.PostJsonAsync(EsterometroTestSupport.Root + "/classify-preview", new { });
        using var readOnly = await reader.PostJsonAsync(Rules, new { });
        using var readOnlyDelete = await reader.DeleteAtAsync($"{Rules}/{Guid.NewGuid()}");
        using var read = await reader.GetAtAsync(Rules);

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenDashboard.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenPreview.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnlyDelete.StatusCode);
        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
    }
}
