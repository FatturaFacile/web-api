// <copyright file="SaveRecipientCertificateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.WithholdingRecipients;
using MediatR;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Handles <see cref="SaveRecipientCertificateCommand"/>.</summary>
/// <param name="records">The recipients.</param>
/// <param name="certificates">The declarations.</param>
/// <param name="views">The responses.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveRecipientCertificateCommandHandler(
    RecipientRecords records,
    IRepository<AgentReducedWithholdingCertificate> certificates,
    RecipientViews views,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveRecipientCertificateCommand, RecipientCertificateDto>
{
    /// <inheritdoc/>
    public Task<RecipientCertificateDto> Handle(SaveRecipientCertificateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RecipientCertificateDto> HandleCoreAsync(SaveRecipientCertificateCommand request, CancellationToken cancellationToken)
    {
        var profile = await records.RequireAsync(request.RecipientId, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(profile.Regime, RecipientRegimes.Agent25Bis, StringComparison.Ordinal))
        {
            throw WithholdingRecipientErrors.CertificateNotApplicable();
        }

        var certificate = new AgentReducedWithholdingCertificate
        {
            RecipientProfileId = profile.Id,
            FiscalYear = request.FiscalYear!.Value,
            ReceivedOn = request.ReceivedOn!.Value,
            ValidFrom = request.ValidFrom!.Value,
            ValidTo = request.ValidTo!.Value,
            PecMessageId = request.PecMessageId,
            PecArchiveReference = request.PecArchiveReference,
            Notes = request.Notes,
        };
        await certificates.AddAsync(certificate, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return views.Certificate(certificate);
    }
}
