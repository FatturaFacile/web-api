// <copyright file="SdsDispatcher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.DangerousGoods;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>
/// Chooses the safety data sheet a customer gets and writes the ledger row that waits to be sent (REACH art. 31, OPChim art. 53-55).
/// The mail leaves later, from <see cref="ProcessSdsDeliveryCommand"/>.
/// </summary>
/// <param name="revisions">The revisions.</param>
/// <param name="deliveries">The ledger.</param>
/// <param name="contacts">The customers.</param>
/// <param name="audience">The buyers of a product.</param>
public sealed class SdsDispatcher(
    IRepository<SdsDocumentRevision> revisions,
    IRepository<CustomerSdsDelivery> deliveries,
    IRepository<Contact> contacts,
    SdsAudienceResolver audience)
{
    private static readonly string[] HeldStatuses = ["queued", "sent", "delivered"];
    private static readonly string[] Fallback = ["en", "it", "de", "fr"];

    /// <summary>Gets the language of the sheet a customer should receive: the preferred document language, else that of the country, else English.</summary>
    /// <param name="customer">The customer.</param>
    /// <returns>The two letter language.</returns>
    public static string CustomerLanguage(Contact customer)
    {
        ArgumentNullException.ThrowIfNull(customer);
        if (customer.DocumentLanguage is { Length: >= 2 } preferred)
        {
            var language = preferred[..2].ToLowerInvariant();
            if (AdrValues.Languages.Contains(language, StringComparer.Ordinal))
            {
                return language;
            }
        }

        return customer.Country?.ToUpperInvariant() switch
        {
            "IT" => "it",
            "DE" or "AT" or "CH" or "LI" => "de",
            "FR" or "LU" or "MC" => "fr",
            _ => "en",
        };
    }

    /// <summary>Gets the active revision a customer gets, falling back to English, Italian, German and French.</summary>
    /// <param name="customer">The customer.</param>
    /// <param name="productId">The product.</param>
    /// <param name="language">The wanted language, or null for that of the customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The revision, or null when the product has no active sheet.</returns>
    public Task<SdsDocumentRevision?> ResolveAsync(Contact customer, Guid productId, string? language, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(customer);
        return ResolveCoreAsync(productId, language ?? CustomerLanguage(customer), cancellationToken);
    }

    /// <summary>Tells whether a customer already holds, or is about to receive, a revision.</summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="revisionId">The revision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the ledger has a queued, sent or delivered row.</returns>
    public Task<bool> AlreadyDeliveredAsync(Guid customerId, Guid revisionId, CancellationToken cancellationToken) =>
        deliveries.AnyAsync(
            d => d.CustomerId == customerId && d.SdsDocumentRevisionId == revisionId && HeldStatuses.Contains(d.DeliveryStatus),
            cancellationToken);

    /// <summary>
    /// Gets the customers a revision reaches once active: the buyers of the last twelve months whose language resolves to it and that do not hold it yet.
    /// </summary>
    /// <param name="revision">The revision, active or still a draft.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The audience.</returns>
    public Task<SdsAudience> AudienceOfAsync(SdsDocumentRevision revision, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(revision);
        return AudienceCoreAsync(revision, cancellationToken);
    }

    /// <summary>Stages the ledger row of one dispatch; the caller saves it.</summary>
    /// <param name="customer">The customer.</param>
    /// <param name="revision">The revision to send.</param>
    /// <param name="trigger">What caused the dispatch.</param>
    /// <param name="source">The document that caused it, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ledger row: queued, or failed when the customer has no address.</returns>
    public Task<CustomerSdsDelivery> QueueAsync(Contact customer, SdsDocumentRevision revision, string trigger, SdsSource? source, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(customer);
        ArgumentNullException.ThrowIfNull(revision);
        return QueueCoreAsync(customer, revision, trigger, source, cancellationToken);
    }

    private static SdsDocumentRevision? Choose(IReadOnlyList<SdsDocumentRevision> active, string wanted) =>
        Fallback.Prepend(wanted)
            .Select(l => active.FirstOrDefault(r => string.Equals(r.Language, l, StringComparison.Ordinal)))
            .FirstOrDefault(r => r is not null);

    private async Task<SdsDocumentRevision?> ResolveCoreAsync(Guid productId, string language, CancellationToken cancellationToken)
    {
        var active = await revisions.ListAsync(r => r.ProductId == productId && r.Status == SdsDocumentRevision.Active, cancellationToken).ConfigureAwait(false);
        return Choose(active, language);
    }

    private async Task<SdsAudience> AudienceCoreAsync(SdsDocumentRevision revision, CancellationToken cancellationToken)
    {
        var (productId, revisionId, language) = (revision.ProductId, revision.Id, revision.Language);
        var buyers = await audience.CustomersWhoBoughtAsync(productId, cancellationToken).ConfigureAwait(false);
        var active = await revisions.ListAsync(r => r.ProductId == productId && r.Status == SdsDocumentRevision.Active, cancellationToken).ConfigureAwait(false);
        IReadOnlyList<SdsDocumentRevision> pool = [.. active.Where(r => !string.Equals(r.Language, language, StringComparison.Ordinal)), revision];
        var held = (await deliveries.ListAsync(d => d.SdsDocumentRevisionId == revisionId && HeldStatuses.Contains(d.DeliveryStatus), cancellationToken).ConfigureAwait(false))
            .Select(d => d.CustomerId)
            .ToHashSet();
        var found = await contacts.ListAsync(c => buyers.Contains(c.Id), cancellationToken).ConfigureAwait(false);
        return new SdsAudience(buyers.Count, [.. found.Where(c => !held.Contains(c.Id) && Choose(pool, CustomerLanguage(c))?.Id == revisionId)]);
    }

    private async Task<CustomerSdsDelivery> QueueCoreAsync(Contact customer, SdsDocumentRevision revision, string trigger, SdsSource? source, CancellationToken cancellationToken)
    {
        // Italian companies with a certified mailbox get the sheet there.
        var pec = !string.IsNullOrEmpty(customer.Pec) && string.Equals(customer.Country, "IT", StringComparison.OrdinalIgnoreCase) ? customer.Pec : null;
        var email = string.IsNullOrEmpty(customer.Email) ? null : customer.Email;
        var reachable = (pec ?? email) is not null;
        var delivery = new CustomerSdsDelivery
        {
            CustomerId = customer.Id,
            ProductId = revision.ProductId,
            SdsDocumentRevisionId = revision.Id,
            TriggerType = trigger,
            SourceDocumentType = source?.Type,
            SourceDocumentId = source?.Id,
            RecipientEmail = email,
            RecipientPec = pec,
            DispatchChannel = pec is null ? "email" : "pec",
            LanguageSent = revision.Language,
            SdsSha256Snapshot = revision.FileHashSha256,
            DeliveryStatus = reachable ? "queued" : "failed",
            ErrorMessage = reachable ? null : "NO_RECIPIENT",
        };
        await deliveries.AddAsync(delivery, cancellationToken).ConfigureAwait(false);
        return delivery;
    }
}
