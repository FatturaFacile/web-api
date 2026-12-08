// <copyright file="ListEbillTransmissionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.SwissEbill.Payload;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.SwissEbill;
using MediatR;

namespace FatturaFacile.Application.SwissEbill.Transmissions;

/// <summary>
/// Handles <see cref="ListEbillTransmissionsQuery"/>.
/// </summary>
/// <param name="transmissions">The transmissions.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="gridQuery">The grid.</param>
public sealed class ListEbillTransmissionsQueryHandler(
    IRepository<EbillTransmission> transmissions,
    IRepository<Invoice> invoices,
    IRepository<Contact> contacts,
    IGridQuery gridQuery)
    : IRequestHandler<ListEbillTransmissionsQuery, GridResult<EbillTransmissionDto>>
{
    /// <inheritdoc />
    public Task<GridResult<EbillTransmissionDto>> Handle(ListEbillTransmissionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    [SuppressMessage("Performance", "CA1862:Use the StringComparison method overloads", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    private static Expression<Func<Invoice, bool>> Numbered(string term) => i => i.InvoiceNumber.ToLower().Contains(term);

    [SuppressMessage("Performance", "CA1862:Use the StringComparison method overloads", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    private static Expression<Func<EbillTransmission, bool>> Searching(string term, IQueryable<Guid> invoiceIds) => t =>
        (t.SixTransactionId != null && t.SixTransactionId.ToLower().Contains(term))
        || t.RecipientId.ToLower().Contains(term)
        || invoiceIds.Contains(t.InvoiceId);

    private async Task<GridResult<EbillTransmissionDto>> HandleCoreAsync(ListEbillTransmissionsQuery request, CancellationToken cancellationToken)
    {
        var result = await gridQuery.ExecuteAsync(
            Filtered(request.Filter).OrderByDescending(t => t.CreatedAt).ThenByDescending(t => t.Id),
            EbillTransmissionListing.Columns,
            request.Grid,
            rows => rows,
            cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<EbillTransmissionDto>(values);
        }

        var page = result.Page!;
        var invoiceIds = page.Items.Select(t => t.InvoiceId).Distinct().ToList();
        var contactIds = page.Items.Where(t => t.ContactId != null).Select(t => t.ContactId!.Value).Distinct().ToList();
        var numbers = (await invoices.ListAsync(i => invoiceIds.Contains(i.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(i => i.Id, i => i.InvoiceNumber);
        var names = (await contacts.ListAsync(c => contactIds.Contains(c.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(c => c.Id, EbillInvoiceData.DisplayName);
        var rows = page.Items
            .Select(t => EbillTransmissionPresenter.Present(t) with
            {
                InvoiceNumber = numbers.GetValueOrDefault(t.InvoiceId),
                CustomerName = t.ContactId is { } contactId ? names.GetValueOrDefault(contactId) : null,
            })
            .ToList();
        return GridResult.FromPage(new GridPagedResult<EbillTransmissionDto>(rows, page.Total, page.CurrentPage, page.PerPage));
    }

    private IQueryable<EbillTransmission> Filtered(EbillTransmissionFilter filter)
    {
        var query = EbillTransmissionListing.CreatedWithin(transmissions.Query(), filter);
        if (!string.IsNullOrEmpty(filter.Status))
        {
            var status = filter.Status;
            query = query.Where(t => t.Status == status);
        }

        if (!string.IsNullOrEmpty(filter.ChannelType))
        {
            var channel = filter.ChannelType;
            query = query.Where(t => t.ChannelType == channel);
        }

        if (Guid.TryParse(filter.CustomerId, out var customerId))
        {
            query = query.Where(t => t.ContactId == customerId);
        }

        if (Guid.TryParse(filter.InvoiceId, out var invoiceId))
        {
            query = query.Where(t => t.InvoiceId == invoiceId);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = string.Concat(filter.Search.Trim().Select(char.ToLowerInvariant));
            var matching = invoices.Query().Where(Numbered(term)).Select(i => i.Id);
            query = query.Where(Searching(term, matching));
        }

        return query;
    }
}
