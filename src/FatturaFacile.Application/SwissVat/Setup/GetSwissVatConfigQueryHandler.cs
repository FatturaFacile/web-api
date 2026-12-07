// <copyright file="GetSwissVatConfigQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.SwissVat.Setup;

/// <summary>
/// Handles <see cref="GetSwissVatConfigQuery"/>.
/// </summary>
/// <param name="provider">The configuration provider.</param>
/// <param name="tenants">The tenant of the request.</param>
public sealed class GetSwissVatConfigQueryHandler(SwissVatConfigProvider provider, ITenantProvider tenants)
    : IRequestHandler<GetSwissVatConfigQuery, SwissVatSettingsDto>
{
    /// <inheritdoc/>
    public Task<SwissVatSettingsDto> Handle(GetSwissVatConfigQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<SwissVatSettingsDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var config = await provider.FindAsync(cancellationToken).ConfigureAwait(false);
        return config is null ? SwissVatSettingsDto.Default(tenants.TenantId) : SwissVatSettingsDto.From(config);
    }
}
