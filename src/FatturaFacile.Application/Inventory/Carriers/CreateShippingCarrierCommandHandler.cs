// <copyright file="CreateShippingCarrierCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Carriers;

/// <summary>
/// Handles <see cref="CreateShippingCarrierCommand"/>: the credentials are stored protected, as sent.
/// </summary>
/// <param name="carriers">The carriers.</param>
/// <param name="vault">The credential vault.</param>
/// <param name="tenants">The active tenant.</param>
public sealed class CreateShippingCarrierCommandHandler(IRepository<ShippingCarrier> carriers, CarrierCredentialVault vault, ITenantProvider tenants)
    : IRequestHandler<CreateShippingCarrierCommand, ShippingCarrierDto>
{
    /// <inheritdoc/>
    public Task<ShippingCarrierDto> Handle(CreateShippingCarrierCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ShippingCarrierDto> HandleCoreAsync(CreateShippingCarrierCommand request, CancellationToken cancellationToken)
    {
        var carrier = new ShippingCarrier(request.Code.Value!, request.Name.Value!, request.Driver.Value!);
        carrier.AssignTenant(tenants.TenantId);
        carrier.Describe(request.Name.Value!, request.ContractNumber.Value, request.TrackingUrlTemplate.Value, request.IsActive.Value ?? true);
        var credentials = CarrierCredentialVault.From(request.Credentials.Value);
        carrier.SetCredentials(request.Credentials.Value is null ? null : vault.Seal(credentials));
        await carriers.AddAsync(carrier, cancellationToken).ConfigureAwait(false);
        return ShippingCarrierDto.From(carrier, credentials);
    }
}
