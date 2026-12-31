// <copyright file="GetBillingOverviewQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Tools;
using MediatR;

namespace FatturaFacile.Application.Tools.Billing;

/// <summary>Handles <see cref="GetBillingOverviewQuery"/>.</summary>
/// <param name="documents">The drafts.</param>
/// <param name="rules">The draft rules.</param>
/// <param name="clock">The clock.</param>
public sealed class GetBillingOverviewQueryHandler(IRepository<ToolDocument> documents, ToolDocuments rules, IDateTimeProvider clock)
    : IRequestHandler<GetBillingOverviewQuery, BillingOverviewDto>
{
    private const int ListedDocuments = 100;

    private static readonly string[] Remembered =
        ["sender", "senderEmail", "senderPhone", "vatNumber", "iban", "logo", "vatEnabled", "currency", "language", "termDays"];

    /// <inheritdoc/>
    public Task<BillingOverviewDto> Handle(GetBillingOverviewQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Tool, cancellationToken);
    }

    private static JsonElement? Defaults(JsonElement newest)
    {
        var kept = Remembered
            .Select(name => (Name: name, Value: BillingDraft.Property(newest, name)))
            .Where(entry => entry.Value is not null)
            .ToDictionary(entry => entry.Name, entry => entry.Value!.Value, StringComparer.Ordinal);
        return kept.Count == 0 ? null : JsonSerializer.SerializeToElement(kept);
    }

    private static BillingOverviewRowDto Row(Guid id, JsonElement draft)
    {
        var status = BillingDraft.Text(draft, "status");
        return new BillingOverviewRowDto(
            id,
            BillingDraft.Text(draft, "number"),
            BillingDraft.Customer(draft),
            BillingDraft.Text(draft, "date"),
            BillingDraft.Text(draft, "currency"),
            BillingDraft.Total(draft),
            BillingStatuses.All.Contains(status, StringComparer.Ordinal) ? status : BillingStatuses.Draft);
    }

    private async Task<BillingOverviewDto> HandleCoreAsync(string tool, CancellationToken cancellationToken)
    {
        var owner = rules.RequireOwner();
        var saved = await documents.ListAsync(d => d.OwnerUserId == owner && d.Tool == tool && d.DeletedAt == null, cancellationToken).ConfigureAwait(false);
        var drafts = saved
            .OrderByDescending(d => d.CreatedAt)
            .ThenByDescending(d => d.Id)
            .Select(d => (d.Id, Content: BillingDraft.Parse(d.Payload)))
            .ToList();
        var rows = drafts.ConvertAll(draft => Row(draft.Id, draft.Content));
        var open = rows
            .Where(row => string.Equals(row.Status, BillingStatuses.Issued, StringComparison.Ordinal) && row.Currency.Length > 0)
            .GroupBy(row => row.Currency, StringComparer.Ordinal)
            .OrderBy(group => group.Key, StringComparer.Ordinal)
            .Select(group => new BillingOpenTotalDto(group.Key, group.Sum(row => row.Total)))
            .ToList();
        var number = BillingNumbering.Next(rows.ConvertAll(row => row.Number), clock.UtcNow.Year);
        return new BillingOverviewDto(number, [.. rows.Take(ListedDocuments)], open, drafts.Count == 0 ? null : Defaults(drafts[0].Content));
    }
}
