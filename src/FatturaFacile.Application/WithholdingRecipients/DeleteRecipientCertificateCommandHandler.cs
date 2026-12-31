// <copyright file="DeleteRecipientCertificateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.WithholdingRecipients;
using MediatR;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Handles <see cref="DeleteRecipientCertificateCommand"/>.</summary>
/// <param name="certificates">The declarations.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteRecipientCertificateCommandHandler(IRepository<AgentReducedWithholdingCertificate> certificates, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteRecipientCertificateCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteRecipientCertificateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteRecipientCertificateCommand request, CancellationToken cancellationToken)
    {
        var certificate = await certificates.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw WithholdingRecipientErrors.CertificateNotFound();
        certificates.Remove(certificate);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
