// <copyright file="UpdateShippingCarrierCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Carriers;

/// <summary>
/// Handles <see cref="UpdateShippingCarrierCommand"/>: a carrier shared by every tenant is read-only.
/// </summary>
/// <param name="carriers">The carriers.</param>
/// <param name="vault">The credential vault.</param>
public sealed class UpdateShippingCarrierCommandHandler(IRepository<ShippingCarrier> carriers, CarrierCredentialVault vault)
    : IRequestHandler<UpdateShippingCarrierCommand, ShippingCarrierDto>
{
    /// <inheritdoc/>
    public Task<ShippingCarrierDto> Handle(UpdateShippingCarrierCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ShippingCarrierDto> HandleCoreAsync(UpdateShippingCarrierCommand request, CancellationToken cancellationToken)
    {
        var carrier = await carriers.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(ShippingCarrier), request.Id);
        if (carrier.TenantId is null)
        {
            throw InventoryErrors.SharedCarrier();
        }

        carrier.Describe(
            request.Name.HasValue ? request.Name.Value! : carrier.Name,
            request.ContractNumber.HasValue ? request.ContractNumber.Value : carrier.ContractNumber,
            request.TrackingUrlTemplate.HasValue ? request.TrackingUrlTemplate.Value : carrier.TrackingUrlTemplate,
            request.IsActive.Value ?? carrier.IsActive);
        var credentials = vault.Open(carrier.CredentialsProtected);
        if (request.Credentials.HasValue)
        {
            credentials = CarrierCredentialVault.Merge(credentials, CarrierCredentialVault.From(request.Credentials.Value));
            carrier.SetCredentials(vault.Seal(credentials));
        }

        carriers.Update(carrier);
        return ShippingCarrierDto.From(carrier, credentials);
    }
}
