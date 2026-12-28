// <copyright file="RevokeCertificateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Certificates;

/// <summary>Handles <see cref="RevokeCertificateCommand"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="certificates">The certificates.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="timeProvider">The clock.</param>
public sealed class RevokeCertificateCommandHandler(AssociationCapabilityGate gate, IRepository<AssociationMedicalCertificate> certificates, IUnitOfWork unitOfWork, TimeProvider timeProvider) : IRequestHandler<RevokeCertificateCommand>
{
    /// <inheritdoc/>
    public Task Handle(RevokeCertificateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task HandleCoreAsync(RevokeCertificateCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireHealthAsync(cancellationToken).ConfigureAwait(false);
        var certificate = await certificates.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Certificate not found.");
        certificate.RevokedAt = timeProvider.GetUtcNow().UtcDateTime;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
