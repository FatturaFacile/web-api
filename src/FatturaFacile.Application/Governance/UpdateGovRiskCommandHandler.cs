// <copyright file="UpdateGovRiskCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="UpdateGovRiskCommand"/>.</summary>
/// <param name="access">The policy.</param>
/// <param name="rules">The risk rules.</param>
/// <param name="directory">The members.</param>
/// <param name="ledger">The ledger events.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateGovRiskCommandHandler(GovernanceAccess access, GovernanceRisks rules, GovernanceDirectory directory, GovernanceLedger ledger, IUnitOfWork unitOfWork) : IRequestHandler<UpdateGovRiskCommand, GovRiskDto>
{
    /// <inheritdoc/>
    public Task<GovRiskDto> Handle(UpdateGovRiskCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(GovRisk risk, GovRiskInput input)
    {
        risk.Title = input.TitleSent ? input.Title! : risk.Title;
        risk.Description = input.DescriptionSent ? input.Description : risk.Description;
        risk.Category = input.CategorySent ? input.Category! : risk.Category;
        risk.Likelihood = input.Likelihood ?? risk.Likelihood;
        risk.Impact = input.Impact ?? risk.Impact;
        risk.ResidualLikelihood = input.ResidualLikelihoodSent ? input.ResidualLikelihood : risk.ResidualLikelihood;
        risk.ResidualImpact = input.ResidualImpactSent ? input.ResidualImpact : risk.ResidualImpact;
        risk.Treatment = input.TreatmentSent ? input.Treatment : risk.Treatment;
        risk.TreatmentNotes = input.TreatmentNotesSent ? input.TreatmentNotes : risk.TreatmentNotes;
        risk.OwnerId = input.OwnerIdSent ? input.OwnerId : risk.OwnerId;
        risk.NextReviewDate = input.NextReviewDateSent ? input.NextReviewDate : risk.NextReviewDate;
    }

    private async Task<GovRiskDto> HandleCoreAsync(UpdateGovRiskCommand request, CancellationToken cancellationToken)
    {
        var risk = await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        if (string.Equals(risk.Status, GovRiskStatuses.Closed, StringComparison.Ordinal))
        {
            throw GovernanceErrors.RiskClosed();
        }

        var input = request.Input;
        if (input.OwnerIdSent)
        {
            await directory.EnsureOwnerAsync(input.OwnerId, cancellationToken).ConfigureAwait(false);
        }

        Apply(risk, input);
        GovernanceRisks.Score(risk);
        await ledger.RecordAsync(
            "GOV_RISK_UPDATED",
            nameof(GovRisk),
            risk.Id,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["inherent_score"] = risk.InherentScore, ["residual_score"] = risk.ResidualScore },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await rules.PresentAsync(risk, withControls: false, cancellationToken).ConfigureAwait(false);
    }
}
