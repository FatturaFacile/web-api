// <copyright file="RfqFixtures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// Creates request-for-quotation drafts through the real handlers of a <see cref="ProcurementHarness"/>.
/// </summary>
public static class RfqFixtures
{
    public static Task<RfqDto> CreateDraftAsync(this ProcurementHarness harness, params Guid[] suppliers) =>
        CreateDraftAsync(harness, "Laptops", suppliers);

    public static Task<RfqDto> CreateDraftAsync(this ProcurementHarness harness, string title, params Guid[] suppliers)
    {
        ArgumentNullException.ThrowIfNull(harness);
        return harness.Send(new CreateRfqCommand
        {
            Title = title,
            SubmissionDeadline = harness.Now.AddDays(10),
            SupplierIds = suppliers,
            Lines = [new RfqLineInput { Description = "Laptop", Quantity = 5m, Uom = "PCS", TargetUnitPrice = 100m }],
        });
    }

    /// <summary>
    /// Creates and publishes an RFQ for one supplier in a tenant record, and gives its invitation a token the test knows.
    /// </summary>
    /// <param name="harness">The harness.</param>
    /// <returns>The token, the published RFQ and the tenant.</returns>
    public static async Task<(string Token, RfqDto Rfq, Tenant Tenant)> PublishWithTokenAsync(this ProcurementHarness harness)
    {
        var tenant = harness.UseTenantRecord("EUR");
        var supplier = harness.AddOrderableSupplier();
        var draft = await harness.CreateDraftAsync(supplier.Id);
        var published = await harness.Send(new PublishRfqCommand(draft.Id));
        var token = RfqTokens.NewToken();
        harness.Repository<RfqInvitation>().Items.Single().Send(RfqTokens.Hash(token), harness.Now.AddDays(7), harness.Now);
        return (token, published, tenant);
    }
}
