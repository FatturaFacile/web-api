// <copyright file="SubmitReimbursementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Reimbursements;

/// <summary>Records a reimbursement waiting for a decision.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="reimbursements">The reimbursements.</param>
/// <param name="members">The registry.</param>
/// <param name="volunteers">The volunteers.</param>
/// <param name="campaigns">The campaigns.</param>
/// <param name="costCenters">The cost centres.</param>
/// <param name="projects">The projects.</param>
/// <param name="accounts">The ledger accounts.</param>
/// <param name="protector">The protector of personal data.</param>
/// <param name="unitOfWork">The unit of work.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class SubmitReimbursementCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationReimbursement> reimbursements,
    IRepository<AssociationMember> members,
    IRepository<AssociationVolunteer> volunteers,
    IRepository<AssociationCampaign> campaigns,
    IRepository<CostCenter> costCenters,
    IProjectLookup projects,
    IRepository<LedgerAccount> accounts,
    ISecretProtector protector,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SubmitReimbursementCommand, ReimbursementDto>
{
    /// <inheritdoc/>
    public Task<ReimbursementDto> Handle(SubmitReimbursementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static RequestValidationException Unknown(string field) =>
        RequestValidationException.ForField(field, $"The selected {field} does not exist.");

    private async Task<ReimbursementDto> HandleCoreAsync(SubmitReimbursementCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        await ReferencesAsync(request, cancellationToken).ConfigureAwait(false);
        var mileage = string.Equals(request.Kind, ReimbursementRules.Mileage, StringComparison.Ordinal);
        var amount = mileage
            ? Math.Round(request.DistanceKm!.Value * request.UnitPrice!.Value, 2, MidpointRounding.AwayFromZero)
            : request.Amount!.Value;
        if (amount <= 0m)
        {
            throw AssociationErrors.RuleViolation("association_governance.amount_not_positive", "The amount must be greater than zero.");
        }

        var costCenterId = request.CostCenterId;
        if (request.CampaignId is { } campaignId)
        {
            var campaign = await campaigns.GetByIdAsync(campaignId, cancellationToken).ConfigureAwait(false)
                ?? throw Unknown("campaign_id");
            costCenterId ??= campaign.CostCenterId;
        }

        var row = new AssociationReimbursement
        {
            MemberId = request.MemberId!.Value,
            VolunteerId = request.VolunteerId,
            Kind = request.Kind!,
            IncurredOn = request.IncurredOn!.Value,
            Description = request.Description!,
            Vehicle = mileage ? request.Vehicle : null,
            PlateProtected = mileage ? protector.Seal(request.Plate) : null,
            DistanceKm = mileage ? request.DistanceKm : null,
            UnitPrice = mileage ? request.UnitPrice : null,
            Amount = amount,
            ProjectId = request.ProjectId,
            CampaignId = request.CampaignId,
            CostCenterId = costCenterId,
            ExpenseAccountId = request.ExpenseAccountId,
            Status = ReimbursementRules.Submitted,
        };
        await reimbursements.AddAsync(row, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ReimbursementMapping.ToDto(row, protector);
    }

    private async Task ReferencesAsync(SubmitReimbursementCommand request, CancellationToken cancellationToken)
    {
        var memberId = request.MemberId!.Value;
        if (!await members.AnyAsync(m => m.Id == memberId, cancellationToken).ConfigureAwait(false))
        {
            throw Unknown("member_id");
        }

        if (request.VolunteerId is { } volunteer && !await volunteers.AnyAsync(v => v.Id == volunteer, cancellationToken).ConfigureAwait(false))
        {
            throw Unknown("volunteer_id");
        }

        if (request.CostCenterId is { } costCenter && !await costCenters.AnyAsync(c => c.Id == costCenter, cancellationToken).ConfigureAwait(false))
        {
            throw Unknown("cost_center_id");
        }

        if (request.ProjectId is { } project && !await projects.ExistsAsync(project, cancellationToken).ConfigureAwait(false))
        {
            throw Unknown("project_id");
        }

        if (request.ExpenseAccountId is { } account && !await accounts.AnyAsync(a => a.Id == account, cancellationToken).ConfigureAwait(false))
        {
            throw Unknown("expense_account_id");
        }
    }
}
