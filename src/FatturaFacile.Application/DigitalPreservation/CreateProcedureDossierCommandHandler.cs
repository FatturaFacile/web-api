// <copyright file="CreateProcedureDossierCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.DocumentTrust;
using FatturaFacile.Domain.DigitalPreservation;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Writes a new draft version of the procedure dossier; the version is the next of the company.</summary>
/// <param name="dossiers">The dossiers.</param>
/// <param name="access">The access rules.</param>
/// <param name="audit">The audit of the module.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateProcedureDossierCommandHandler(
    IRepository<PreservationProcedureDossier> dossiers,
    TrustAccess access,
    DigitalPreservationAudit audit,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateProcedureDossierCommand, ProcedureDossierDto>
{
    /// <inheritdoc/>
    public Task<ProcedureDossierDto> Handle(CreateProcedureDossierCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProcedureDossierDto> HandleCoreAsync(CreateProcedureDossierCommand request, CancellationToken cancellationToken)
    {
        _ = access.RequireUser();
        var existing = await dossiers.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var dossier = new PreservationProcedureDossier
        {
            Version = existing.Count == 0 ? 1 : existing.Max(d => d.Version) + 1,
            Title = request.Title!.Trim(),
            OrganisationDescription = request.OrganisationDescription!.Trim(),
            Responsibilities = request.Responsibilities!.Trim(),
            ProcessDescription = request.ProcessDescription!.Trim(),
            TechnicalDescription = request.TechnicalDescription!.Trim(),
            SecurityMeasures = request.SecurityMeasures!.Trim(),
            PeriodicCheckPolicy = request.PeriodicCheckPolicy!.Trim(),
            ValidFrom = request.ValidFrom!.Value,
            Status = PreservationDossierStatuses.Draft,
        };
        dossier.ContentSha256 = ProcedureDossierHasher.Compute(dossier);
        await dossiers.AddAsync(dossier, cancellationToken).ConfigureAwait(false);
        await audit.AppendDossierAsync(
            DigitalPreservationAudit.DossierCreated,
            dossier,
            before: null,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["version"] = dossier.Version, ["title"] = dossier.Title, ["content_sha256"] = dossier.ContentSha256 },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ProcedureDossierDto>(dossier);
    }
}
