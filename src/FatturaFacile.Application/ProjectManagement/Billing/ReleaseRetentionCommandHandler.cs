// <copyright file="ReleaseRetentionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Costing;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>
/// Handles <see cref="ReleaseRetentionCommand"/>. The release rule of the contract must be met: "on acceptance" needs the acceptance
/// confirmed, "on warranty expiry" a release date on or after the end of the warranty, "on milestone" a completed milestone of the
/// project. A release settles the amount withheld at payment, not a new sale, so it records a settled billing event and no invoice.
/// </summary>
/// <param name="projects">The projects.</param>
/// <param name="access">The management rights.</param>
/// <param name="book">The billing contracts.</param>
/// <param name="milestones">The milestones.</param>
/// <param name="events">The billing events.</param>
/// <param name="retention">The retention ledger.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="journal">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class ReleaseRetentionCommandHandler(
    ProjectBook projects,
    PrjAccess access,
    BillingBook book,
    IRepository<PrjMilestone> milestones,
    IRepository<PrjBillingEvent> events,
    IRepository<PrjRetentionLedgerEntry> retention,
    ITenantCalendar calendar,
    PrjJournal journal,
    IUnitOfWork unitOfWork) : IRequestHandler<ReleaseRetentionCommand, RetentionEntryDto>
{
    /// <inheritdoc/>
    public Task<RetentionEntryDto> Handle(ReleaseRetentionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RetentionEntryDto> HandleCoreAsync(ReleaseRetentionCommand request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        var contract = await book.RequireAsync(project.Id, cancellationToken).ConfigureAwait(false);
        var date = request.ReleaseDate.Value ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var milestoneId = request.MilestoneId.Value;
        if (milestoneId is { } named && !await milestones.AnyAsync(m => m.Id == named && m.ProjectId == project.Id, cancellationToken).ConfigureAwait(false))
        {
            throw BillingErrors.ReleaseMilestoneInvalid();
        }

        await EnsureRuleMetAsync(project, contract, date, request.AcceptanceConfirmed.Value == true, milestoneId, cancellationToken).ConfigureAwait(false);
        var held = (await book.BalanceAsync(contract, cancellationToken).ConfigureAwait(false)).Balance;
        var release = request.Amount.Value is { } sent ? CostFigures.Amount(sent) : held;
        if (release <= 0m || release > held)
        {
            throw BillingErrors.RetentionAmountInvalid(held);
        }

        var billing = new PrjBillingEvent
        {
            ProjectId = project.Id,
            EventType = PrjBillingVocabulary.EventRetentionRelease,
            SourceReferenceId = contract.Id,
            BillingAmount = release,
            Status = PrjBillingVocabulary.EventSettled,
        };
        billing.AssignCompany(project.CompanyId);
        await events.AddAsync(billing, cancellationToken).ConfigureAwait(false);
        var entry = new PrjRetentionLedgerEntry
        {
            ProjectId = project.Id,
            BillingContractId = contract.Id,
            EntryType = PrjBillingVocabulary.RetentionReleased,
            Amount = release,
            EntryDate = date,
            Reason = request.Reason.Value ?? contract.RetentionReleaseRule,
            BillingEventId = billing.Id,
        };
        entry.AssignCompany(project.CompanyId);
        await retention.AddAsync(entry, cancellationToken).ConfigureAwait(false);
        var remaining = CostFigures.Amount(held - release);
        await journal.RecordAsync(
            project,
            "retention_released",
            $"Retention released {release.ToString("0.00", CultureInfo.InvariantCulture)}, {remaining.ToString("0.00", CultureInfo.InvariantCulture)} still held",
            before: null,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["released"] = release, ["remaining"] = remaining },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return RetentionEntryDto.From(entry);
    }

    private async Task EnsureRuleMetAsync(PrjProject project, PrjBillingContract contract, DateOnly date, bool acceptance, Guid? milestoneId, CancellationToken cancellationToken)
    {
        var rule = contract.RetentionReleaseRule;
        if (string.Equals(rule, PrjBillingVocabulary.ReleaseOnAcceptance, StringComparison.Ordinal) && !acceptance)
        {
            throw BillingErrors.AcceptanceRequired();
        }

        if (string.Equals(rule, PrjBillingVocabulary.ReleaseOnWarrantyExpiry, StringComparison.Ordinal) && (contract.RetentionReleaseDate is null || date < contract.RetentionReleaseDate))
        {
            throw BillingErrors.WarrantyNotExpired(contract.RetentionReleaseDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? "-");
        }

        if (string.Equals(rule, PrjBillingVocabulary.ReleaseOnMilestone, StringComparison.Ordinal))
        {
            var done = milestoneId is { } id && await milestones.AnyAsync(m => m.Id == id && m.ProjectId == project.Id && m.IsCompleted, cancellationToken).ConfigureAwait(false);
            if (!done)
            {
                throw BillingErrors.RetentionMilestoneNotCompleted();
            }
        }
    }
}
