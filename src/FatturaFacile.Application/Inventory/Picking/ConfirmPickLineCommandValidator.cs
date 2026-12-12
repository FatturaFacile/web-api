// <copyright file="ConfirmPickLineCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Picking;

/// <summary>
/// Validates <see cref="ConfirmPickLineCommand"/>.
/// </summary>
public sealed class ConfirmPickLineCommandValidator : AbstractValidator<ConfirmPickLineCommand>
{
    private const int MinJustificationLength = 5;

    private const int MaxJustificationLength = 2000;

    private const int MaxPasswordLength = 255;

    /// <summary>
    /// Initializes a new instance of the <see cref="ConfirmPickLineCommandValidator"/> class.
    /// </summary>
    /// <param name="bins">The bins.</param>
    public ConfirmPickLineCommandValidator(IRepository<WarehouseBin> bins)
    {
        this.Required(c => c.Quantity.Value, "quantity");
        this.Between(c => c.Quantity.Value, "quantity", 0m, max: null);
        this.Exists(c => c.DestinationBinId.Value, "destination_bin_id", bins);
        this.OneOf(c => c.SalesChannel.Value, "sales_channel", CustomerShelfLifeRule.SalesChannels);
        _ = When(c => c.Override is not null, () =>
        {
            this.Required(c => c.Override!.ReasonCode.Value, "override.reason_code");
            this.OneOf(c => c.Override!.ReasonCode.Value, "override.reason_code", AllocationOverrideLog.ReasonCodes);
            this.Required(c => c.Override!.JustificationNotes.Value, "override.justification_notes");
            this.MinLength(c => c.Override!.JustificationNotes.Value, "override.justification_notes", MinJustificationLength);
            this.MaxLength(c => c.Override!.JustificationNotes.Value, "override.justification_notes", MaxJustificationLength);
            this.MaxLength(c => c.Override!.AuthorizerPassword.Value, "override.authorizer_password", MaxPasswordLength);
            _ = RuleFor(c => c.Override!.AuthorizerPassword.Value)
                .NotNull()
                .When(c => c.Override!.AuthorizerId.Value is not null)
                .WithMessage("The override.authorizer password field is required when override.authorizer id is present.")
                .OverridePropertyName("override.authorizer_password");
        });
    }
}
