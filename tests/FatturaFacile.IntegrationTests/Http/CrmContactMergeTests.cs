// <copyright file="CrmContactMergeTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Infrastructure.Crm;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>What a contact merge rewrites and what it leaves alone.</summary>
/// <param name="factory">The API factory.</param>
public sealed class CrmContactMergeTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = CrmTestSupport.Root;

    /// <summary>References that do not hold a contact: CRM partners and supplier records.</summary>
    private static readonly string[] NotContacts =
    [
        "CrmContactMerge.SurvivorContactId",
        "CrmContactMerge.MergedContactId",
        "CrmDealRegistration.PartnerId",
        "CrmMdfFund.PartnerId",
        "CrmQuoteConfiguration.PartnerId",
        "OrderChangeProposal.SupplierId",
        "PurchaseReturn.SupplierId",
        "SupplierCatalog.SupplierId",
        "SupplierContract.SupplierId",
        "SupplierDocument.SupplierId",
        "SupplierEvaluation.SupplierId",
        "SupplierScorecard.SupplierId",
        "SupplierMasterAddress.SupplierId",
        "SupplierMasterContact.SupplierId",
        "SupplierMasterProfile.SupplierId",
        "SupplierOnboarding.SupplierId",
        "SupplierPoOverride.SupplierId",
        "SupplierRatingSnapshot.SupplierId",
        "SupplierActivityLog.SupplierId",
        "SupplierAsn.SupplierId",
        "SupplierBankChange.SupplierId",
        "SupplierCheck.SupplierId",
        "SupplierComplianceOverride.SupplierId",
        "SupplierDocumentSubmission.SupplierId",
        "SupplierMagicLink.SupplierId",
        "SupplierPortalOnboarding.SupplierId",
        "SupplierPortalUser.SupplierId",
        "SupplierProfileChange.SupplierId",
        "SupplierQualificationAssessment.SupplierId",
        "SupplierRiskProfile.SupplierId",
        "SelfBillingAgreement.SupplierId",
        "SelfBillingRun.SupplierId",
        "SupplierInvoiceSubmission.SupplierId",
        "VendorRatingSnapshot.SupplierId",
    ];

    private static readonly string[] Suffixes = ["ContactId", "CustomerId", "SupplierId", "PartnerId", "ClientId", "VendorId", "PartyId"];

    [Fact]
    public async Task EveryReferenceToAContactHasADecision()
    {
        var undecided = await factory.InGlobalScopeAsync(ctx =>
        {
            var known = CrmContactReferenceCatalog.All.Select(r => $"{r.Entity.Name}.{r.Property}").Concat(NotContacts).ToHashSet(StringComparer.Ordinal);
            var found =
                from type in ctx.Model.GetEntityTypes()
                where !type.IsOwned() && type.ClrType != typeof(Contact)
                from property in type.GetProperties()
                where (property.ClrType == typeof(Guid) || property.ClrType == typeof(Guid?))
                    && (property.GetContainingForeignKeys().Any(k => k.PrincipalEntityType.ClrType == typeof(Contact))
                        || Array.Exists(Suffixes, s => property.Name.EndsWith(s, StringComparison.Ordinal)))
                select $"{type.ClrType.Name}.{property.Name}";
            return Task.FromResult(found.Where(name => !known.Contains(name)).ToList());
        });

        Assert.Empty(undecided);
    }

    [Fact]
    public async Task AMerge_MovesOpenRecordsOfItsTenantOnly()
    {
        var world = await factory.SeedCrmWorldAsync("MergeScope");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var survivor = await factory.AddContactAsync(world.Tenant, "Zeta SA");
        var merged = await factory.AddContactAsync(world.Tenant, "Zeta");
        _ = await client.CreateAddressAsync(survivor);
        _ = await client.CreateAddressAsync(merged);
        var draft = await AddInvoiceAsync(world.Tenant, merged, InvoiceStatuses.Draft);
        var posted = await AddInvoiceAsync(world.Tenant, merged, InvoiceStatuses.Posted);
        var foreign = await AddInvoiceAsync(world.Foreign, merged, InvoiceStatuses.Draft);

        using var response = await client.PostAsJsonAsync(Root + "/contact-merges", new { survivor_id = survivor, merged_id = merged });
        var merge = await response.ReadJsonExpectingAsync(HttpStatusCode.Created);

        Assert.Equal(1, merge.GetProperty("repointed").GetProperty("invoices.contact_id").GetInt32());
        Assert.Equal(1, merge.GetProperty("retained").GetProperty("invoices.contact_id").GetInt32());
        var parties = await factory.InGlobalScopeAsync(ctx => ctx.Set<Invoice>()
            .IgnoreQueryFilters()
            .Where(i => i.Id == draft || i.Id == posted || i.Id == foreign)
            .ToDictionaryAsync(i => i.Id, i => i.ContactId));
        Assert.Equal(survivor, parties[draft]);
        Assert.Equal(merged, parties[posted]);
        Assert.Equal(merged, parties[foreign]);
        var defaults = await factory.InGlobalScopeAsync(ctx => ctx.Set<ContactAddress>()
            .IgnoreQueryFilters()
            .CountAsync(a => a.ContactId == survivor && a.IsDefault));
        Assert.Equal(1, defaults);

        using var again = await client.PostAsJsonAsync(Root + "/contact-merges", new { survivor_id = survivor, merged_id = merged });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        using var intoMerged = await client.PostAsJsonAsync(Root + "/contact-merges", new { survivor_id = merged, merged_id = survivor });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, intoMerged.StatusCode);
    }

    private Task<Guid> AddInvoiceAsync(Guid tenant, Guid contact, string status) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var invoice = new Invoice(contact, "MRG-" + Guid.NewGuid().ToString("N")[..8], InvoiceTypes.Standard, new DateOnly(2026, 3, 1), "CHF");
            invoice.AssignTenant(tenant);
            _ = ctx.Add(invoice);
            _ = await ctx.SaveChangesAsync();
            _ = await ctx.Set<Invoice>()
                .IgnoreQueryFilters()
                .Where(i => i.Id == invoice.Id)
                .ExecuteUpdateAsync(s => s.SetProperty(i => i.Status, status));
            return invoice.Id;
        });
}
