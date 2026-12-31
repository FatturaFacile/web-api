// <copyright file="SyncLex398InvoicesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Associations.Lex398;

/// <summary>
/// Handles <see cref="SyncLex398InvoicesCommand"/>. The internal documents of the fee receipts are not commercial income.
/// </summary>
/// <param name="gate">The gate.</param>
/// <param name="register">The register.</param>
/// <param name="entries">The entries.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="payments">The fee payments.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class SyncLex398InvoicesCommandHandler(
    AssociationCapabilityGate gate,
    Lex398Register register,
    IRepository<AssociationLex398Entry> entries,
    IRepository<Invoice> invoices,
    IRepository<Contact> contacts,
    IRepository<AssociationFeePayment> payments,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SyncLex398InvoicesCommand, Lex398SyncResultDto>
{
    private static readonly string[] Types = [InvoiceTypes.Standard, InvoiceTypes.SdiElectronic, InvoiceTypes.CreditNote];

    /// <inheritdoc/>
    public Task<Lex398SyncResultDto> Handle(SyncLex398InvoicesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool IsCommercial(Invoice invoice, HashSet<Guid?> known, HashSet<Guid> fees)
    {
        if (invoice.IsSelfInvoice || known.Contains(invoice.Id))
        {
            return false;
        }

        // Neither the document of a fee receipt nor the credit note that reverses it.
        return !fees.Contains(invoice.Id) && (invoice.RelatedInvoiceId is not { } related || !fees.Contains(related));
    }

    private async Task<Lex398SyncResultDto> HandleCoreAsync(SyncLex398InvoicesCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireFinanceAsync(cancellationToken).ConfigureAwait(false);
        await register.EnsureEnabledAsync(cancellationToken).ConfigureAwait(false);
        if (request.Year is < 1 or > 9999)
        {
            return new Lex398SyncResultDto(0);
        }

        var first = new DateOnly(request.Year, 1, 1);
        var last = new DateOnly(request.Year, 12, 31);
        var posted = await invoices.ListAsync(
            i => i.Date >= first && i.Date <= last && i.Status == InvoiceStatuses.Posted && Types.Contains(i.InvoiceType),
            cancellationToken).ConfigureAwait(false);
        var known = (await entries.ListAsync(e => e.SourceType == AssociationLex398Entry.InvoiceSource, cancellationToken).ConfigureAwait(false))
            .Select(e => e.SourceId)
            .ToHashSet();
        var fees = (await payments.ListAsync(p => p.InvoiceId != null, cancellationToken).ConfigureAwait(false))
            .Select(p => p.InvoiceId!.Value)
            .ToHashSet();

        var added = posted
            .Where(i => IsCommercial(i, known, fees))
            .OrderBy(i => i.Date)
            .ToList();
        var contactIds = added.Select(i => i.ContactId).Distinct().ToList();
        var names = (await contacts.ListAsync(c => contactIds.Contains(c.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(c => c.Id, c => c.DisplayName);

        foreach (var invoice in added)
        {
            var sign = invoice.IsCreditNote ? -1m : 1m;
            var name = names.GetValueOrDefault(invoice.ContactId)?.Trim();
            await entries.AddAsync(
                new AssociationLex398Entry
                {
                    EntryDate = invoice.Date,
                    DocumentNumber = invoice.InvoiceNumber.Length > 60 ? invoice.InvoiceNumber[..60] : invoice.InvoiceNumber,
                    Counterparty = string.IsNullOrEmpty(name) ? null : name[..Math.Min(name.Length, 255)],
                    TaxableAmount = invoice.TotalNet * sign,
                    VatAmount = invoice.TotalTax * sign,
                    TotalAmount = (invoice.TotalNet + invoice.TotalTax) * sign,
                    SourceType = AssociationLex398Entry.InvoiceSource,
                    SourceId = invoice.Id,
                    RecordedBy = currentUser.UserId,
                },
                cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new Lex398SyncResultDto(added.Count);
    }
}
