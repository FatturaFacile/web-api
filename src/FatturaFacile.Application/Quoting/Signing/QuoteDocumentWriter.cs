// <copyright file="QuoteDocumentWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.Quoting.Common;
using FatturaFacile.Application.Quoting.Documents;
using FatturaFacile.Application.Quoting.Portal;
using FatturaFacile.Domain.Quoting;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Quoting.Signing;

/// <summary>
/// Writes the documents of an accepted proposal (Laravel "QuoteDocuments"): the signed proposal as the customer accepted it, and
/// the certificate of completion with the hash chain of the audit trail. Both are PDFs, stored under the company and the quote;
/// their SHA-256 is kept on the quote.
/// </summary>
/// <param name="store">The document store.</param>
/// <param name="events">The audit events.</param>
/// <param name="audit">The audit trail.</param>
public sealed class QuoteDocumentWriter(IQuoteDocumentStore store, IRepository<CpqAuditEvent> events, QuoteAuditTrail audit)
{
    /// <summary>
    /// Stores the signed proposal.
    /// </summary>
    /// <param name="quote">The accepted quote.</param>
    /// <param name="view">The proposal with the choices of the customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Where the document is and its SHA-256.</returns>
    public Task<StoredQuoteDocument> StoreSignedProposalAsync(CpqQuote quote, PublicProposalDto view, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(quote);
        ArgumentNullException.ThrowIfNull(view);
        return StoreAsync(quote, "proposal.pdf", view.QuoteNumber, ProposalLines(view), cancellationToken);
    }

    /// <summary>
    /// Stores the certificate of completion of a signature.
    /// </summary>
    /// <param name="quote">The accepted quote.</param>
    /// <param name="envelope">The envelope that was signed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Where the document is and its SHA-256.</returns>
    public Task<StoredQuoteDocument> StoreCertificateAsync(CpqQuote quote, CpqSignatureEnvelope envelope, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(quote);
        ArgumentNullException.ThrowIfNull(envelope);
        return StoreCertificateCoreAsync(quote, envelope, cancellationToken);
    }

    private static List<string> ProposalLines(PublicProposalDto view)
    {
        var lines = new List<string> { view.CustomerName ?? string.Empty };
        if (!string.IsNullOrWhiteSpace(view.CoverLetter))
        {
            lines.Add(string.Empty);
            lines.Add(view.CoverLetter);
        }

        var sectionIds = view.Sections.Select(s => s.Id).ToHashSet();
        var looseLines = view.Lines.Where(l => l.Selected && (l.SectionId is null || !sectionIds.Contains(l.SectionId.Value))).ToList();
        if (looseLines.Count > 0)
        {
            lines.Add(string.Empty);
            lines.AddRange(looseLines.Select(line => $"  {line.Description}  x {line.Quantity} @ {line.UnitPrice} = {line.Net}"));
        }

        foreach (var section in view.Sections)
        {
            lines.Add(string.Empty);
            lines.Add(section.Title);
            foreach (var line in view.Lines.Where(l => l.SectionId == section.Id && l.Selected))
            {
                lines.Add($"  {line.Description}  x {line.Quantity} @ {line.UnitPrice} = {line.Net}");
            }

            lines.Add($"  Subtotal: {section.Subtotal} {view.Currency}");
        }

        lines.Add(string.Empty);
        lines.Add($"Net {view.Totals.Net} - VAT {view.Totals.Tax} - Total {view.Totals.Payable} {view.Currency}");
        return lines;
    }

    private static string FolderOf(CpqQuote quote) => string.Join(Path.AltDirectorySeparatorChar, "quotes", quote.TenantId, quote.Id);

    private static string Sha256(byte[] content) => Convert.ToHexStringLower(SHA256.HashData(content));

    private async Task<StoredQuoteDocument> StoreAsync(CpqQuote quote, string fileName, string title, IReadOnlyList<string> lines, CancellationToken cancellationToken)
    {
        var bytes = SimplePdfWriter.Write(title, lines);
        var path = string.Join(Path.AltDirectorySeparatorChar, FolderOf(quote), fileName);
        await store.SaveAsync(path, bytes, cancellationToken).ConfigureAwait(false);
        return new StoredQuoteDocument(path, Sha256(bytes));
    }

    private async Task<StoredQuoteDocument> StoreCertificateCoreAsync(CpqQuote quote, CpqSignatureEnvelope envelope, CancellationToken cancellationToken)
    {
        var chain = await events.ListAsync(e => e.QuoteId == quote.Id, cancellationToken).ConfigureAwait(false);
        var intact = await audit.VerifyAsync(quote, cancellationToken).ConfigureAwait(false);
        var lines = new List<string>
        {
            $"Document: {quote.QuoteNumber} (revision {quote.Revision.ToString(CultureInfo.InvariantCulture)})",
            $"SHA-256 of the signed proposal: {quote.SignedDocumentHash}",
            $"Signature level: {envelope.Level} - provider: {envelope.Provider}",
            $"Signer: {envelope.SignerName} {envelope.SignerRole}",
            $"Provider reference / verification: {envelope.ProviderReference} {envelope.VerificationMetadata}",
            $"Event chain intact: {(intact ? "yes" : "NO")}",
            string.Empty,
        };
        lines.AddRange(chain.OrderBy(e => e.Sequence).Select(e =>
            $"{e.Sequence.ToString(CultureInfo.InvariantCulture)} | {e.OccurredAt.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)} UTC | {e.EventName} | {e.Actor} | {e.IpAddress} | {e.EventHash[..16]}"));
        return await StoreAsync(quote, "audit-certificate.pdf", "Certificate of completion " + quote.QuoteNumber, lines, cancellationToken).ConfigureAwait(false);
    }
}
