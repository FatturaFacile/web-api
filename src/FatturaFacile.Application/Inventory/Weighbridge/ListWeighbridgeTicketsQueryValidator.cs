// <copyright file="ListWeighbridgeTicketsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Inventory;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Weighbridge;

/// <summary>
/// Validates <see cref="ListWeighbridgeTicketsQuery"/>.
/// </summary>
public sealed class ListWeighbridgeTicketsQueryValidator : AbstractValidator<ListWeighbridgeTicketsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListWeighbridgeTicketsQueryValidator"/> class.
    /// </summary>
    public ListWeighbridgeTicketsQueryValidator()
    {
        this.Check((query, failures) =>
        {
            if (!string.IsNullOrEmpty(query.Status) && !WeighbridgeTicket.Statuses.Contains(query.Status, StringComparer.Ordinal))
            {
                ContractRules.Add(failures, "status", "The selected status is invalid.");
            }
        });
    }
}
