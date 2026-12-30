// <copyright file="SaveAdrDriverCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Validates a driver certificate.</summary>
public sealed class SaveAdrDriverCommandValidator : AbstractValidator<SaveAdrDriverCommand>
{
    private static readonly string[] Classes = ["base", "tank", "*", "1", "2", "3", "4", "5", "6", "7", "8", "9"];

    /// <summary>Initializes a new instance of the <see cref="SaveAdrDriverCommandValidator"/> class.</summary>
    public SaveAdrDriverCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(SaveAdrDriverCommand c, ValidationContext<SaveAdrDriverCommand> context)
    {
        var check = new DangerousGoodsChecks<SaveAdrDriverCommand>(context, c.Id is null);
        check.Text("driver_name", c.DriverName, 160, required: true);
        check.Text("cfp_adr_number", c.CfpAdrNumber, 60, required: true);
        check.Present("cfp_adr_classes", c.CfpAdrClasses);
        if (c.CfpAdrClasses is { HasValue: true, Value: null or { Count: 0 } })
        {
            context.AddFailure("cfp_adr_classes", "The cfp adr classes field is required.");
        }

        check.List("cfp_adr_classes", c.CfpAdrClasses.Value, 20, v => Classes.Contains(v, StringComparer.Ordinal));
        check.Present("cfp_adr_expiry_date", c.CfpAdrExpiryDate);
    }
}
