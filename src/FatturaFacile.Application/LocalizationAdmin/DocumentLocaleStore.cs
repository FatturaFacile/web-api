// <copyright file="DocumentLocaleStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Reads and changes the print language of documents, behind the module access of each type.</summary>
/// <param name="access">The caller.</param>
/// <param name="modules">The module access.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="quotes">The quotes.</param>
/// <param name="deliveryNotes">The delivery notes.</param>
/// <param name="reminders">The payment reminders.</param>
/// <param name="orders">The purchase orders.</param>
public sealed class DocumentLocaleStore(
    LocalizationAccess access,
    IModuleAccessGate modules,
    IRepository<Invoice> invoices,
    IRepository<Quote> quotes,
    IRepository<DeliveryNote> deliveryNotes,
    IRepository<PaymentReminder> reminders,
    IRepository<PurchaseOrder> orders)
{
    /// <summary>Reads the print language of a document, changing it when a language is given.</summary>
    /// <param name="type">The document type.</param>
    /// <param name="id">The document.</param>
    /// <param name="locale">The new language, or <see langword="null"/> to only read.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The language.</returns>
    /// <exception cref="EntityNotFoundException">The type or the document is unknown.</exception>
    /// <exception cref="ForbiddenAccessException">The module access is missing.</exception>
    /// <exception cref="BusinessRuleViolationException">The document is no longer a draft.</exception>
    public async Task<DocumentLocaleDto> AccessAsync(string type, Guid id, string? locale, CancellationToken cancellationToken)
    {
        var module = DocumentTypes.ModuleOf(type) ?? throw EntityNotFoundException.For("Document", type);
        var level = locale is null ? ModuleAccessLevel.Read : ModuleAccessLevel.Write;
        if (!await modules.AllowsAsync(access.GetUserId(), access.GetTenantId(), module, level, cancellationToken).ConfigureAwait(false))
        {
            throw new ForbiddenAccessException();
        }

        var document = await LoadAsync(type, id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(type, id);
        if (locale is null)
        {
            return new DocumentLocaleDto(type, id, document.Locale, document.IsEditable);
        }

        if (!document.IsEditable)
        {
            throw new BusinessRuleViolationException("document_locale_frozen", "An issued document keeps the language it was issued in.");
        }

        document.Change(locale);
        return new DocumentLocaleDto(type, id, locale, IsEditable: true);
    }

    private static bool Is(string status, string expected) => string.Equals(status, expected, StringComparison.Ordinal);

    private async Task<Document?> LoadAsync(string type, Guid id, CancellationToken cancellationToken) => type switch
    {
        DocumentTypes.Invoice => (await invoices.ListAsync(d => d.Id == id, cancellationToken).ConfigureAwait(false))
            .Select(d => new Document(d.Locale, Is(d.Status, InvoiceStatuses.Draft), l =>
            {
                d.SetLocale(l);
                invoices.Update(d);
            }))
            .FirstOrDefault(),
        DocumentTypes.Quote => (await quotes.ListAsync(d => d.Id == id, cancellationToken).ConfigureAwait(false))
            .Select(d => new Document(d.Locale, Is(d.Status, QuoteStatus.Draft), l =>
            {
                d.SetLocale(l);
                quotes.Update(d);
            }))
            .FirstOrDefault(),
        DocumentTypes.DeliveryNote => (await deliveryNotes.ListAsync(d => d.Id == id, cancellationToken).ConfigureAwait(false))
            .Select(d => new Document(d.Locale, Is(d.Status, DeliveryNoteStatus.Draft), l =>
            {
                d.SetLocale(l);
                deliveryNotes.Update(d);
            }))
            .FirstOrDefault(),
        DocumentTypes.PaymentReminder => (await reminders.ListAsync(d => d.Id == id, cancellationToken).ConfigureAwait(false))
            .Select(d => new Document(d.Locale, Is(d.Status, PaymentReminder.QueuedStatus), l =>
            {
                d.SetLocale(l);
                reminders.Update(d);
            }))
            .FirstOrDefault(),
        _ => (await orders.ListAsync(d => d.Id == id, cancellationToken).ConfigureAwait(false))
            .Select(d => new Document(d.Locale, Is(d.Status, PurchaseOrderStatus.Draft), l =>
            {
                d.SetLocale(l);
                orders.Update(d);
            }))
            .FirstOrDefault(),
    };

    private sealed record Document(string? Locale, bool IsEditable, Action<string> Change);
}
