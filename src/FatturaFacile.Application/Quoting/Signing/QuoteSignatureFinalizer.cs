// <copyright file="QuoteSignatureFinalizer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Quoting.Common;
using FatturaFacile.Application.Quoting.Conversion;
using FatturaFacile.Application.Quoting.Portal;
using FatturaFacile.Application.Quoting.Snapshots;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Quoting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quoting.Signing;

/// <summary>
/// Closes a verified signature (Laravel "CompleteQuoteSignatureHandler::finalize"): the signed proposal is written with its hash,
/// the envelope is signed, the quote is accepted with the totals of the choices of the customer, the certificate of completion is
/// written from the audit trail and, when the quote asks for it, the quote is converted into an order or an invoice.
/// </summary>
/// <param name="quotes">The quotes.</param>
/// <param name="envelopes">The signature envelopes.</param>
/// <param name="documents">The document writer.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="sender">The mediator.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class QuoteSignatureFinalizer(
    IRepository<CpqQuote> quotes,
    IRepository<CpqSignatureEnvelope> envelopes,
    QuoteDocumentWriter documents,
    QuoteAuditTrail audit,
    ISender sender,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    /// <summary>
    /// Summarizes a quote for the customer.
    /// </summary>
    /// <param name="quote">The quote.</param>
    /// <returns>The summary.</returns>
    public static QuoteSignatureSummaryDto Summary(CpqQuote quote)
    {
        ArgumentNullException.ThrowIfNull(quote);
        return new QuoteSignatureSummaryDto(quote.QuoteNumber, quote.Status, quote.SignedDocumentHash, quote.AuditCertificateHash);
    }

    /// <summary>
    /// Accepts the quote with a verified signature; a quote that is no longer open for the customer is only summarized.
    /// </summary>
    /// <param name="quote">The quote.</param>
    /// <param name="envelope">The envelope that was verified.</param>
    /// <param name="metadata">The verification data.</param>
    /// <param name="ipAddress">The address of the signer.</param>
    /// <param name="userAgent">The browser of the signer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The summary.</returns>
    public Task<QuoteSignatureSummaryDto> FinalizeAsync(CpqQuote quote, CpqSignatureEnvelope envelope, IReadOnlyDictionary<string, object?> metadata, string? ipAddress, string? userAgent, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(quote);
        ArgumentNullException.ThrowIfNull(envelope);
        ArgumentNullException.ThrowIfNull(metadata);
        return FinalizeCoreAsync(quote, envelope, metadata, ipAddress, userAgent, cancellationToken);
    }

    private async Task<QuoteSignatureSummaryDto> FinalizeCoreAsync(CpqQuote quote, CpqSignatureEnvelope envelope, IReadOnlyDictionary<string, object?> metadata, string? ipAddress, string? userAgent, CancellationToken cancellationToken)
    {
        if (!CpqQuoteStatuses.IsOpenForCustomer(quote.Status))
        {
            return Summary(quote);
        }

        var selections = QuoteJson.ReadSelections(quote.CustomerSelections);
        var view = PublicQuoteViewBuilder.Build(quote, selections);
        var totals = PublicQuoteViewBuilder.Price(quote, selections).Pricing.Totals;
        var signed = await documents.StoreSignedProposalAsync(quote, view, cancellationToken).ConfigureAwait(false);

        var now = clock.UtcNow;
        var verification = new Dictionary<string, object?>(metadata, StringComparer.Ordinal) { ["pdfa_compliant"] = false };
        envelope.Sign(signed.Hash, consentGiven: true, ipAddress ?? envelope.SignerIp, userAgent ?? envelope.SignerUserAgent, now, QuoteJson.Write(verification));
        envelopes.Update(envelope);
        _ = await audit.RecordAsync(
            quote,
            "signed",
            envelope.SignerName,
            ipAddress,
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["envelope_id"] = envelope.Id,
                ["level"] = envelope.Level,
                ["provider"] = envelope.Provider,
                ["provider_reference"] = envelope.ProviderReference,
                ["document_hash"] = signed.Hash,
                ["pdfa_compliant"] = false,
            },
            cancellationToken).ConfigureAwait(false);

        quote.Accept(now, quote.CustomerSelections);
        quote.ApplyCustomerTotals(totals.Net, totals.Tax, totals.Payable);
        quote.StoreSignedDocument(signed.Path, signed.Hash);
        quotes.Update(quote);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var certificate = await documents.StoreCertificateAsync(quote, envelope, cancellationToken).ConfigureAwait(false);
        quote.StoreAuditCertificate(certificate.Path, certificate.Hash);
        quotes.Update(quote);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        await AutoConvertAsync(quote, cancellationToken).ConfigureAwait(false);
        return Summary(quote);
    }

    private async Task AutoConvertAsync(CpqQuote quote, CancellationToken cancellationToken)
    {
        if (!quote.AutoConvert || quote.ContactId is null)
        {
            return;
        }

        try
        {
            if (string.Equals(quote.AutoConvertTarget, CpqConversionTargets.SalesOrder, StringComparison.Ordinal))
            {
                _ = await sender.Send(new ConvertCpqQuoteToSalesOrderCommand(quote.Id), cancellationToken).ConfigureAwait(false);
            }
            else if (string.Equals(quote.AutoConvertTarget, CpqConversionTargets.Invoice, StringComparison.Ordinal))
            {
                _ = await sender.Send(new ConvertCpqQuoteToInvoiceCommand(quote.Id), cancellationToken).ConfigureAwait(false);
            }
        }
        catch (DomainException failure)
        {
            // The signature stands; the sales rep converts the quote by hand and the trail says why it did not happen.
            _ = await audit.RecordAsync(quote, "auto_convert_failed", actor: null, ipAddress: null, new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = failure.Code }, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
    }
}
