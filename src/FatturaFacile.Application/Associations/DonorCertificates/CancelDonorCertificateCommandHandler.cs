// <copyright file="CancelDonorCertificateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.DonorCertificates;

/// <summary>Handles <see cref="CancelDonorCertificateCommand"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="certificates">The certificates.</param>
/// <param name="donations">The donations.</param>
/// <param name="protector">The protector of the holder.</param>
/// <param name="timeProvider">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CancelDonorCertificateCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationDonorTaxCertificate> certificates,
    IRepository<AssociationDonation> donations,
    ISecretProtector protector,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CancelDonorCertificateCommand, DonorCertificateDto>
{
    /// <inheritdoc/>
    public Task<DonorCertificateDto> Handle(CancelDonorCertificateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DonorCertificateDto> HandleCoreAsync(CancelDonorCertificateCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireFinanceAsync(cancellationToken).ConfigureAwait(false);
        var certificate = await certificates.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Certificate not found.");
        if (certificate.CancelledAt is not null)
        {
            throw AssociationErrors.Conflict("association_finance.certificate_cancelled", "This certificate is already cancelled.");
        }

        certificate.CancelledAt = timeProvider.GetUtcNow().UtcDateTime;
        certificate.CancellationReason = request.Reason;
        certificates.Update(certificate);
        foreach (var listed in await donations.ListAsync(d => d.CertificateId == certificate.Id, cancellationToken).ConfigureAwait(false))
        {
            // Loaded tracked: the certificate guards against concurrent changes, so its stored value must be known on save
            var donation = await donations.GetByIdAsync(listed.Id, cancellationToken).ConfigureAwait(false) ?? listed;
            donation.CertificateId = null;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return DonorCertificateDto.From(certificate, protector);
    }
}
