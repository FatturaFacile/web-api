// <copyright file="ReviewChangeRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.HumanResources.Dossier;
using FatturaFacile.Application.HumanResources.Payslips;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;
using MediatR;

namespace FatturaFacile.Application.HumanResources.ChangeRequests;

/// <summary>Handles <see cref="ReviewChangeRequestCommand"/>.</summary>
/// <param name="requests">The change requests.</param>
/// <param name="employees">The employees.</param>
/// <param name="views">The views.</param>
/// <param name="guard">The sensitive access guard.</param>
/// <param name="access">The dossier access.</param>
/// <param name="writer">The dossier writer.</param>
/// <param name="recorder">The dossier recorder.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReviewChangeRequestCommandHandler(
    IRepository<ProfileChangeRequest> requests,
    IRepository<Employee> employees,
    ChangeRequestViews views,
    PayslipAccess guard,
    DossierAccess access,
    DossierWriter writer,
    DossierRecorder recorder,
    ICurrentUserService currentUser,
    TimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<ReviewChangeRequestCommand, ProfileChangeRequestDto>
{
    /// <inheritdoc/>
    public Task<ProfileChangeRequestDto> Handle(ReviewChangeRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProfileChangeRequestDto> HandleCoreAsync(ReviewChangeRequestCommand request, CancellationToken cancellationToken)
    {
        await guard.RequireSensitiveAsync(cancellationToken).ConfigureAwait(false);
        var change = await requests.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw HrErrors.ChangeRequestNotFound();
        if (!string.Equals(change.Status, ProfileChangeStatuses.Pending, StringComparison.Ordinal))
        {
            throw HrErrors.ChangeRequestAlreadyReviewed();
        }

        var employee = await access.EmployeeAsync(change.EmployeeId, cancellationToken).ConfigureAwait(false);
        change.Status = request.Status.Value!;
        change.ReviewedByUserId = currentUser.UserId;
        change.ReviewedAt = clock.GetUtcNow().UtcDateTime;
        if (string.Equals(change.Status, ProfileChangeStatuses.Approved, StringComparison.Ordinal))
        {
            await ApplyAsync(change, employee, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            change.RejectionReason = request.RejectionReason.Or(fallback: null);
            await recorder.AppendAsync("HR_PROFILE_CHANGE_REJECTED", nameof(ProfileChangeRequest), change.Id, employee.Id, cancellationToken).ConfigureAwait(false);
        }

        requests.Update(change);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return views.View(change, employee.FullName);
    }

    private async Task ApplyAsync(ProfileChangeRequest change, Employee employee, CancellationToken cancellationToken)
    {
        var failures = new List<ValidationFailure>();
        var proposed = ProfilePayload.Read(views.Reveal(change), failures);
        if (failures.Count > 0)
        {
            throw new ValidationException(failures);
        }

        var previous = access.Snapshot(employee);
        await writer.ApplyAsync(employee, proposed, cancellationToken).ConfigureAwait(false);
        employees.Update(employee);
        var entry = new DossierHistoryEntry
        {
            EmployeeId = employee.Id,
            ChangeType = "regime_change",
            EffectiveDate = access.Today,
            PreviousSnapshot = previous,
            NewSnapshot = access.Snapshot(employee),
            Reason = "Employee change request",
        };
        await recorder.RecordAsync(entry, "HR_PROFILE_CHANGE_APPROVED", cancellationToken).ConfigureAwait(false);
    }
}
