// <copyright file="GetRevisionComplianceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Plm.Common;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Plm.Compliance;

/// <summary>Evaluates the compliance of a revision.</summary>
/// <param name="revisions">The revisions.</param>
/// <param name="dossiers">The dossiers.</param>
/// <param name="strategies">The strategies.</param>
public sealed class GetRevisionComplianceQueryHandler(IRepository<ItemRevision> revisions, IRepository<TechnicalDossier> dossiers, PlmComplianceStrategies strategies)
    : IRequestHandler<GetRevisionComplianceQuery, ComplianceEvaluationDto>
{
    /// <inheritdoc/>
    public Task<ComplianceEvaluationDto> Handle(GetRevisionComplianceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ComplianceEvaluationDto> HandleCoreAsync(GetRevisionComplianceQuery request, CancellationToken cancellationToken)
    {
        var revision = await revisions.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw PlmErrors.RevisionNotFound();
        var strategy = strategies.Resolve(request.Strategy);
        var id = revision.Id;
        var dossier = (await dossiers.ListAsync(d => d.RevisionId == id, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return await strategy.EvaluateAsync(revision, dossier, cancellationToken).ConfigureAwait(false);
    }
}
