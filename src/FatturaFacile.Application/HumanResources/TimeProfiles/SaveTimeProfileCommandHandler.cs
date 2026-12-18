// <copyright file="SaveTimeProfileCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.HumanResources.TimeReports;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.TimeTracking;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeProfiles;

/// <summary>
/// Handles <see cref="SaveTimeProfileCommand"/>: only the owners and administrators change a profile, and every change goes
/// to the tamper-evident history with the values before and after.
/// </summary>
/// <param name="actors">The actors.</param>
/// <param name="profiles">The recording profiles.</param>
/// <param name="employees">The employees.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="tenant">The tenant.</param>
/// <param name="history">The history.</param>
/// <param name="protector">The protector of the salary.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveTimeProfileCommandHandler(
    TimeActors actors,
    IRepository<TimeProfile> profiles,
    IRepository<Employee> employees,
    IRepository<TenantMembership> memberships,
    ITenantProvider tenant,
    TimeHistory history,
    ISecretProtector protector,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveTimeProfileCommand, TimeProfileDto>
{
    private const string EntityType = "TimeRecordingProfile";

    private const string Individual = "individual";

    private const int IndividualAgreementEmployeeLimit = 50;

    /// <inheritdoc/>
    public Task<TimeProfileDto> Handle(SaveTimeProfileCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string? Upper(Optional<string?> value) => value.Or(fallback: null)?.Trim().ToUpperInvariant();

    private static void Set<T>(Optional<T> value, Action<T> assign)
    {
        if (value.HasValue)
        {
            assign(value.Value);
        }
    }

    private async Task<TimeProfileDto> HandleCoreAsync(SaveTimeProfileCommand request, CancellationToken cancellationToken)
    {
        await actors.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        await actors.EnsureMemberAsync(request.UserId, cancellationToken).ConfigureAwait(false);
        await EnsureAgreementBasisAllowedAsync(request, cancellationToken).ConfigureAwait(false);
        var profile = (await profiles.ListAsync(x => x.UserId == request.UserId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var created = profile is null;
        var before = profile is null ? null : TimeProfileViews.AuditValues(profile);
        profile ??= new TimeProfile { UserId = request.UserId };
        Apply(profile, request);
        if (created)
        {
            await profiles.AddAsync(profile, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            profiles.Update(profile);
        }

        await history.AppendAsync(
            new TimeAuditDraft(request.UserId, EntityType, profile.Id, created ? TimeAuditRecord.Created : TimeAuditRecord.Modified, before, TimeProfileViews.AuditValues(profile), request.Reason.Or(fallback: null)),
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return TimeProfileViews.View(request.UserId, profile);
    }

    private async Task EnsureAgreementBasisAllowedAsync(SaveTimeProfileCommand request, CancellationToken cancellationToken)
    {
        if (!string.Equals(request.Mode.Or(fallback: null), TimeRecordingMode.Simplified, StringComparison.Ordinal)
            || !string.Equals(request.AgreementBasis.Or(fallback: null), Individual, StringComparison.Ordinal))
        {
            return;
        }

        var company = tenant.TenantId;
        var working = await employees.CountAsync(x => x.TerminationDate == null, cancellationToken).ConfigureAwait(false);
        var members = await memberships.CountAsync(x => x.TenantId == company, cancellationToken).ConfigureAwait(false);
        if (Math.Max(working, members) >= IndividualAgreementEmployeeLimit)
        {
            throw TimeReportErrors.AgreementBasisNotAllowed();
        }
    }

    private void Apply(TimeProfile profile, SaveTimeProfileCommand request)
    {
        Set(request.Mode, value => profile.Mode = value!);
        if (request.Jurisdiction.HasValue)
        {
            profile.Jurisdiction = Upper(request.Jurisdiction);
        }

        Set(request.AgreementDate, value => profile.AgreementDate = value);
        Set(request.AgreementValidFrom, value => profile.AgreementValidFrom = value);
        Set(request.AgreementValidTo, value => profile.AgreementValidTo = value);
        Set(request.AgreementBasis, value => profile.AgreementBasis = value);
        Set(request.AutonomyPercent, value => profile.AutonomyPercent = value);
        Set(request.CollectiveAgreementReference, value => profile.CollectiveAgreementReference = value);
        if (request.AnnualGrossSalary.HasValue)
        {
            profile.AnnualGrossSalaryProtected = request.AnnualGrossSalary.Value is { } salary
                ? protector.Protect(salary.ToString("0.00", CultureInfo.InvariantCulture))
                : null;
        }

        Set(request.LegalMaxWeeklyHours, value => profile.LegalMaxWeeklyHours = value!.Value);
        Set(request.WeeklyHours, value => profile.WeeklyHours = value!.Value);
        Set(request.WorkDaysPerWeek, value => profile.WorkDaysPerWeek = value!.Value);
        Set(request.HireDate, value => profile.HireDate = value);
        Set(request.TerminationDate, value => profile.TerminationDate = value);
        if (request.Canton.HasValue)
        {
            profile.Canton = Upper(request.Canton);
        }
    }
}
