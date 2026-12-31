// <copyright file="AssociationsFeeCampaignTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>HTTP tests of the yearly fee run and its notices (T2-20).</summary>
/// <param name="factory">The API factory.</param>
public sealed class AssociationsFeeCampaignTests(AssociationsFactory factory) : IClassFixture<AssociationsFactory>
{
    private const string Root = "/api/v1/associations";

    private const string Base = Root + "/nonprofit/fee-campaigns";

    private static int Year => DateTime.UtcNow.Year;

    private static string Today => DateTime.UtcNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    /// <summary>Every route needs a user and the capability; an unknown campaign is not found.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Routes_EnforceAccess()
    {
        var seed = await factory.SeedDeskAsync();
        using var anonymous = factory.CreateHttpsClient();
        using var reader = await factory.CreateBearerClientAsync(seed.Base.Base.World.ReaderEmail);
        using var owner = await factory.CreateBearerClientAsync(seed.Base.Base.World.OwnerEmail);
        var id = Guid.NewGuid();
        var reads = new[] { Base, $"{Base}/{id}", $"{Base}/{id}/items", $"{Base}/{id}/notices", $"{Base}/{id}/items/{id}/notice" };
        foreach (var route in reads)
        {
            using var unauthenticated = await anonymous.GetAsync(route);
            Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
            using var forbidden = await reader.GetAsync(route);
            Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        }

        foreach (var route in new[] { Base, $"{Base}/preview", $"{Base}/{id}/start", $"{Base}/{id}/retry" })
        {
            using var forbidden = await reader.PostAsJsonAsync(route, new { });
            Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        }

        foreach (var route in reads.Skip(1))
        {
            using var missing = await owner.GetAsync(route);
            Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        }

        using var start = await owner.PostAsync($"{Base}/{id}/start", content: null);
        Assert.Equal(HttpStatusCode.NotFound, start.StatusCode);
        using var invalid = await owner.PostAsJsonAsync(Base, new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        using var noCriteria = await owner.PostAsJsonAsync($"{Base}/preview", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noCriteria.StatusCode);
        using var unknownType = await owner.PostAsJsonAsync($"{Base}/preview", new { fiscal_year = Year, due_date = Today, membership_type_ids = new[] { id } });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownType.StatusCode);
    }

    /// <summary>A family is charged with its discount once, and the document of the payment never goes to SDI.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Campaign_ChargesOnceAndItsDocumentsStayOffSdi()
    {
        var seed = await factory.SeedDeskAsync();
        var world = seed.Base.Base.World;
        await ArrangeAsync(seed, "IT");
        _ = await factory.SeedPostingLedgerAsync(world.Tenant, Year, Year);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var preview = await owner.PostAsJsonAsync($"{Base}/preview", new { fiscal_year = Year, due_date = Today });
        var data = await preview.DataAsync();
        Assert.Equal(2, data.GetProperty("members").GetInt32());
        Assert.Equal(95m, data.GetProperty("total").GetDecimal());

        var body = new { fiscal_year = Year, campaign_name = "Quote", billing_date = Today, due_date = Today, payment_channel = "stripe" };
        using var swiss = await owner.PostAsJsonAsync(Base, body with { payment_channel = "swiss_qr_bill" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, swiss.StatusCode);
        using var slip = await owner.PostAsJsonAsync(Base, new { body.fiscal_year, body.campaign_name, body.billing_date, body.due_date, include_open_amount_donation_slip = true });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, slip.StatusCode);
        using var created = await owner.PostAsJsonAsync(Base, body);
        var path = $"{Base}/{(await created.DataAsync(HttpStatusCode.Created)).GetProperty("id").GetString()}";
        using var early = await owner.PostAsync($"{path}/retry", content: null);
        Assert.Equal(HttpStatusCode.Conflict, early.StatusCode);

        using var started = await owner.PostAsync($"{path}/start", content: null);
        var campaign = await started.DataAsync();
        Assert.Equal("completed", campaign.GetProperty("status").GetString());
        Assert.Equal(95m, campaign.GetProperty("total_billed_amount").GetDecimal());
        using var twice = await owner.PostAsync($"{path}/start", content: null);
        Assert.Equal(HttpStatusCode.Conflict, twice.StatusCode);
        using var retried = await owner.PostAsync($"{path}/retry", content: null);
        Assert.Equal(2, (await retried.DataAsync()).GetProperty("generated_invoices_count").GetInt32());

        using var list = await owner.GetAsync(string.Create(CultureInfo.InvariantCulture, $"{Base}?fiscal_year={Year}"));
        Assert.Equal(1, (await list.DataAsync()).GetArrayLength());
        using var items = await owner.GetAsync($"{path}/items");
        var rows = (await items.DataAsync()).GetProperty("items");
        Assert.Equal(2, rows.GetArrayLength());
        using var notices = await owner.GetAsync($"{path}/notices");
        Assert.Equal("application/pdf", notices.Content.Headers.ContentType?.MediaType);
        using var single = await owner.GetAsync($"{path}/items/{rows[0].GetProperty("id").GetString()}/notice");
        Assert.Equal(HttpStatusCode.OK, single.StatusCode);
        using var unknown = await owner.GetAsync($"{path}/items/{Guid.NewGuid()}/notice");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);

        AssociationFeeInstalment instalment;
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var charged = await db.Set<AssociationFeeCampaignItem>().IgnoreQueryFilters().AsNoTracking().FirstAsync(i => i.TenantId == world.Tenant);
            instalment = await db.Set<AssociationFeeInstalment>().IgnoreQueryFilters().AsNoTracking().SingleAsync(i => i.FeeAssignmentId == charged.FeeAssignmentId);
            Assert.False(await db.Set<Invoice>().IgnoreQueryFilters().AnyAsync(i => i.TenantId == world.Tenant && !i.ExcludedFromSdi));
        }

        var amount = instalment.Amount.ToString("0.00", CultureInfo.InvariantCulture);
        using var paid = await owner.PostAsJsonAsync($"{Root}/instalments/{instalment.Id}/payments", new { amount, paid_on = Today, method = "cash" });
        var number = (await paid.DataAsync(HttpStatusCode.Created)).GetProperty("receipt").GetProperty("number").GetString();
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var document = await db.Set<Invoice>().IgnoreQueryFilters().AsNoTracking().SingleAsync(i => i.InvoiceNumber == number);
            Assert.True(document.ExcludedFromSdi);
        }

        using var show = await owner.GetAsync(path);
        var summary = await show.DataAsync();
        Assert.Equal(100, summary.GetProperty("progress_percent").GetInt32());
        Assert.Equal(instalment.Amount, summary.GetProperty("campaign").GetProperty("total_collected_amount").GetDecimal());
        Assert.Equal(1, summary.GetProperty("items_by_status").GetProperty("paid").GetInt32());
    }

    /// <summary>Swiss notices are QR-bills, with the donation slip, and need an account.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task SwissNotices_AreQrBills()
    {
        var seed = await factory.SeedDeskAsync();
        var world = seed.Base.Base.World;
        await ArrangeAsync(seed, "CH");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var created = await owner.PostAsJsonAsync(Base, new { fiscal_year = Year, campaign_name = "Beitrag", billing_date = Today, due_date = Today, include_open_amount_donation_slip = true });
        var path = $"{Base}/{(await created.DataAsync(HttpStatusCode.Created)).GetProperty("id").GetString()}";
        using var none = await owner.GetAsync($"{path}/notices");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, none.StatusCode);
        using var started = await owner.PostAsync($"{path}/start", content: null);
        Assert.Equal("completed", (await started.DataAsync()).GetProperty("status").GetString());
        using var missing = await owner.GetAsync($"{path}/notices");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);

        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var company = await db.Set<Tenant>().IgnoreQueryFilters().SingleAsync(t => t.Id == world.Tenant);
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

        using var notices = await owner.GetAsync($"{path}/notices");
        var pdf = Encoding.Latin1.GetString(await notices.Content.ReadAsByteArrayAsync());
        Assert.Contains("/Count 4", pdf, StringComparison.Ordinal);
    }

    private async Task ArrangeAsync(AssociationsDeskSeed seed, string jurisdiction)
    {
        var tenant = seed.Base.Base.World.Tenant;
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        T Add<T>(T entity)
            where T : class, Domain.Primitives.ITenantEntity
        {
            entity.AssignTenant(tenant);
            _ = db.Add(entity);
            return entity;
        }

        _ = Add(new AssociationSetting { Jurisdiction = jurisdiction });
        var family = Add(new AssociationFamily { Name = "Bianchi" });
        _ = Add(new AssociationFamilyDiscount { Name = "Second", FromPosition = 2, Percentage = 10m });
        var year = await db.Set<AssociationYear>().IgnoreQueryFilters().FirstAsync(y => y.TenantId == tenant);
        var type = await db.Set<AssociationMembershipType>().IgnoreQueryFilters().SingleAsync(t => t.TenantId == tenant && t.Code == "STD");
        foreach (var memberId in new[] { seed.Base.Base.AdultId, seed.Base.Base.MinorId })
        {
            var member = await db.Set<AssociationMember>().IgnoreQueryFilters().SingleAsync(m => m.Id == memberId);
            member.FamilyId = family.Id;
            _ = Add(new AssociationMembership
            {
                MemberId = memberId,
                YearId = year.Id,
                MembershipTypeId = type.Id,
                Status = AssociationMembership.ActiveStatus,
                ValidFrom = new DateOnly(Year, 1, 1),
                ValidTo = new DateOnly(Year, 12, 31),
            });
        }

        _ = await db.SaveChangesAsync();
    }
}
