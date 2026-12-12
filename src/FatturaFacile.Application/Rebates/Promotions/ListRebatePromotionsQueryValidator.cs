// <copyright file="ListRebatePromotionsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Rebates;
using FluentValidation;

namespace FatturaFacile.Application.Rebates.Promotions;

/// <summary>
/// Validates <see cref="ListRebatePromotionsQuery"/> (the inline rules of the Laravel "PromotionController::index").
/// </summary>
public sealed class ListRebatePromotionsQueryValidator : AbstractValidator<ListRebatePromotionsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListRebatePromotionsQueryValidator"/> class.
    /// </summary>
    public ListRebatePromotionsQueryValidator()
    {
        this.Check((query, failures) =>
        {
            if (!string.IsNullOrEmpty(query.State) && !RebatePromotionStates.All.Contains(query.State, StringComparer.Ordinal))
            {
                ContractRules.Add(failures, "state", "The selected state is invalid.");
            }

            if (!string.IsNullOrEmpty(query.On) && !DateOnly.TryParseExact(query.On, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            {
                ContractRules.Add(failures, "on", "The on field must match the format Y-m-d.");
            }

            if (!string.IsNullOrEmpty(query.ProductId) && !Guid.TryParse(query.ProductId, out _))
            {
                ContractRules.Add(failures, "product_id", "The product id field must be a valid UUID.");
            }

            if (!string.IsNullOrEmpty(query.ContactId) && !Guid.TryParse(query.ContactId, out _))
            {
                ContractRules.Add(failures, "contact_id", "The contact id field must be a valid UUID.");
            }
        });
    }
}
