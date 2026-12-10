// <copyright file="CreateShippingCarrierCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ecommerce.Common;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Carriers;

/// <summary>
/// Validates <see cref="CreateShippingCarrierCommand"/> (the legacy "StoreShippingCarrierRequest").
/// </summary>
public sealed class CreateShippingCarrierCommandValidator : AbstractValidator<CreateShippingCarrierCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateShippingCarrierCommandValidator"/> class.
    /// </summary>
    /// <param name="carriers">The carriers.</param>
    /// <param name="tenants">The active tenant.</param>
    /// <param name="hosts">The check of the hosts the server may call.</param>
    public CreateShippingCarrierCommandValidator(IRepository<ShippingCarrier> carriers, ITenantProvider tenants, IOutboundHostChecker hosts)
    {
        ArgumentNullException.ThrowIfNull(carriers);
        ArgumentNullException.ThrowIfNull(tenants);
        ArgumentNullException.ThrowIfNull(hosts);
        this.Required(c => c.Code.Value, "code");
        this.MaxLength(c => c.Code.Value, "code", ShippingCarrier.CodeMaxLength);
        _ = RuleFor(c => c.Code.Value)
            .MustAsync(async (code, ct) => code is null || !await carriers.AnyAsync(x => x.Code == code && x.TenantId == tenants.TenantId, ct).ConfigureAwait(false))
            .WithMessage("The code has already been taken.")
            .OverridePropertyName("code");
        this.Required(c => c.Name.Value, "name");
        this.MaxLength(c => c.Name.Value, "name", ShippingCarrier.NameMaxLength);
        this.Required(c => c.Driver.Value, "driver");
        this.OneOf(c => c.Driver.Value, "driver", CarrierDrivers.Names);
        this.MaxLength(c => c.ContractNumber.Value, "contract_number", ShippingCarrier.ContractNumberMaxLength);
        this.MaxLength(c => c.TrackingUrlTemplate.Value, "tracking_url_template", ShippingCarrier.TrackingUrlMaxLength);
        _ = RuleFor(c => c)
            .CustomAsync(async (command, context, ct) =>
                await CarrierCredentialRules.CheckAsync(command.Driver.Value, command.Credentials.Value, hosts, (field, message) => context.AddFailure(field, message), ct).ConfigureAwait(false));
    }
}
