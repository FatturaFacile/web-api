// <copyright file="SaveUsTaxExemptionCertificateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// Handles <see cref="SaveUsTaxExemptionCertificateCommand"/>: needs accounting access (Laravel policy "manageSettings"); a
/// certificate cannot expire before it is issued.
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="certificates">The certificate repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveUsTaxExemptionCertificateCommandHandler(LedgerAccountingAccess access, IRepository<UsTaxExemptionCertificate> certificates, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveUsTaxExemptionCertificateCommand, UsTaxExemptionCertificateDto>
{
    /// <inheritdoc/>
    public Task<UsTaxExemptionCertificateDto> Handle(SaveUsTaxExemptionCertificateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<UsTaxExemptionCertificateDto> HandleCoreAsync(SaveUsTaxExemptionCertificateCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        UsTaxExemptionCertificate certificate;
        if (command.Id is { } id)
        {
            certificate = await certificates.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw UsTaxErrors.CertificateMissing();
            var issued = command.IssuedOn.Or(certificate.IssuedOn) ?? certificate.IssuedOn;
            var expires = command.ExpiresOn.Or(certificate.ExpiresOn);
            if (expires is { } end && end < issued)
            {
                throw UsTaxErrors.EndBeforeStart("expires_on", "issued_on");
            }

            certificate.Revise(
                command.JurisdictionId.Or(certificate.JurisdictionId),
                command.CertificateNumber.Or(certificate.CertificateNumber) ?? certificate.CertificateNumber,
                command.Reason.Or(certificate.Reason) ?? certificate.Reason,
                issued,
                expires,
                command.IsActive.Or(certificate.IsActive) ?? certificate.IsActive,
                command.Notes.Or(certificate.Notes));
            certificates.Update(certificate);
        }
        else
        {
            var issued = command.IssuedOn.Value.GetValueOrDefault();
            certificate = new UsTaxExemptionCertificate(command.ContactId.Value.GetValueOrDefault(), command.State.Value!, command.CertificateNumber.Value!, issued);
            certificate.Revise(
                command.JurisdictionId.Value,
                command.CertificateNumber.Value!,
                command.Reason.Or(UsTaxVocabulary.ReasonResale) ?? UsTaxVocabulary.ReasonResale,
                issued,
                command.ExpiresOn.Value,
                command.IsActive.Or(fallback: true) ?? true,
                command.Notes.Value);
            await certificates.AddAsync(certificate, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return UsTaxExemptionCertificateDto.From(certificate);
    }
}
