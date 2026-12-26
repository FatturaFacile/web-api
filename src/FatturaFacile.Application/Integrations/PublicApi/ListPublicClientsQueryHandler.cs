// <copyright file="ListPublicClientsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Integrations.PublicApi;

/// <summary>Handles <see cref="ListPublicClientsQuery"/> inside the tenant of the key.</summary>
/// <param name="contacts">The customers.</param>
/// <param name="executor">The query executor.</param>
public sealed class ListPublicClientsQueryHandler(IRepository<Contact> contacts, IQueryExecutor executor)
    : IRequestHandler<ListPublicClientsQuery, GridPagedResult<PublicClientDto>>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<PublicClientDto>> Handle(ListPublicClientsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static PublicClientDto Present(Contact c) => new(
        c.Id,
        c.Type,
        string.IsNullOrWhiteSpace(c.CompanyName) ? $"{c.FirstName} {c.LastName}".Trim() : c.CompanyName,
        c.VatNumber,
        c.FiscalCode,
        c.Email,
        c.Phone,
        c.Country,
        c.SdiCode,
        c.Pec,
        c.PaymentTermsDays);

    [SuppressMessage("Performance", "CA1862:Use the 'StringComparison' method overloads", Justification = "Translated to SQL, portable across SQLite and PostgreSQL.")]
    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "Translated to SQL.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "Translated to SQL.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "Translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Major Code Smell", "S1067:Expressions should not be too complex", Justification = "One SQL search over the columns of the customer.")]
    private async Task<GridPagedResult<PublicClientDto>> HandleCoreAsync(ListPublicClientsQuery request, CancellationToken cancellationToken)
    {
        var source = contacts.Query();
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var needle = request.Search.Trim().ToLowerInvariant();
            source = source.Where(c =>
                (c.CompanyName != null && c.CompanyName.ToLower().Contains(needle))
                || (c.FirstName != null && c.FirstName.ToLower().Contains(needle))
                || (c.LastName != null && c.LastName.ToLower().Contains(needle))
                || (c.Email != null && c.Email.ToLower().Contains(needle))
                || (c.VatNumber != null && c.VatNumber.ToLower().Contains(needle))
                || (c.FiscalCode != null && c.FiscalCode.ToLower().Contains(needle)));
        }

        var page = request.Page ?? 1;
        var size = request.PerPage ?? GridRequest.DefaultPerPage;
        var total = await executor.CountAsync(source, cancellationToken).ConfigureAwait(false);
        var skip = (int)Math.Min((long)(page - 1) * size, int.MaxValue);
        var rows = await executor.ToListAsync(
            source.OrderBy(c => c.CompanyName).ThenBy(c => c.LastName).ThenBy(c => c.Id).Skip(skip).Take(size),
            cancellationToken).ConfigureAwait(false);
        return new GridPagedResult<PublicClientDto>([.. rows.Select(Present)], total, page, size);
    }
}
