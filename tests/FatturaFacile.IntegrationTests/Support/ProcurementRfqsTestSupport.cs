// <copyright file="ProcurementRfqsTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeds and reads requests for quotation, their invitations and bids for the RFQ tests.
/// </summary>
public static class ProcurementRfqsTestSupport
{
    public const string Rfqs = ProcurementTestSupport.Root + "/rfqs";

    public const string Portal = "/api/v1/public/rfq-portal";

    /// <summary>
    /// Builds the body of "POST rfqs".
    /// </summary>
    /// <param name="suppliers">The invited suppliers.</param>
    /// <param name="title">The title.</param>
    /// <param name="quantity">The quantity of the single line.</param>
    /// <param name="deadlineDays">The days until the submission deadline.</param>
    /// <returns>The body.</returns>
    public static object Draft(Guid[] suppliers, string title = "Laptops", decimal quantity = 5m, int deadlineDays = 10) => new
    {
        title,
        currency_code = "EUR",
        submission_deadline = DateTime.UtcNow.AddDays(deadlineDays).ToString("yyyy-MM-ddTHH:mm:ss'Z'", CultureInfo.InvariantCulture),
        supplier_ids = suppliers,
        lines = new[] { new { description = title + " line", quantity, unit_of_measure = "PCS", target_unit_price = 100m } },
    };

    public static async Task<Guid> CreateRfqAsync(this HttpClient client, Guid[] suppliers, string title = "Laptops", decimal quantity = 5m)
    {
        using var response = await client.PostAsJsonAsync(Rfqs, Draft(suppliers, title, quantity));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return Guid.Parse((await response.ReadJsonAsync()).GetProperty("data").Id());
    }

    public static async Task PublishRfqAsync(this HttpClient client, Guid id)
    {
        using var response = await client.PostAsJsonAsync($"{Rfqs}/{id}/publish", new { });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    public static Task<Guid[]> RfqLineIdsAsync(this ApiFactory factory, Guid rfqId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var ids = await ctx.Set<RfqLine>().IgnoreQueryFilters().Where(l => l.RfqId == rfqId && l.DeletedAt == null).OrderBy(l => l.LineNumber).Select(l => l.Id).ToListAsync();
            return ids.ToArray();
        });
    }

    public static Task<(string Status, int Bids, int Invitations, int Attachments, bool Awarded)> RfqStateAsync(this ApiFactory factory, Guid rfqId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var rfq = await ctx.Set<Rfq>().IgnoreQueryFilters().SingleAsync(r => r.Id == rfqId);
            var bids = await ctx.Set<RfqBid>().IgnoreQueryFilters().CountAsync(b => b.RfqId == rfqId);
            var invitations = await ctx.Set<RfqInvitation>().IgnoreQueryFilters().CountAsync(i => i.RfqId == rfqId);
            var attachments = await ctx.Set<RfqAttachment>().IgnoreQueryFilters([QueryFilterNames.Tenant]).CountAsync(a => a.RfqId == rfqId);
            return (rfq.Status, bids, invitations, attachments, rfq.AwardedAt is not null);
        });
    }

    public static Task<string> InvitationStatusAsync(this ApiFactory factory, Guid rfqId, Guid supplierId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
            (await ctx.Set<RfqInvitation>().IgnoreQueryFilters().SingleAsync(i => i.RfqId == rfqId && i.SupplierId == supplierId)).Status);
    }

    public static Task<Guid[]> BidIdsAsync(this ApiFactory factory, Guid rfqId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var ids = await ctx.Set<RfqBid>().IgnoreQueryFilters().Where(b => b.RfqId == rfqId).OrderBy(b => b.CreatedAt).Select(b => b.Id).ToListAsync();
            return ids.ToArray();
        });
    }

    public static Task<Guid[]> BidLineIdsAsync(this ApiFactory factory, Guid bidId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var ids = await ctx.Set<RfqBidLine>().IgnoreQueryFilters().Where(l => l.SupplierQuoteId == bidId).OrderBy(l => l.CreatedAt).Select(l => l.Id).ToListAsync();
            return ids.ToArray();
        });
    }

    public static Task<Guid> BidLineForAsync(this ApiFactory factory, Guid bidId, Guid rfqLineId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(ctx => ctx.Set<RfqBidLine>().IgnoreQueryFilters().Where(l => l.SupplierQuoteId == bidId && l.RfqLineId == rfqLineId).Select(l => l.Id).SingleAsync());
    }

    /// <summary>
    /// Gives the supplier invitation of a published RFQ a token the test knows (the real one only travels by e-mail).
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="rfqId">The RFQ.</param>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="expiresInDays">The days until the link expires (negative for an expired link).</param>
    /// <returns>The plaintext token.</returns>
    public static Task<string> OpenInvitationAsync(this ApiFactory factory, Guid rfqId, Guid supplierId, int expiresInDays = 7)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var token = RfqTokens.NewToken();
            var invitation = await ctx.Set<RfqInvitation>().IgnoreQueryFilters().SingleAsync(i => i.RfqId == rfqId && i.SupplierId == supplierId);
            invitation.Send(RfqTokens.Hash(token), DateTime.UtcNow.AddDays(expiresInDays), DateTime.UtcNow);
            _ = await ctx.SaveChangesAsync();
            return token;
        });
    }

    public static async Task<JsonElement> ReadPortalAsync(this HttpClient client, string token)
    {
        using var response = await client.GetAtAsync($"{Portal}/{token}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }

    public static object BidBody(Guid[] lineIds, decimal unitPrice, int leadTime = 7, string action = "submit") => new
    {
        action,
        currency_code = "EUR",
        payment_terms_days = 30,
        lines = lineIds.Select(id => new { rfq_line_id = id, quoted_quantity = 5, unit_price = unitPrice, lead_time_days = leadTime, tax_rate = 22 }).ToArray(),
    };

    public static async Task SubmitBidAsync(this HttpClient anonymous, string token, Guid[] lineIds, decimal unitPrice, int leadTime = 7)
    {
        using var response = await anonymous.PostAsJsonAsync($"{Portal}/{token}/bid", BidBody(lineIds, unitPrice, leadTime));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    public static async Task<Guid> UploadAttachmentAsync(this HttpClient client, Guid rfqId, string fileName = "spec.pdf", string content = "%PDF-1.4 spec", bool visible = true)
    {
        using var response = await client.PostAsync($"{Rfqs}/{rfqId}/attachments", Form(fileName, content, visible));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return Guid.Parse((await response.ReadJsonAsync()).GetProperty("data").Id());
    }

    public static MultipartFormDataContent Form(string fileName, string content, bool? visible = null)
    {
        var form = new MultipartFormDataContent();
        var file = new ByteArrayContent(System.Text.Encoding.UTF8.GetBytes(content));
        file.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
        form.Add(file, "file", fileName);
        if (visible is { } flag)
        {
            form.Add(new StringContent(flag ? "1" : "0"), "is_visible_to_suppliers");
        }

        return form;
    }
}
