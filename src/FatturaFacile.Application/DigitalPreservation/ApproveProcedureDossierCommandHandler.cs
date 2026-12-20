// <copyright file="ApproveProcedureDossierCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.DocumentTrust;
using FatturaFacile.Domain.DigitalPreservation;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Approves a draft procedure dossier (owners and administrators) and supersedes the one in force.</summary>
/// <param name="dossiers">The dossiers.</param>
/// <param name="access">The access rules.</param>
/// <param name="audit">The audit of the module.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ApproveProcedureDossierCommandHandler(
    IRepository<PreservationProcedureDossier> dossiers,
    TrustAccess access,
    DigitalPreservationAudit audit,
    IDateTimeProvider clock,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ApproveProcedureDossierCommand, ProcedureDossierDto>
{
    /// <inheritdoc/>
    public Task<ProcedureDossierDto> Handle(ApproveProcedureDossierCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProcedureDossierDto> HandleCoreAsync(ApproveProcedureDossierCommand request, CancellationToken cancellationToken)
    {
        var userId = await access.RequireManagerAsync(cancellationToken).ConfigureAwait(false);
        var dossier = await dossiers.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw DossierErrors.NotFound();
        if (!string.Equals(dossier.Status, PreservationDossierStatuses.Draft, StringComparison.Ordinal))
        {
            throw DossierErrors.NotDraft();
        }

        var inForce = await dossiers.ListAsync(d => d.Status == PreservationDossierStatuses.Approved, cancellationToken).ConfigureAwait(false);
        foreach (var previous in inForce)
        {
            previous.Status = PreservationDossierStatuses.Superseded;
            dossiers.Update(previous);
        }

        dossier.Status = PreservationDossierStatuses.Approved;
        dossier.ApprovedBy = userId;
        dossier.ApprovedAt = clock.UtcNow;
        dossiers.Update(dossier);
        await audit.AppendDossierAsync(
            DigitalPreservationAudit.DossierApproved,
            dossier,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = PreservationDossierStatuses.Draft },
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = dossier.Status, ["version"] = dossier.Version, ["superseded"] = inForce.Count },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ProcedureDossierDto>(dossier);
    }
}
