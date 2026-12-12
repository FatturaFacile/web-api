// <copyright file="GetLatestWeighbridgeReadingQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Inventory;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Weighbridge;

/// <summary>
/// Validates <see cref="GetLatestWeighbridgeReadingQuery"/>.
/// </summary>
public sealed class GetLatestWeighbridgeReadingQueryValidator : AbstractValidator<GetLatestWeighbridgeReadingQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetLatestWeighbridgeReadingQueryValidator"/> class.
    /// </summary>
    public GetLatestWeighbridgeReadingQueryValidator()
    {
        this.Check((query, failures) =>
        {
            if (string.IsNullOrEmpty(query.DeviceCode))
            {
                ContractRules.Add(failures, "device_code", "The device code field is required.");
            }
            else if (query.DeviceCode.Length > WeighbridgeReading.DeviceMaxLength)
            {
                ContractRules.Add(failures, "device_code", "The device code field must not be greater than 50 characters.");
            }
        });
    }
}
