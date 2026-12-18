// <copyright file="UpdateRpProfileCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResourceCapacity;
using MediatR;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Handles <see cref="UpdateRpProfileCommand"/>.</summary>
/// <param name="profiles">The profiles.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="views">The views.</param>
public sealed class UpdateRpProfileCommandHandler(
    IRepository<RpEmployeeSkillProfile> profiles,
    IUnitOfWork unitOfWork,
    RpProfileViews views) : IRequestHandler<UpdateRpProfileCommand, RpProfileDto>
{
    /// <inheritdoc/>
    public Task<RpProfileDto> Handle(UpdateRpProfileCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RpProfileDto> HandleCoreAsync(UpdateRpProfileCommand request, CancellationToken cancellationToken)
    {
        var profile = await profiles.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw RpErrors.ProfileNotFound();
        profile.ProficiencyLevel = request.ProficiencyLevel.Or(fallback: null)!.Value;
        profile.ValidUntilDate = request.ValidUntilDate.Or(fallback: null);
        profiles.Update(profile);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await views.BuildAsync([profile], cancellationToken).ConfigureAwait(false))[0];
    }
}
