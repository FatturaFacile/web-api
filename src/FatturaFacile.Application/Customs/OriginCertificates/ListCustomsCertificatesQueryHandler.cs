// <copyright file="ListCustomsCertificatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs.OriginCertificates;

/// <summary>Handles <see cref="ListCustomsCertificatesQuery"/>.</summary>
/// <param name="certificates">The certificates.</param>
/// <param name="store">The presentation of a certificate.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListCustomsCertificatesQueryHandler(IRepository<CustomsOriginCertificate> certificates, CustomsCertificateStore store, IGridQuery gridQuery)
    : IRequestHandler<ListCustomsCertificatesQuery, GridResult<CustomsCertificateDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CustomsCertificateDto>> Handle(ListCustomsCertificatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "Translated to SQL LOWER by the database provider.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "Translated to SQL LOWER by the database provider.")]
    [SuppressMessage("Performance", "CA1862:Use the 'StringComparison' method overloads to perform case-insensitive string comparisons", Justification = "The overload is not translated to SQL.")]
    [SuppressMessage("Globalization", "MA0011:IFormatProvider is missing", Justification = "Translated to SQL LOWER by the database provider.")]
    private static IQueryable<CustomsOriginCertificate> Matching(IQueryable<CustomsOriginCertificate> query, string needle) =>
        query.Where(c => c.CertificateNumber.ToLower().Contains(needle) || c.ConsigneeName.ToLower().Contains(needle));

    private async Task<GridResult<CustomsCertificateDto>> HandleCoreAsync(ListCustomsCertificatesQuery request, CancellationToken cancellationToken)
    {
        var (status, type, invoice) = (request.Status, request.CertificateType, request.InvoiceId);
        var query = certificates.Query();
        if (status is not null)
        {
            query = query.Where(c => c.Status == status);
        }

        if (type is not null)
        {
            query = query.Where(c => c.CertificateType == type);
        }

        if (invoice is { } id)
        {
            query = query.Where(c => c.InvoiceId == id);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            query = Matching(query, request.Search.Trim().ToLowerInvariant());
        }

        var ordered = query.OrderByDescending(c => c.IssuedOn).ThenByDescending(c => c.CertificateNumber);
        var page = await gridQuery.ExecuteAsync(ordered, CustomsListings.OriginCertificates, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        var ids = page.Page?.Items.Select(c => c.Id).ToList() ?? [];
        var counts = await store.LineCountsAsync(ids, cancellationToken).ConfigureAwait(false);
        return page.Map(c => store.Present(c, goods: null) with { LinesCount = counts.GetValueOrDefault(c.Id) });
    }
}
