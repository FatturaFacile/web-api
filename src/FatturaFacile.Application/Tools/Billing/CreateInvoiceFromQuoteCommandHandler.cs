// <copyright file="CreateInvoiceFromQuoteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Tools;
using MediatR;

namespace FatturaFacile.Application.Tools.Billing;

/// <summary>
/// Handles <see cref="CreateInvoiceFromQuoteCommand"/>. Both drafts are saved together, and a quote makes one invoice:
/// asking again returns it.
/// </summary>
/// <param name="documents">The drafts.</param>
/// <param name="rules">The draft rules.</param>
/// <param name="tenants">The companies.</param>
/// <param name="tenant">The company of the request.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class CreateInvoiceFromQuoteCommandHandler(
    IRepository<ToolDocument> documents,
    ToolDocuments rules,
    IRepository<Tenant> tenants,
    ITenantProvider tenant,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock) : IRequestHandler<CreateInvoiceFromQuoteCommand, ToolDocumentDto>
{
    private const int PaymentTermDays = 30;
    private const string SourceProperty = "sourceQuoteId";

    /// <inheritdoc/>
    public Task<ToolDocumentDto> Handle(CreateInvoiceFromQuoteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ToolDocumentDto> HandleCoreAsync(CreateInvoiceFromQuoteCommand request, CancellationToken cancellationToken)
    {
        var quote = await rules.RequireAsync(ToolIds.Quote, request.QuoteId, cancellationToken).ConfigureAwait(false);
        var owner = rules.RequireOwner();
        var saved = await documents.ListAsync(d => d.OwnerUserId == owner && d.Tool == ToolIds.QrInvoice && d.DeletedAt == null, cancellationToken).ConfigureAwait(false);
        var invoices = saved.OrderByDescending(d => d.CreatedAt).Select(d => (Document: d, Content: BillingDraft.Parse(d.Payload))).ToList();
        var source = quote.Id.ToString();
        var existing = invoices.Find(i => string.Equals(BillingDraft.Text(i.Content, SourceProperty), source, StringComparison.OrdinalIgnoreCase));
        if (existing.Document is not null)
        {
            return rules.Present(existing.Document);
        }

        var content = BillingDraft.Parse(quote.Payload);
        var customer = BillingDraft.Customer(content);
        if (BillingDraft.Total(content) <= 0m || string.IsNullOrWhiteSpace(customer))
        {
            throw ToolErrors.Incomplete();
        }

        if (invoices.Count >= ToolDocumentLimits.DocumentsPerTool)
        {
            throw ToolDocumentErrors.TooMany();
        }

        var today = request.Input.Date ?? DateOnly.FromDateTime(clock.UtcNow);
        var day = today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var number = BillingNumbering.Next([.. invoices.Select(i => BillingDraft.Text(i.Content, "number"))], today.Year);
        var iban = invoices.Select(i => BillingDraft.Text(i.Content, "iban")).FirstOrDefault(value => value.Length > 0)
            ?? await CompanyAccountAsync(cancellationToken).ConfigureAwait(false);

        var invoice = JsonNode.Parse(quote.Payload)!.AsObject();
        invoice["number"] = number;
        invoice["date"] = day;
        invoice["termDays"] = PaymentTermDays;
        invoice["status"] = BillingStatuses.Draft;
        invoice["closedOn"] = string.Empty;
        invoice["reference"] = string.Empty;
        invoice["iban"] = iban;
        invoice[SourceProperty] = source;

        var accepted = JsonNode.Parse(quote.Payload)!.AsObject();
        accepted["status"] = BillingStatuses.Accepted;
        accepted["closedOn"] = day;

        var title = $"{number} - {customer}";
        ToolDocument document = new()
        {
            OwnerUserId = owner,
            Tool = ToolIds.QrInvoice,
            Title = title.Length > ToolDocumentLimits.TitleLength ? title[..ToolDocumentLimits.TitleLength] : title,
            SchemaVersion = quote.SchemaVersion,
            Payload = invoice.ToJsonString(),
        };
        await documents.AddAsync(document, cancellationToken).ConfigureAwait(false);
        quote.Payload = accepted.ToJsonString();
        documents.Update(quote);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return rules.Present(document);
    }

    private async Task<string> CompanyAccountAsync(CancellationToken cancellationToken)
    {
        var company = tenant.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        return company?.QrIban ?? company?.Iban ?? string.Empty;
    }
}
