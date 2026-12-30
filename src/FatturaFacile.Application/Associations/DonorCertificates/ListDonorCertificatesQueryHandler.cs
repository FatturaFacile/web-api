// <copyright file="ListDonorCertificatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.DonorCertificates;

/// <summary>Handles <see cref="ListDonorCertificatesQuery"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="certificates">The certificates.</param>
/// <param name="grid">The grid engine.</param>
/// <param name="protector">The protector of the holders.</param>
public sealed class ListDonorCertificatesQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationDonorTaxCertificate> certificates,
    IGridQuery grid,
    ISecretProtector protector)
    : IRequestHandler<ListDonorCertificatesQuery, GridResult<DonorCertificateDto>>
{
    private static readonly GridColumnMap<AssociationDonorTaxCertificate> Columns = new GridColumnMap<AssociationDonorTaxCertificate>()
        .Add("fiscal_year", x => x.FiscalYear)
        .Add("certificate_number", x => x.CertificateNumber)
        .Add("sequential_number", x => x.SequentialNumber)
        .Add("issued_on", x => x.IssuedOn)
        .Add("donor_id", x => x.DonorId);

    /// <inheritdoc/>
    public Task<GridResult<DonorCertificateDto>> Handle(ListDonorCertificatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<DonorCertificateDto>> HandleCoreAsync(ListDonorCertificatesQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireReadAsync(cancellationToken).ConfigureAwait(false);
        var source = certificates.Query();
        if (request.Year is { } year)
        {
            source = source.Where(c => c.FiscalYear == year);
        }

        if (request.DonorId is { } donorId)
        {
            source = source.Where(c => c.DonorId == donorId);
        }

        var result = await grid.ExecuteAsync(
            source.OrderByDescending(c => c.FiscalYear).ThenByDescending(c => c.SequentialNumber),
            Columns,
            request.Grid,
            page => page,
            cancellationToken).ConfigureAwait(false);
        return result.Map(c => DonorCertificateDto.From(c, protector));
    }
}
