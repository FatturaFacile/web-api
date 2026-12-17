// <copyright file="PermitProfileViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.HumanResources.Dossier;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.CrossBorder;

/// <summary>Builds the view of a permit profile.</summary>
/// <param name="access">The dossier access.</param>
/// <param name="mapper">The mapper.</param>
public sealed class PermitProfileViews(DossierAccess access, IMapper mapper)
{
    /// <summary>Builds the view, masking the permit number without access to personal data.</summary>
    /// <param name="employee">The employee.</param>
    /// <param name="profile">The profile.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public Task<PermitProfileDto> ViewAsync(Employee employee, WorkPermitProfile profile, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(employee);
        ArgumentNullException.ThrowIfNull(profile);
        return ViewCoreAsync(employee, profile, cancellationToken);
    }

    private async Task<PermitProfileDto> ViewCoreAsync(Employee employee, WorkPermitProfile profile, CancellationToken cancellationToken)
    {
        var viewer = await access.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var personal = DossierViewerExtensions.ShowsPersonalData(viewer.LevelFor(employee));
        string? number = null;
        if (profile.PermitNumber is not null)
        {
            number = personal ? access.Reveal(profile.PermitNumber) : DossierAccess.Mask;
        }

        return mapper.Map<PermitProfileDto>(profile) with
        {
            PermitNumber = number,
            TeleworkPercentageYtd = TeleworkRules.Percentage(profile),
            TeleworkAlertLevel = TeleworkRules.AlertLevel(profile),
        };
    }
}
