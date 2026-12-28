// <copyright file="UpdateOaiStoreCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json.Nodes;
using FluentValidation;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Validates <see cref="UpdateOaiStoreCommand"/>.</summary>
public sealed class UpdateOaiStoreCommandValidator : AbstractValidator<UpdateOaiStoreCommand>
{
    private const int MaxRegisters = 50;

    /// <summary>Initializes a new instance of the <see cref="UpdateOaiStoreCommandValidator"/> class.</summary>
    public UpdateOaiStoreCommandValidator()
    {
        _ = RuleFor(c => c.StoreId).NotEmpty().MaximumLength(80).OverridePropertyName("store_id");
        _ = RuleFor(c => c.Body).Custom((body, context) =>
        {
            if (body["cash_registers"] is not JsonArray list || list.Count is 0 or > MaxRegisters || list.Any(i => i is not JsonObject))
            {
                context.AddFailure("cash_registers", "The cash_registers field must be a list of 1 to 50 objects.");
                return;
            }

            var rules = new OaiBodyRules((path, message) => context.AddFailure(path, message));
            foreach (var (register, index) in list.OfType<JsonObject>().Select((r, i) => (r, i)))
            {
                var path = "cash_registers." + index.ToString(CultureInfo.InvariantCulture);
                rules.Text(register, "label", path + ".label", 120, required: true);
                rules.Text(register, "cr_id", path + ".cr_id", 80, required: false);
            }
        });
    }
}
