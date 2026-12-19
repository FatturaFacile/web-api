// <copyright file="GetOffboardingChecklistQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Offboarding;

/// <summary>Handles <see cref="GetOffboardingChecklistQuery"/>.</summary>
/// <param name="checklists">The checklists.</param>
/// <param name="reader">The checklist reader.</param>
public sealed class GetOffboardingChecklistQueryHandler(IRepository<OnboardingChecklist> checklists, OffboardingChecklistReader reader)
    : IRequestHandler<GetOffboardingChecklistQuery, OffboardingChecklistDto>
{
    /// <inheritdoc/>
    public Task<OffboardingChecklistDto> Handle(GetOffboardingChecklistQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OffboardingChecklistDto> HandleCoreAsync(GetOffboardingChecklistQuery request, CancellationToken cancellationToken)
    {
        var checklist = await checklists.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return checklist is not null && string.Equals(checklist.Kind, OnboardingKinds.Offboarding, StringComparison.Ordinal)
            ? (await reader.ViewAsync([checklist], cancellationToken).ConfigureAwait(false))[0]
            : throw OffboardingErrors.ChecklistNotFound();
    }
}
