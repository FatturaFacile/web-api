// <copyright file="ListCertificatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Quality.Inspections;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Certificates;

/// <summary>Handles <see cref="ListCertificatesQuery"/>.</summary>
/// <param name="book">The inspection book.</param>
/// <param name="certificates">The certificates.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListCertificatesQueryHandler(InspectionBook book, IRepository<QualityCertificate> certificates, IMapper mapper)
    : IRequestHandler<ListCertificatesQuery, IReadOnlyList<CertificateDto>>
{
    /// <inheritdoc />
    public Task<IReadOnlyList<CertificateDto>> Handle(ListCertificatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CertificateDto>> HandleCoreAsync(ListCertificatesQuery request, CancellationToken cancellationToken)
    {
        var inspection = await book.RequireAsync(request.InspectionId, cancellationToken).ConfigureAwait(false);
        var id = inspection.Id;
        var found = await certificates.ListAsync(c => c.InspectionId == id, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderByDescending(c => c.GeneratedAt).ThenByDescending(c => c.Number, StringComparer.Ordinal).Select(mapper.Map<CertificateDto>)];
    }
}
