// <copyright file="ListInventoryLandedCostsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Inventory;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.LandedCosts;

/// <summary>
/// Validates <see cref="ListInventoryLandedCostsQuery"/>.
/// </summary>
public sealed class ListInventoryLandedCostsQueryValidator : AbstractValidator<ListInventoryLandedCostsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListInventoryLandedCostsQueryValidator"/> class.
    /// </summary>
    public ListInventoryLandedCostsQueryValidator()
    {
        this.Check((query, failures) =>
        {
            if (!string.IsNullOrEmpty(query.Status) && !InventoryLandedCostStatuses.Statuses.Contains(query.Status, StringComparer.Ordinal))
            {
                ContractRules.Add(failures, "status", "The selected status is invalid.");
            }

            if (!string.IsNullOrEmpty(query.ReceiptId) && !Guid.TryParse(query.ReceiptId, out _))
            {
                ContractRules.Add(failures, "receipt_id", "The receipt id field must be a valid UUID.");
            }

            if (!string.IsNullOrEmpty(query.From) && !DateOnly.TryParseExact(query.From, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            {
                ContractRules.Add(failures, "from", "The from field must be a valid date.");
            }

            if (!string.IsNullOrEmpty(query.To) && !DateOnly.TryParseExact(query.To, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            {
                ContractRules.Add(failures, "to", "The to field must be a valid date.");
            }
        });
    }
}
