// <copyright file="RegisterVatInboundCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BondedWarehouses;
using FluentValidation;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Validates <see cref="RegisterVatInboundCommand"/>.
/// </summary>
public sealed class RegisterVatInboundCommandValidator : AbstractValidator<RegisterVatInboundCommand>
{
    private static readonly string[] Loads =
    [
        BondedWarehouseVocabulary.InboundFreeCirculation,
        BondedWarehouseVocabulary.InboundIntraEu,
        BondedWarehouseVocabulary.InternalTransfer,
    ];

    /// <summary>Initializes a new instance of the <see cref="RegisterVatInboundCommandValidator"/> class.</summary>
    public RegisterVatInboundCommandValidator()
    {
        _ = RuleFor(x => x.AuthorizationId).NotEmpty().OverridePropertyName("authorization_id");
        _ = RuleFor(x => x.MovementType).NotEmpty().Must(v => v is null || Loads.Contains(v, StringComparer.Ordinal))
            .WithMessage("The selected movement type is invalid.").OverridePropertyName("movement_type");
        _ = RuleFor(x => x.MovementDate).NotNull().OverridePropertyName("movement_date");
        _ = RuleFor(x => x.ProductId).NotEmpty().OverridePropertyName("product_id");
        _ = RuleFor(x => x.LotReference).MaximumLength(100).OverridePropertyName("lot_reference");
        _ = RuleFor(x => x.Quantity).NotNull().GreaterThan(0m).OverridePropertyName("quantity");
        _ = RuleFor(x => x.BaseGoodsValue).NotNull().GreaterThanOrEqualTo(0m).OverridePropertyName("base_goods_value");
        _ = RuleFor(x => x.Notes).MaximumLength(2000).OverridePropertyName("notes");
    }
}
