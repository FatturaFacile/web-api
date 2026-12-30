// <copyright file="AssociationsNonProfitTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>HTTP tests of the network figures, the donor certificates and the non-profit overview (T2-19).</summary>
/// <param name="factory">The API factory.</param>
public sealed class AssociationsNonProfitTests(AssociationsFactory factory) : IClassFixture<AssociationsFactory>
{
    private const string Root = "/api/v1/associations";

    private const string Base = Root + "/nonprofit";

    /// <summary>Every route needs a user and the capability; unknown certificates are not found.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Routes_EnforceAccess()
    {
        var seed = await factory.SeedDeskAsync();
        using var anonymous = factory.CreateHttpsClient();
        using var reader = await factory.CreateBearerClientAsync(seed.Base.Base.World.ReaderEmail);
        using var owner = await factory.CreateBearerClientAsync(seed.Base.Base.World.OwnerEmail);
        var routes = new[]
        {
            $"{Root}/network/figures", $"{Base}/dashboard", $"{Base}/certificates", $"{Base}/certificates/preview",
            $"{Base}/certificates/{Guid.NewGuid()}/pdf", $"{Base}/ade-donations/2025", $"{Base}/donation-slip",
        };
        foreach (var route in routes)
        {
            using var unauthenticated = await anonymous.GetAsync(route);
            Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
            using var forbidden = await reader.GetAsync(route);
            Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        }

        using var write = await reader.PostAsJsonAsync($"{Base}/defaults", new { });
        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
        using var pdf = await owner.GetAsync($"{Base}/certificates/{Guid.NewGuid()}/pdf");
        Assert.Equal(HttpStatusCode.NotFound, pdf.StatusCode);
        using var cancel = await owner.PostAsJsonAsync($"{Base}/certificates/{Guid.NewGuid()}/cancel", new { reason = "x" });
        Assert.Equal(HttpStatusCode.NotFound, cancel.StatusCode);
        using var year = await owner.GetAsync($"{Base}/dashboard?year=1");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, year.StatusCode);
    }

    /// <summary>The defaults are created once and show on the dashboard.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Defaults_AreAppliedOnce()
    {
        var seed = await factory.SeedDeskAsync();
        using var owner = await factory.CreateBearerClientAsync(seed.Base.Base.World.OwnerEmail);
        using var unknown = await owner.PostAsJsonAsync($"{Base}/defaults", new { amounts = new Dictionary<string, decimal> { ["NOPE"] = 1m } });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        var body = new { amounts = new Dictionary<string, decimal> { ["ACTIVE"] = 50m }, family_discount_percentage = 10, fund_templates = true };
        using var first = await owner.PostAsJsonAsync($"{Base}/defaults", body);
        Assert.Equal(3, (await first.DataAsync(HttpStatusCode.Created)).GetProperty("funds").GetInt32());
        using var second = await owner.PostAsJsonAsync($"{Base}/defaults", body);
        var again = await second.DataAsync(HttpStatusCode.Created);
        Assert.Equal(0, again.GetProperty("membership_types").GetInt32());
        Assert.Equal(0, again.GetProperty("fee_plans").GetInt32());
        Assert.Equal(0, again.GetProperty("funds").GetInt32());
        using var dashboard = await owner.GetAsync($"{Base}/dashboard");
        Assert.Equal(JsonValueKind.Number, (await dashboard.DataAsync()).GetProperty("funds").GetProperty("total").ValueKind);
    }

    /// <summary>Certificates are previewed, issued once, printed, exported and cancelled.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Certificates_HaveALifeCycle()
    {
        var seed = await factory.SeedDeskAsync();
        var tenant = seed.Base.Base.World.Tenant;
        using var owner = await factory.CreateBearerClientAsync(seed.Base.Base.World.OwnerEmail);
        string name;
        string code;
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var protector = scope.ServiceProvider.GetRequiredService<ISecretProtector>();
            name = protector.Protect("Anna Verdi");
            code = protector.Protect("VRDNNA80A01H501U");
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var company = await db.Set<Tenant>().IgnoreQueryFilters().SingleAsync(t => t.Id == tenant);
            company.SetFiscalIdentifiers("01234567890", vatNumber: null, uidNumber: null);

            // The tax code of the donor and the file for the revenue agency belong to the Italian jurisdiction
            company.ChangeCountry("IT");
            _ = await db.SaveChangesAsync();
        }

        var donorId = await AddAsync(tenant, new AssociationDonor { NameProtected = name, TaxCodeProtected = code });
        var uncoded = await AddAsync(tenant, new AssociationDonor { NameProtected = name });
        var day = new DateOnly(2025, 3, 1);
        _ = await AddAsync(tenant, new AssociationDonation { DonorId = donorId, Amount = 30m, ReceivedOn = day, IsTaxDeductible = true, PaymentChannel = "bank_transfer" });
        _ = await AddAsync(tenant, new AssociationDonation { DonorId = donorId, Amount = 10m, ReceivedOn = day, NonDeductibleReason = "cash_not_traceable_art_83" });
        _ = await AddAsync(tenant, new AssociationDonation { DonorId = uncoded, Amount = 5m, ReceivedOn = day, IsTaxDeductible = true });

        using var preview = await owner.GetAsync($"{Base}/certificates/preview?year=2025&donor_id={donorId}");
        var row = (await preview.DataAsync())[0];
        Assert.Equal(30m, row.GetProperty("total_deductible_amount").GetDecimal());
        Assert.Equal(10m, row.GetProperty("total_non_deductible_amount").GetDecimal());

        using var invalid = await owner.PostAsJsonAsync($"{Base}/certificates", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        using var foreign = await owner.PostAsJsonAsync($"{Base}/certificates", new { year = 2025, donor_ids = new[] { Guid.NewGuid() } });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreign.StatusCode);

        using var issued = await owner.PostAsJsonAsync($"{Base}/certificates", new { year = 2025, donor_ids = new[] { donorId, uncoded } });
        var result = await issued.DataAsync(HttpStatusCode.Created);
        var certificate = result.GetProperty("issued")[0];
        Assert.Equal("tax_code_missing", result.GetProperty("skipped")[0].GetProperty("reason").GetString());
        var path = $"{Base}/certificates/{certificate.GetProperty("id").GetString()}";
        using var twice = await owner.PostAsJsonAsync($"{Base}/certificates", new { year = 2025, donor_ids = new[] { donorId } });
        Assert.Equal(0, (await twice.DataAsync(HttpStatusCode.Created)).GetProperty("issued").GetArrayLength());

        using var list = await owner.GetAsync($"{Base}/certificates?year=2025");
        Assert.Equal("Anna Verdi", (await list.DataAsync())[0].GetProperty("holder").GetProperty("name").GetString());
        using var pdf = await owner.GetAsync($"{path}/pdf");
        Assert.Equal("application/pdf", pdf.Content.Headers.ContentType?.MediaType);
        using var ade = await owner.GetAsync($"{Base}/ade-donations/2025");
        Assert.Contains("VRDNNA80A01H501U", await ade.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal("2", ade.Headers.GetValues("X-Excluded").Single());

        using var noReason = await owner.PostAsJsonAsync($"{path}/cancel", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noReason.StatusCode);
        using var cancelled = await owner.PostAsJsonAsync($"{path}/cancel", new { reason = "Wrong name" });
        Assert.Equal(JsonValueKind.String, (await cancelled.DataAsync()).GetProperty("cancelled_at").ValueKind);
        using var again = await owner.PostAsJsonAsync($"{path}/cancel", new { reason = "Wrong name" });
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
    }

    /// <summary>The donation slip needs a Swiss account and a complete address.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task DonationSlip_NeedsAnAccount()
    {
        var seed = await factory.SeedDeskAsync();
        var tenant = seed.Base.Base.World.Tenant;
        using var owner = await factory.CreateBearerClientAsync(seed.Base.Base.World.OwnerEmail);
        using var missing = await owner.GetAsync($"{Base}/donation-slip");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var company = await db.Set<Tenant>().IgnoreQueryFilters().SingleAsync(t => t.Id == tenant);
            company.ChangeIban("CH9300762011623852957");
            _ = company.UpdatePreferences("company", new Dictionary<string, JsonElement>(StringComparer.Ordinal)
            {
                ["street"] = JsonSerializer.SerializeToElement("Via Esempio"),
                ["house_number"] = JsonSerializer.SerializeToElement("1"),
                ["postal_code"] = JsonSerializer.SerializeToElement("6900"),
                ["city"] = JsonSerializer.SerializeToElement("Lugano"),
                ["country"] = JsonSerializer.SerializeToElement("CH"),
            });
            _ = await db.SaveChangesAsync();
        }

        using var slip = await owner.GetAsync($"{Base}/donation-slip?message=Grazie");
        Assert.Equal("application/pdf", slip.Content.Headers.ContentType?.MediaType);
    }

    /// <summary>A parent sees counts only for the affiliates with a consent in force.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Figures_NeedAConsentInForce()
    {
        var seed = await factory.SeedDeskAsync();
        var world = seed.Base.Base.World;
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var empty = await owner.GetAsync($"{Root}/network/figures");
        Assert.Equal(0, (await empty.DataAsync()).GetProperty("affiliates").GetArrayLength());
        _ = await AddAsync(world.Foreign, new AssociationNetworkLink { ParentTenantId = world.Tenant, RequestedAt = DateTime.UtcNow, Status = AssociationNetworkLink.ActiveStatus, ConsentGrantedAt = DateTime.UtcNow });
        using var figures = await owner.GetAsync($"{Root}/network/figures");
        var data = await figures.DataAsync();
        Assert.Equal(world.Foreign, data.GetProperty("affiliates")[0].GetProperty("tenant_id").GetGuid());
        Assert.Equal(0, data.GetProperty("totals").GetProperty("members").GetInt32());
    }

    /// <summary>Minutes approved by someone else cannot be overwritten by a stale edit.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Minutes_RefuseAStaleWrite()
    {
        var seed = await factory.SeedDeskAsync();
        var tenant = seed.Base.Base.World.Tenant;
        var id = await AddAsync(tenant, new AssociationMinutes { MeetingId = Guid.NewGuid(), Title = "Draft", BodyProtected = "x" });
        await using var first = factory.Services.CreateAsyncScope();
        await using var second = factory.Services.CreateAsyncScope();
        var stale = first.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var winner = second.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var edited = await stale.Set<AssociationMinutes>().IgnoreQueryFilters().SingleAsync(m => m.Id == id);
        var approved = await winner.Set<AssociationMinutes>().IgnoreQueryFilters().SingleAsync(m => m.Id == id);
        approved.Status = "approved";
        _ = await winner.SaveChangesAsync();
        edited.BodyProtected = "y";
        _ = await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => stale.SaveChangesAsync());
    }

    private async Task<Guid> AddAsync<T>(Guid tenant, T entity)
        where T : class, Domain.Primitives.ITenantEntity, Domain.Primitives.IEntity
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        entity.AssignTenant(tenant);
        _ = db.Add(entity);
        _ = await db.SaveChangesAsync();
        return entity.Id;
    }
}
