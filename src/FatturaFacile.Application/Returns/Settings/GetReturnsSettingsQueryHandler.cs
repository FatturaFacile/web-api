// <copyright file="GetReturnsSettingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Returns.Settings;

/// <summary>
/// Handles <see cref="GetReturnsSettingsQuery"/> (Laravel "SettingsController::show").
/// </summary>
/// <param name="reader">The settings reader.</param>
public sealed class GetReturnsSettingsQueryHandler(ReturnsSettingsReader reader) : IRequestHandler<GetReturnsSettingsQuery, ReturnsSettingsDto>
{
    /// <inheritdoc/>
    public Task<ReturnsSettingsDto> Handle(GetReturnsSettingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return reader.PayloadAsync(cancellationToken);
    }
}
