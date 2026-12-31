// <copyright file="UpdateProfileLocaleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Handles <see cref="UpdateProfileLocaleCommand"/>.</summary>
/// <param name="access">The caller.</param>
/// <param name="users">The accounts.</param>
public sealed class UpdateProfileLocaleCommandHandler(LocalizationAccess access, IUserLocaleWriter users) : IRequestHandler<UpdateProfileLocaleCommand, ProfileLocaleDto>
{
    /// <inheritdoc/>
    public Task<ProfileLocaleDto> Handle(UpdateProfileLocaleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProfileLocaleDto> HandleCoreAsync(UpdateProfileLocaleCommand request, CancellationToken cancellationToken)
    {
        await users.SetAsync(access.GetUserId(), request.Locale!, cancellationToken).ConfigureAwait(false);
        return new ProfileLocaleDto(request.Locale!);
    }
}
