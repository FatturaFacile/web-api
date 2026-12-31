// <copyright file="UploadSdsRevisionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Application.Inventory.SafetySheets;
using FatturaFacile.Domain.DangerousGoods;
using FluentValidation;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Validates an uploaded revision.</summary>
public sealed partial class UploadSdsRevisionCommandValidator : AbstractValidator<UploadSdsRevisionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UploadSdsRevisionCommandValidator"/> class.</summary>
    public UploadSdsRevisionCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    [GeneratedRegex(@"^\d+(?:\.\d+){0,2}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Version { get; }

    private static void Validate(UploadSdsRevisionCommand c, ValidationContext<UploadSdsRevisionCommand> context)
    {
        SafetySheetUploadRules.Check(context, "file", c.File);
        var check = new DangerousGoodsChecks<UploadSdsRevisionCommand>(context, creating: true);
        check.Text("language", c.Language, 2, required: true, v => AdrValues.Languages.Contains(v, StringComparer.Ordinal));
        check.Text("version_number", c.VersionNumber, 12, required: false, v => v.Length == 0 || Version.IsMatch(v));
        check.Present("revision_date", c.RevisionDate);
        if (c.EffectiveDate.Value < c.RevisionDate.Value)
        {
            context.AddFailure("effective_date", "The effective date field must be a date after or equal to revision date.");
        }

        check.Text("change_summary", c.ChangeSummary, 5000);
    }
}
