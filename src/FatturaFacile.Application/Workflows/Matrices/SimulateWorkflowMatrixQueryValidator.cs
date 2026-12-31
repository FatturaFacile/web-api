// <copyright file="SimulateWorkflowMatrixQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Workflows.Matrices;

/// <summary>Rules of a simulation.</summary>
public sealed class SimulateWorkflowMatrixQueryValidator : AbstractValidator<SimulateWorkflowMatrixQuery>
{
    /// <summary>Initializes a new instance of the <see cref="SimulateWorkflowMatrixQueryValidator"/> class.</summary>
    public SimulateWorkflowMatrixQueryValidator()
    {
        this.Check((query, failures) =>
        {
            ContractRules.Text(failures, "subject_type", query.SubjectType, Presence.Required, 255);
            if (query.Attributes.Value is not { ValueKind: JsonValueKind.Object } attributes)
            {
                ContractRules.Add(failures, "attributes", "The attributes field is required.");
                return;
            }

            Numeric(failures, attributes, "amount");
            Numeric(failures, attributes, "amount_functional");
            if (attributes.TryGetProperty("currency", out var currency)
                && currency.ValueKind != JsonValueKind.Null
                && (currency.ValueKind != JsonValueKind.String || currency.GetString()!.Length != 3))
            {
                ContractRules.Add(failures, "attributes.currency", "The attributes.currency field must be 3 letters.");
            }
        });
    }

    private static void Numeric(ICollection<ValidationFailure> failures, JsonElement attributes, string name)
    {
        if (!attributes.TryGetProperty(name, out var value) || value.ValueKind is JsonValueKind.Null or JsonValueKind.Number)
        {
            return;
        }

        if (value.ValueKind != JsonValueKind.String || !decimal.TryParse(value.GetString(), NumberStyles.Float, CultureInfo.InvariantCulture, out _))
        {
            ContractRules.Add(failures, "attributes." + name, $"The attributes.{ContractRules.Label(name)} field must be a number.");
        }
    }
}
