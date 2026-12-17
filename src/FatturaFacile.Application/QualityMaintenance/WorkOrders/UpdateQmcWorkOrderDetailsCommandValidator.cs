// <copyright file="UpdateQmcWorkOrderDetailsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.QualityMaintenance.WorkOrders;

/// <summary>Validates <see cref="UpdateQmcWorkOrderDetailsCommand"/>.</summary>
public sealed class UpdateQmcWorkOrderDetailsCommandValidator : AbstractValidator<UpdateQmcWorkOrderDetailsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateQmcWorkOrderDetailsCommandValidator"/> class.</summary>
    /// <param name="validation">The shared rules.</param>
    public UpdateQmcWorkOrderDetailsCommandValidator(QmcWorkOrderValidation validation)
    {
        this.Check((command, failures) =>
        {
            QmcWorkOrderValidation.Check(failures, command);
            Prohibit(failures, "asset_id", command.AssetId.HasValue);
            Prohibit(failures, "kind", command.Kind.HasValue);
            Prohibit(failures, "plan_id", command.PlanId.HasValue);
            Prohibit(failures, "draft", command.Draft.HasValue);
            Prohibit(failures, "tasks", command.Tasks.HasValue);
        });
        this.CheckLookups((command, failures, cancellationToken) => validation.CheckReferencesAsync(failures, command, cancellationToken));
    }

    private static void Prohibit(ICollection<ValidationFailure> failures, string field, bool sent)
    {
        if (sent)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field is prohibited.");
        }
    }
}
