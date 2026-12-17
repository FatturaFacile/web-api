// <copyright file="CreateQmcWorkOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.QualityMaintenance.WorkOrders;

/// <summary>Validates <see cref="CreateQmcWorkOrderCommand"/>.</summary>
public sealed class CreateQmcWorkOrderCommandValidator : AbstractValidator<CreateQmcWorkOrderCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateQmcWorkOrderCommandValidator"/> class.</summary>
    /// <param name="validation">The shared rules.</param>
    public CreateQmcWorkOrderCommandValidator(QmcWorkOrderValidation validation)
    {
        this.Check((command, failures) =>
        {
            QmcWorkOrderValidation.Check(failures, command);
            _ = ContractRules.Filled(failures, "asset_id", command.AssetId, Presence.Required);
            ContractRules.OneOf(failures, "kind", command.Kind, Presence.Required, QmcWorkOrderKinds.All);
        });
        this.CheckLookups((command, failures, cancellationToken) => validation.CheckReferencesAsync(failures, command, cancellationToken));
    }
}
