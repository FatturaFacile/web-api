// <copyright file="CreateGovRiskCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="CreateGovRiskCommand"/>.</summary>
/// <param name="access">The policy.</param>
/// <param name="rules">The risk rules.</param>
/// <param name="risks">The risks.</param>
/// <param name="directory">The members.</param>
/// <param name="ledger">The ledger events.</param>
/// <param name="sequence">The progressive numbers.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateGovRiskCommandHandler(GovernanceAccess access, GovernanceRisks rules, IRepository<GovRisk> risks, GovernanceDirectory directory, GovernanceLedger ledger, IDocumentSequence sequence, GovernanceClock clock, IUnitOfWork unitOfWork) : IRequestHandler<CreateGovRiskCommand, GovRiskDto>
{
    /// <inheritdoc/>
    public Task<GovRiskDto> Handle(CreateGovRiskCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GovRiskDto> HandleCoreAsync(CreateGovRiskCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var input = request.Input;
        await directory.EnsureOwnerAsync(input.OwnerId, cancellationToken).ConfigureAwait(false);
        var risk = new GovRisk
        {
            Title = input.Title!,
            Description = input.Description,
            Category = input.Category!,
            Likelihood = input.Likelihood!.Value,
            Impact = input.Impact!.Value,
            ResidualLikelihood = input.ResidualLikelihood,
            ResidualImpact = input.ResidualImpact,
            Treatment = input.Treatment,
            TreatmentNotes = input.TreatmentNotes,
            OwnerId = input.OwnerId,
        };
        GovernanceRisks.Score(risk);
        risk.NextReviewDate = input.NextReviewDate ?? rules.DefaultReviewDate(risk);
        risk.Code = (await sequence.NextAsync(DocumentTypes.GovernanceRisk, clock.Today.Year, cancellationToken).ConfigureAwait(false)).Number;
        await risks.AddAsync(risk, cancellationToken).ConfigureAwait(false);
        await ledger.RecordAsync(
            "GOV_RISK_CREATED",
            nameof(GovRisk),
            risk.Id,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["inherent_score"] = risk.InherentScore, ["rating"] = GovRiskRating.Of(risk.InherentScore) },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await rules.PresentAsync(risk, withControls: false, cancellationToken).ConfigureAwait(false);
    }
}
