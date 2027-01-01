// <copyright file="SupplierOnboardingHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierPortals;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The buyer side of the portal onboarding.</summary>
/// <param name="onboardings">The onboardings.</param>
/// <param name="suppliers">The suppliers.</param>
/// <param name="users">The portal users.</param>
/// <param name="accessLinks">The link issuer.</param>
/// <param name="reader">The reader.</param>
/// <param name="activity">The activity recorder.</param>
/// <param name="context">The acting user, clock and paging.</param>
/// <param name="approval">What keeps a supplier from approval.</param>
/// <param name="gate">Who may decide.</param>
/// <param name="qualification">The qualification tables.</param>
/// <param name="risk">The risk evaluator.</param>
public sealed class SupplierOnboardingHandlers(
    IRepository<SupplierPortalOnboarding> onboardings,
    IRepository<Supplier> suppliers,
    IRepository<SupplierPortalUser> users,
    SupplierPortalAccessLinks accessLinks,
    SupplierOnboardingReader reader,
    SupplierActivityRecorder activity,
    SupplierPortalContext context,
    SupplierApprovalGate approval,
    SupplierPortalGate gate,
    SupplierQualificationStore qualification,
    SupplierRiskEvaluator risk)
    : IRequestHandler<ListSupplierOnboardingsQuery, GridPagedResult<SupplierPortalOnboardingDto>>,
      IRequestHandler<GetSupplierOnboardingQuery, SupplierOnboardingDetailDto>,
      IRequestHandler<InviteSupplierOnboardingCommand, SupplierPortalOnboardingDto>,
      IRequestHandler<MoveSupplierOnboardingCommand, SupplierPortalOnboardingDto>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<SupplierPortalOnboardingDto>> Handle(ListSupplierOnboardingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var query = onboardings.Query();
        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            query = query.Where(o => o.Status == request.Status);
        }

        if (!string.IsNullOrWhiteSpace(request.Country))
        {
            query = query.Where(o => o.Country == request.Country);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim();
            var matches = suppliers.Query().Where(s => s.CompanyName.Contains(term)).Select(s => s.Id);
            query = query.Where(o => matches.Contains(o.SupplierId));
        }

        return context.Paging.PageAsync<SupplierPortalOnboarding, SupplierPortalOnboardingDto>(
            query.OrderByDescending(o => o.CreatedAt).ThenByDescending(o => o.Id),
            request.Page,
            request.PerPage,
            async rows =>
            {
                var result = new List<SupplierPortalOnboardingDto>(rows.Count);
                foreach (var row in rows)
                {
                    result.Add(await reader.PresentAsync(row, await SupplierAsync(row.SupplierId, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false));
                }

                return result;
            },
            cancellationToken);
    }

    /// <inheritdoc/>
    public Task<SupplierOnboardingDetailDto> Handle(GetSupplierOnboardingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<SupplierPortalOnboardingDto> Handle(InviteSupplierOnboardingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<SupplierPortalOnboardingDto> Handle(MoveSupplierOnboardingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SupplierOnboardingDetailDto> HandleCoreAsync(GetSupplierOnboardingQuery request, CancellationToken cancellationToken)
    {
        var onboarding = await OnboardingAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var supplier = await SupplierAsync(onboarding.SupplierId, cancellationToken).ConfigureAwait(false);
        var detail = await reader.DetailAsync(onboarding, supplier, cancellationToken).ConfigureAwait(false);

        // The risk flag shown here is calculated now and not saved: a read writes nothing.
        var readiness = await approval.AssessAsync(onboarding, supplier, cancellationToken).ConfigureAwait(false);
        var assessment = readiness.Assessment is null
            ? null
            : (await qualification.PresentAsync([readiness.Assessment], cancellationToken).ConfigureAwait(false))[0];
        return detail with
        {
            Blockers = readiness.Blockers,
            Assessment = assessment,
            Risk = SupplierRiskEvaluator.ToDto(readiness.Risk, supplier.CompanyName),
        };
    }

    private async Task<SupplierPortalOnboardingDto> HandleCoreAsync(InviteSupplierOnboardingCommand request, CancellationToken cancellationToken)
    {
        var supplier = await SupplierAsync(request.SupplierId, cancellationToken).ConfigureAwait(false);
        if (await onboardings.AnyAsync(o => o.SupplierId == supplier.Id, cancellationToken).ConfigureAwait(false))
        {
            throw SupplierPortalErrors.Invalid("onboarding_exists", "supplier_id", "This supplier already has an onboarding.");
        }

        var link = await accessLinks.IssueAsync(supplier, SupplierPortalVocabulary.LoginPurpose, subjectId: null, request.InvitationEmail, cancellationToken).ConfigureAwait(false);
        var onboarding = new SupplierPortalOnboarding
        {
            SupplierId = supplier.Id,
            Status = SupplierPortalVocabulary.Invited,
            Country = request.Country,
            InvitationEmail = link.SentTo,
            InvitedAt = context.Now,
            InvitedBy = context.UserId,
        };
        onboarding.AssignTenant(supplier.TenantId);
        await onboardings.AddAsync(onboarding, cancellationToken).ConfigureAwait(false);

        var normalized = SupplierPortalVocabulary.NormalizeEmail(link.SentTo);
        if (!await users.AnyAsync(u => u.SupplierId == supplier.Id && u.NormalizedEmail == normalized, cancellationToken).ConfigureAwait(false))
        {
            var owner = new SupplierPortalUser
            {
                SupplierId = supplier.Id,
                Name = supplier.CompanyName.Length > 150 ? supplier.CompanyName[..150] : supplier.CompanyName,
                Email = link.SentTo,
                NormalizedEmail = normalized,
                OrgRole = SupplierPortalVocabulary.OwnerRole,
                Status = SupplierPortalVocabulary.UserInvited,
                InvitedAt = context.Now,
            };
            owner.AssignTenant(supplier.TenantId);
            await users.AddAsync(owner, cancellationToken).ConfigureAwait(false);
        }

        if (string.Equals(supplier.QualificationStatus, SupplierQualificationStatuses.Prospect, StringComparison.Ordinal))
        {
            Qualify(supplier, SupplierQualificationStatuses.InQualification, reviewDate: null);
        }

        await activity.BuyerAsync(supplier.Id, "SUPPLIER_ONBOARDING_INVITED", "onboarding", onboarding.Id, cancellationToken).ConfigureAwait(false);
        _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.PresentAsync(onboarding, supplier, cancellationToken).ConfigureAwait(false);
    }

    private async Task<SupplierPortalOnboardingDto> HandleCoreAsync(MoveSupplierOnboardingCommand request, CancellationToken cancellationToken)
    {
        var onboarding = await OnboardingAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var supplier = await SupplierAsync(onboarding.SupplierId, cancellationToken).ConfigureAwait(false);

        if (string.Equals(request.Action, "portal-access", StringComparison.Ordinal))
        {
            _ = await accessLinks.IssueAsync(supplier, SupplierPortalVocabulary.LoginPurpose, subjectId: null, onboarding.InvitationEmail, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            await MoveAsync(onboarding, supplier, request, cancellationToken).ConfigureAwait(false);
        }

        await activity.BuyerAsync(supplier.Id, "SUPPLIER_ONBOARDING:" + request.Action, "onboarding", onboarding.Id, cancellationToken).ConfigureAwait(false);
        _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.PresentAsync(onboarding, supplier, cancellationToken).ConfigureAwait(false);
    }

    private async Task MoveAsync(SupplierPortalOnboarding onboarding, Supplier supplier, MoveSupplierOnboardingCommand request, CancellationToken cancellationToken)
    {
        var target = request.Action switch
        {
            "approve" => SupplierPortalVocabulary.Approved,
            "reject" => SupplierPortalVocabulary.Rejected,
            "block" => SupplierPortalVocabulary.Blocked,
            "request-documents" => SupplierPortalVocabulary.DocumentsRequired,
            "start-review" => SupplierPortalVocabulary.UnderReview,
            _ => string.Empty,
        };
        if (!SupplierPortalVocabulary.CanMove(onboarding.Status, target))
        {
            throw SupplierPortalErrors.Invalid("transition_not_allowed", "status", "This status change is not possible.");
        }

        if (SupplierPortalVocabulary.IsOneOf(target, SupplierPortalVocabulary.Approved, SupplierPortalVocabulary.Rejected, SupplierPortalVocabulary.Blocked))
        {
            await gate.RequireSupplierDecisionAsync(cancellationToken).ConfigureAwait(false);
        }

        if (string.Equals(target, SupplierPortalVocabulary.Approved, StringComparison.Ordinal))
        {
            var readiness = await approval.AssessAsync(onboarding, supplier, cancellationToken).ConfigureAwait(false);
            if (readiness.Blockers.Any(b => string.Equals(b.Code, SupplierApprovalGate.DocumentBlocker, StringComparison.Ordinal)))
            {
                throw SupplierPortalErrors.Invalid("documents_missing", "status", "Mandatory documents are missing.");
            }

            if (readiness.Blockers.Count > 0)
            {
                var codes = string.Join(", ", readiness.Blockers.Select(b => b.Detail is null ? b.Code : $"{b.Code} ({b.Detail})"));
                throw SupplierPortalErrors.Invalid("approval_blocked", "status", $"The supplier cannot be approved yet: {codes}.");
            }

            var status = string.Equals(readiness.Assessment?.Outcome, SupplierPortalVocabulary.Conditional, StringComparison.Ordinal)
                ? SupplierQualificationStatuses.Conditional
                : SupplierQualificationStatuses.Qualified;
            Qualify(supplier, status, DateOnly.FromDateTime(context.Now).AddYears(1));
            supplier.SetApprovedVendor(approved: true);
            onboarding.DecisionNotes = request.Notes;
        }
        else if (SupplierPortalVocabulary.IsOneOf(target, SupplierPortalVocabulary.Rejected, SupplierPortalVocabulary.Blocked))
        {
            Qualify(supplier, SupplierQualificationStatuses.Disqualified, reviewDate: null);
            supplier.SetApprovedVendor(approved: false);
        }
        else if (string.Equals(target, SupplierPortalVocabulary.UnderReview, StringComparison.Ordinal))
        {
            Qualify(supplier, SupplierQualificationStatuses.InQualification, reviewDate: null);
            onboarding.ReviewStartedAt = context.Now;
        }

        onboarding.Status = target;
        onboarding.StatusReason = request.Reason ?? (string.Equals(target, SupplierPortalVocabulary.DocumentsRequired, StringComparison.Ordinal) ? request.Notes : null);
        if (SupplierPortalVocabulary.IsOneOf(target, SupplierPortalVocabulary.Approved, SupplierPortalVocabulary.Rejected, SupplierPortalVocabulary.Blocked))
        {
            onboarding.DecidedAt = context.Now;
            onboarding.DecidedBy = context.UserId;
        }

        onboardings.Update(onboarding);
        if (string.Equals(target, SupplierPortalVocabulary.Blocked, StringComparison.Ordinal))
        {
            _ = await risk.EvaluateAsync(supplier, pending: null, cancellationToken).ConfigureAwait(false);
        }
    }

    private void Qualify(Supplier supplier, string status, DateOnly? reviewDate)
    {
        supplier.Qualify(status, reviewDate, DateOnly.FromDateTime(context.Now));
        suppliers.Update(supplier);
    }

    private async Task<SupplierPortalOnboarding> OnboardingAsync(Guid id, CancellationToken cancellationToken) =>
        await onboardings.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw SupplierPortalErrors.Missing("onboarding");

    private async Task<Supplier> SupplierAsync(Guid id, CancellationToken cancellationToken) =>
        await suppliers.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw SupplierPortalErrors.Missing("supplier");
}
