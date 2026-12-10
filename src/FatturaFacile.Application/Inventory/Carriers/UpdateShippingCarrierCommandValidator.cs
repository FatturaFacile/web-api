// <copyright file="UpdateShippingCarrierCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ecommerce.Common;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Carriers;

/// <summary>
/// Validates <see cref="UpdateShippingCarrierCommand"/> (the legacy "UpdateShippingCarrierRequest"): the credentials are checked
/// against the driver of the carrier.
/// </summary>
public sealed class UpdateShippingCarrierCommandValidator : AbstractValidator<UpdateShippingCarrierCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateShippingCarrierCommandValidator"/> class.
    /// </summary>
    /// <param name="carriers">The carriers.</param>
    /// <param name="hosts">The check of the hosts the server may call.</param>
    public UpdateShippingCarrierCommandValidator(IRepository<ShippingCarrier> carriers, IOutboundHostChecker hosts)
    {
        ArgumentNullException.ThrowIfNull(carriers);
        ArgumentNullException.ThrowIfNull(hosts);
        _ = When(c => c.Name.HasValue, () => this.Required(c => c.Name.Value, "name"));
        this.MaxLength(c => c.Name.Value, "name", ShippingCarrier.NameMaxLength);
        this.MaxLength(c => c.ContractNumber.Value, "contract_number", ShippingCarrier.ContractNumberMaxLength);
        this.MaxLength(c => c.TrackingUrlTemplate.Value, "tracking_url_template", ShippingCarrier.TrackingUrlMaxLength);
        _ = RuleFor(c => c)
            .CustomAsync(async (command, context, ct) =>
            {
                var carrier = await carriers.GetByIdAsync(command.Id, ct).ConfigureAwait(false);
                await CarrierCredentialRules.CheckAsync(carrier?.Driver, command.Credentials.Value, hosts, (field, message) => context.AddFailure(field, message), ct).ConfigureAwait(false);
            });
    }
}
