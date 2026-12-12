// <copyright file="UpdateItemProfileCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.ItemProfiles;

/// <summary>
/// Validates <see cref="UpdateItemProfileCommand"/>.
/// </summary>
public sealed class UpdateItemProfileCommandValidator : AbstractValidator<UpdateItemProfileCommand>
{
    private const decimal MaxDimension = 9_999m;

    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateItemProfileCommandValidator"/> class.
    /// </summary>
    public UpdateItemProfileCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Amount(failures, "length_cm", command.LengthCm, Presence.Optional, 0m, MaxDimension, minExclusive: true);
            ContractRules.Amount(failures, "width_cm", command.WidthCm, Presence.Optional, 0m, MaxDimension, minExclusive: true);
            ContractRules.Amount(failures, "height_cm", command.HeightCm, Presence.Optional, 0m, MaxDimension, minExclusive: true);
            var given = new[] { command.LengthCm.Value, command.WidthCm.Value, command.HeightCm.Value }.Count(d => d is not null);
            if (given is 1 or 2)
            {
                ContractRules.Add(failures, "length_cm", "The length, width and height must be given together.");
            }
        });
    }
}
