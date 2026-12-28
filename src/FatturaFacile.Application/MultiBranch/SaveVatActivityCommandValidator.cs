// <copyright file="SaveVatActivityCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Domain.MultiBranch;
using FluentValidation;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Validates <see cref="SaveVatActivityCommand"/>.</summary>
public sealed partial class SaveVatActivityCommandValidator : AbstractValidator<SaveVatActivityCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveVatActivityCommandValidator"/> class.</summary>
    public SaveVatActivityCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    [GeneratedRegex(@"^\d{2}(\.\d{1,2}(\.\d{1,2})?)?$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex AtecoPattern { get; }

    private static void Validate(SaveVatActivityCommand command, ValidationContext<SaveVatActivityCommand> context)
    {
        var creating = command.Id is null;
        MultiBranchChecks.Required(context, "activity_code", command.ActivityCode, 30, creating);
        MultiBranchChecks.Code(context, "activity_code", command.ActivityCode.Value);
        MultiBranchChecks.Required(context, "description", command.Description, 255, creating);
        MultiBranchChecks.Required(context, "regime_type", command.RegimeType, 40, creating);
        MultiBranchChecks.OneOf(context, "regime_type", command.RegimeType.Value, Art36RegimeTypes.All);
        if (command.AtecoCode.Value is { Length: > 0 } ateco && !AtecoPattern.IsMatch(ateco))
        {
            context.AddFailure("ateco_code", "The ateco code field format is invalid.");
        }

        if (command.ProRataDeductionPct.Value is < 0m or > 100m)
        {
            context.AddFailure("pro_rata_deduction_pct", "The pro rata deduction pct field must be between 0 and 100.");
        }
    }
}
