// <copyright file="UpdateDossierCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BillsPortfolio.Protests;

/// <summary>Handles <see cref="UpdateDossierCommand"/> (Laravel "ProtestService::updateRecovery").</summary>
/// <param name="dossiers">The cases.</param>
/// <param name="reader">The case reader.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateDossierCommandHandler(IRepository<ProtestDossier> dossiers, DossierReader reader, IDateTimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateDossierCommand, DossierDto>
{
    /// <inheritdoc/>
    public Task<DossierDto> Handle(UpdateDossierCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DossierDto> HandleCoreAsync(UpdateDossierCommand request, CancellationToken cancellationToken)
    {
        var dossier = await dossiers.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BillsPortfolioErrors.DossierNotFound();
        dossier.Annotate(request.NotaryName.Or(dossier.NotaryName), request.Notes.Or(dossier.Notes));
        if (request.RecoveryStatus.Value is { } target && !string.Equals(target, dossier.RecoveryStatus, StringComparison.Ordinal))
        {
            if (!RecoveryStatuses.CanMove(dossier.RecoveryStatus, target))
            {
                throw BillsPortfolioErrors.RecoveryNotAllowed(dossier.RecoveryStatus, target);
            }

            dossier.MoveTo(target, DateOnly.FromDateTime(clock.UtcNow));
        }

        dossiers.Update(dossier);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DetailAsync(dossier.Id, cancellationToken).ConfigureAwait(false);
    }
}
