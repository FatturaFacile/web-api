// <copyright file="UpdateRevisionComplianceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Plm.Common;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Plm.Compliance;

/// <summary>Records the dossier of a revision.</summary>
/// <param name="revisions">The revisions.</param>
/// <param name="dossiers">The dossiers.</param>
/// <param name="strategies">The strategies.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateRevisionComplianceCommandHandler(IRepository<ItemRevision> revisions, IRepository<TechnicalDossier> dossiers, PlmComplianceStrategies strategies, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateRevisionComplianceCommand, ComplianceEvaluationDto>
{
    /// <inheritdoc/>
    public Task<ComplianceEvaluationDto> Handle(UpdateRevisionComplianceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(TechnicalDossier dossier, UpdateRevisionComplianceCommand request, Guid revisionId)
    {
        var fallbackCode = "TECH-" + revisionId.ToString("N")[^12..].ToUpperInvariant();
        dossier.DossierCode = request.DossierCode.Value ?? (dossier.DossierCode.Length > 0 ? dossier.DossierCode : fallbackCode);
        dossier.MachineryDirectiveRef = request.MachineryDirectiveRef.Value
            ?? (dossier.MachineryDirectiveRef.Length > 0 ? dossier.MachineryDirectiveRef : "2006/42/EC + EU 2023/1230 + CH OMacch (RS 819.14)");
        dossier.OmacchMraChEuCompliant = request.OmacchMraChEuCompliant.Value ?? dossier.OmacchMraChEuCompliant;
        if (request.ChecklistItemsJson.Value is { } entries)
        {
            var stored = entries.Select(e => new ChecklistEntryDto { Code = e.Code.Value!, Regulation = e.Regulation.Value ?? string.Empty, Status = e.Status.Value! });
            dossier.ChecklistItemsJson = JsonSerializer.Serialize(stored, PlmJson.Options);
        }
    }

    private async Task<ComplianceEvaluationDto> HandleCoreAsync(UpdateRevisionComplianceCommand request, CancellationToken cancellationToken)
    {
        var revision = await revisions.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw PlmErrors.RevisionNotFound();
        var strategy = strategies.Resolve(request.StrategyCode.Value);
        revision.RohsAndReachCompliant = request.RohsAndReachCompliant.Value ?? revision.RohsAndReachCompliant;
        revision.ConflictMineralsCompliant = request.ConflictMineralsCompliant.Value ?? revision.ConflictMineralsCompliant;
        revision.TechnicalFileRef = request.TechnicalFileRef.Or(revision.TechnicalFileRef);
        revisions.Update(revision);
        var id = revision.Id;
        var dossier = (await dossiers.ListAsync(d => d.RevisionId == id, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var created = dossier is null;
        dossier ??= new TechnicalDossier { ItemId = revision.ItemId, RevisionId = id };
        Apply(dossier, request, id);
        dossier.StrategyCode = strategy.Code;

        // Saved first, so that the evaluation sees the new flags of the components' own revisions.
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var evaluation = await strategy.EvaluateAsync(revision, dossier, cancellationToken).ConfigureAwait(false);
        var declaration = evaluation.OverallCompliant ? "compliant" : "in_progress";
        dossier.CeDeclarationStatus = request.CeDeclarationStatus.Value ?? declaration;
        dossier.UkcaDeclarationStatus = request.UkcaDeclarationStatus.Value ?? declaration;
        dossier.RohsCompliant = evaluation.RohsCompliant;
        dossier.ReachSvhcCompliant = evaluation.ReachCompliant;
        dossier.ConflictMineralsCompliant = evaluation.ConflictMineralsCompliant;
        dossier.IsoAuditStandardsJson = JsonSerializer.Serialize(evaluation.IsoAuditReadiness.Keys, PlmJson.Options);
        dossier.BomComplianceRollupJson = JsonSerializer.Serialize(evaluation, PlmJson.Options);
        dossier.LastEvaluatedAt = evaluation.EvaluatedAt;
        if (created)
        {
            await dossiers.AddAsync(dossier, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            dossiers.Update(dossier);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return evaluation;
    }
}
