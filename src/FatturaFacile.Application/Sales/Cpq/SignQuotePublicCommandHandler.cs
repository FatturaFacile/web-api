// <copyright file="SignQuotePublicCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Quotes;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Handles <see cref="SignQuotePublicCommand"/> (Laravel "QuoteSignatureService::sign"): signing locks the quote as accepted and
/// stores the tamper-evident audit metadata, the SHA-256 of the accepted payload and of the signed PDF.
/// </summary>
/// <param name="links">The signature link rules.</param>
/// <param name="quotes">The quotes.</param>
/// <param name="quoteItems">The quote lines.</param>
/// <param name="requests">The signature links.</param>
/// <param name="lines">The lines of the quotes.</param>
/// <param name="lifecycle">The lifecycle rules of the quotes.</param>
/// <param name="renderer">The PDF renderer.</param>
/// <param name="events">The document events.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SignQuotePublicCommandHandler(
    QuoteSignatureLinks links,
    IRepository<Quote> quotes,
    IRepository<QuoteItem> quoteItems,
    IRepository<QuoteSignatureRequest> requests,
    QuoteLineStore lines,
    QuoteLifecycleRules lifecycle,
    QuotePdfRenderer renderer,
    IDocumentEventRecorder events,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SignQuotePublicCommand, QuoteSignatureRequestDto>
{
    private const int UserAgentMaxLength = 500;

    /// <inheritdoc />
    public Task<QuoteSignatureRequestDto> Handle(SignQuotePublicCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static List<Guid> SelectedIds(IReadOnlyList<string>? ids) => ids is null ? [] : [.. ids.Select(Guid.Parse)];

    private async Task<QuoteSignatureRequestDto> HandleCoreAsync(SignQuotePublicCommand command, CancellationToken cancellationToken)
    {
        var link = await links.ResolveAsync(command.Token, cancellationToken).ConfigureAwait(false);
        var quote = await quotes.GetByIdAsync(link.QuoteId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Quote), link.QuoteId);
        await links.AssertCustomerReadyAsync(quote, cancellationToken).ConfigureAwait(false);
        await lifecycle.AssertWithinValidityAsync(quote, cancellationToken).ConfigureAwait(false);
        var drawn = string.Equals(command.SignatureType, QuoteSignatureStatuses.Drawn, StringComparison.Ordinal);
        if (drawn && !PngSignature.IsValid(command.SignatureData))
        {
            throw RequestValidationException.ForField("signature_data", "The drawn signature is not a valid PNG image.");
        }

        var items = await lines.ListAsync(quote.Id, cancellationToken).ConfigureAwait(false);
        var selected = ApplyOptionalSelection(quote, items, command.SelectedOptionalItemIds is null ? null : SelectedIds(command.SelectedOptionalItemIds));
        var now = clock.UtcNow;
        var agent = command.UserAgent is { Length: > UserAgentMaxLength } text ? text[..UserAgentMaxLength] : command.UserAgent;
        var payloadHash = QuotePayloadHasher.Hash(quote, items);
        quote.Sign(command.SignerName!, drawn ? command.SignatureData : null, now);
        quotes.Update(quote);
        link.MarkSigned(
            new QuoteSignatureEvidence(
                command.SignerName!,
                command.SignerRole!,
                command.PurchaseOrderNumber,
                command.SignatureType!,
                command.SignatureData!,
                JsonSerializer.Serialize(selected),
                command.IpAddress,
                agent,
                payloadHash),
            now);
        requests.Update(link);
        await events.RecordAsync(
            DocumentTypes.Quote,
            quote.Id,
            "signed_online",
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["signature_request_id"] = link.Id,
                ["signed_by"] = command.SignerName,
                ["payload_hash"] = payloadHash,
                ["ip_address"] = command.IpAddress,
            },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        // The PDF is generated after the signature is stored: it embeds the audit certificate of the signed request.
        var pdf = await renderer.RenderAsync(quote, items, link.Locale, showTechnicalDetails: true, link, cancellationToken).ConfigureAwait(false);
        link.SetPdfHash(Convert.ToHexStringLower(SHA256.HashData(pdf.Content.Span)));
        requests.Update(link);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return QuoteSignatureRequestDto.From(link);
    }

    /// <summary>
    /// Sets the optional lines the customer takes and recomputes the totals; a null selection leaves it as it is.
    /// </summary>
    /// <param name="quote">The quote.</param>
    /// <param name="items">The lines of the quote.</param>
    /// <param name="selectedIds">The optional lines taken, or null to keep the selection.</param>
    /// <returns>The optional lines taken.</returns>
    /// <exception cref="RequestValidationException">A selected line is not an optional line of the quote.</exception>
    private List<Guid> ApplyOptionalSelection(Quote quote, IReadOnlyList<QuoteItem> items, List<Guid>? selectedIds)
    {
        var optional = items.Where(i => i.IsOptional).ToList();
        if (selectedIds is null || !quote.AllowOptionalSelection)
        {
            return [.. optional.Where(i => i.IsSelected).Select(i => i.Id)];
        }

        var optionalIds = optional.Select(i => i.Id).ToHashSet();
        if (selectedIds.Exists(id => !optionalIds.Contains(id)))
        {
            throw RequestValidationException.ForField("selected_optional_item_ids", "One of the selected optional lines does not belong to this quote.");
        }

        foreach (var item in optional)
        {
            item.SetOptional(isOptional: true, isSelected: selectedIds.Contains(item.Id));
            quoteItems.Update(item);
        }

        var billable = items
            .Where(i => !i.IsOptional || i.IsSelected)
            .Select(i => new PricedLine(i.Quantity, i.UnitPrice, i.TaxRate, i.DiscountPercentage))
            .ToList();
        var totals = DocumentTotalsCalculator.Calculate(billable);
        quote.SetTotals(totals.Subtotal, totals.DiscountTotal, totals.TotalNet, totals.TotalTax, totals.TotalGross);
        return [.. selectedIds.Where(optionalIds.Contains).Distinct()];
    }
}
