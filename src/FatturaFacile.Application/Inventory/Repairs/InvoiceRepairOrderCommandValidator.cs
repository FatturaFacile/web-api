// <copyright file="InvoiceRepairOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Repairs;

/// <summary>
/// Validates <see cref="InvoiceRepairOrderCommand"/>.
/// </summary>
public sealed class InvoiceRepairOrderCommandValidator : AbstractValidator<InvoiceRepairOrderCommand>
{
    /// <summary>
    /// The length of an ISO 4217 currency code.
    /// </summary>
    public const int CurrencyLength = 3;

    private readonly IRepository<RepairOrderLine> _lines;

    /// <summary>
    /// Initializes a new instance of the <see cref="InvoiceRepairOrderCommandValidator"/> class.
    /// </summary>
    /// <param name="lines">The spare parts of the repairs.</param>
    public InvoiceRepairOrderCommandValidator(IRepository<RepairOrderLine> lines)
    {
        _lines = lines;
        this.Required(c => c.TaxRate.Value, "tax_rate");
        this.Between(c => c.TaxRate.Value, "tax_rate", 0m, 100m);
        _ = RuleFor(c => c.Currency.Value)
            .Must(currency => currency is null || currency.Length == CurrencyLength)
            .WithMessage("The currency field must be 3 characters.")
            .OverridePropertyName("currency");
        _ = RuleFor(c => c).CustomAsync(ValidatePartsAsync);
    }

    private static string Missing(string path) => $"The {InventoryRules.Label(path)} field is required.";

    private static string Range(string path, string bound) => $"The {InventoryRules.Label(path)} field must be {bound}.";

    private async Task ValidatePartsAsync(InvoiceRepairOrderCommand command, ValidationContext<InvoiceRepairOrderCommand> context, CancellationToken cancellationToken)
    {
        if (command.Parts.Value is not { } parts)
        {
            return;
        }

        var repairId = command.Id;
        var known = (await _lines.ListAsync(l => l.RepairOrderId == repairId, cancellationToken).ConfigureAwait(false)).Select(l => l.Id).ToHashSet();
        for (var index = 0; index < parts.Count; index++)
        {
            var part = parts[index];
            var prefix = "parts." + index.ToString(CultureInfo.InvariantCulture) + ".";
            if (part.LineId.Value is not { } lineId)
            {
                context.AddFailure(prefix + "line_id", Missing(prefix + "line_id"));
            }
            else if (!known.Contains(lineId))
            {
                context.AddFailure(prefix + "line_id", $"The selected {InventoryRules.Label(prefix + "line_id")} is invalid.");
            }

            if (part.UnitPrice.Value is < 0m)
            {
                context.AddFailure(prefix + "unit_price", Range(prefix + "unit_price", "at least 0"));
            }

            if (part.TaxRate.Value is < 0m or > 100m)
            {
                context.AddFailure(prefix + "tax_rate", Range(prefix + "tax_rate", "between 0 and 100"));
            }
        }
    }
}
