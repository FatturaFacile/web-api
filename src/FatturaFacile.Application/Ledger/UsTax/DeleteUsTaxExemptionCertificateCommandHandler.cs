// <copyright file="DeleteUsTaxExemptionCertificateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// Handles <see cref="DeleteUsTaxExemptionCertificateCommand"/>: needs accounting access (Laravel policy "manageSettings"); the
/// certificate is soft-deleted.
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="certificates">The certificate repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteUsTaxExemptionCertificateCommandHandler(LedgerAccountingAccess access, IRepository<UsTaxExemptionCertificate> certificates, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteUsTaxExemptionCertificateCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteUsTaxExemptionCertificateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteUsTaxExemptionCertificateCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var certificate = await certificates.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw UsTaxErrors.CertificateMissing();
        certificates.Remove(certificate);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
