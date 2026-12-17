// <copyright file="SavePermitProfileCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Dossier;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.CrossBorder;

/// <summary>Handles <see cref="SavePermitProfileCommand"/>.</summary>
/// <param name="profiles">The profiles dependency.</param>
/// <param name="access">The access dependency.</param>
/// <param name="recorder">The recorder dependency.</param>
/// <param name="views">The views dependency.</param>
/// <param name="unitOfWork">The unitOfWork dependency.</param>
public sealed class SavePermitProfileCommandHandler(IRepository<WorkPermitProfile> profiles, DossierAccess access, DossierRecorder recorder, PermitProfileViews views, IUnitOfWork unitOfWork) : IRequestHandler<SavePermitProfileCommand, PermitProfileDto>
{
    /// <inheritdoc/>
    public Task<PermitProfileDto> Handle(SavePermitProfileCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(SavePermitProfileCommand request, WorkPermitProfile profile)
    {
        profile.PermitType = request.PermitType.Or(fallback: null) ?? profile.PermitType;
        profile.IssuingCanton = request.IssuingCanton.Or(profile.IssuingCanton);
        profile.IssueDate = request.IssueDate.Or(profile.IssueDate);
        profile.PermitExpiryDate = request.PermitExpiryDate.Or(profile.PermitExpiryDate);
        profile.RenewalSubmittedAt = request.RenewalSubmittedAt.Or(profile.RenewalSubmittedAt);
        profile.FirstCrossBorderEmploymentDate = request.FirstCrossBorderEmploymentDate.Or(profile.FirstCrossBorderEmploymentDate);
        profile.WeeklyReturnConfirmed = request.WeeklyReturnConfirmed.Or(fallback: null) ?? profile.WeeklyReturnConfirmed;
        profile.WeeklyReturnLastVerifiedAt = request.WeeklyReturnLastVerifiedAt.Or(profile.WeeklyReturnLastVerifiedAt);
        profile.RemoteWorkDaysCapPercent = request.RemoteWorkDaysCapPercent.Or(fallback: null) ?? profile.RemoteWorkDaysCapPercent;
        profile.AnnualWorkingDaysBaseline = request.AnnualWorkingDaysBaseline.Or(fallback: null) ?? profile.AnnualWorkingDaysBaseline;
        profile.RemoteWorkDaysUsedYtd = request.RemoteWorkDaysUsedYtd.Or(fallback: null) ?? profile.RemoteWorkDaysUsedYtd;
    }

    private async Task<PermitProfileDto> HandleCoreAsync(SavePermitProfileCommand request, CancellationToken cancellationToken)
    {
        var employee = await access.EmployeeAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false);
        var id = employee.Id;
        var found = await profiles.ListAsync(x => x.EmployeeId == id, cancellationToken).ConfigureAwait(false);
        var profile = found.Count == 0 ? new WorkPermitProfile { EmployeeId = id } : found[0];
        if (found.Count == 0 && request.PermitType.Or(fallback: null) is null)
        {
            throw new FieldRuleViolationException("hr_permit_type_required", "permit_type", "The permit type field is required.");
        }

        Apply(request, profile);
        if (request.PermitNumber.HasValue)
        {
            profile.PermitNumber = access.Protect(request.PermitNumber.Value);
        }

        profile.CrossBorderRegime = request.CrossBorderRegime.Or(fallback: null)
            ?? CrossBorderRules.Regime(profile.FirstCrossBorderEmploymentDate, employee.IsWithin20KmBorderZone);
        if (found.Count == 0)
        {
            await profiles.AddAsync(profile, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            profiles.Update(profile);
        }

        await recorder.AppendAsync("HR_PERMIT_PROFILE_SAVED", nameof(WorkPermitProfile), profile.Id, id, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await views.ViewAsync(employee, profile, cancellationToken).ConfigureAwait(false);
    }
}
