// <copyright file="RecordSupplierCheckCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Validates <see cref="RecordSupplierCheckCommand"/>.</summary>
public sealed class RecordSupplierCheckCommandValidator : AbstractValidator<RecordSupplierCheckCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RecordSupplierCheckCommandValidator"/> class.</summary>
    public RecordSupplierCheckCommandValidator()
    {
        _ = RuleFor(c => c.Input.SupplierId).NotEmpty();
        _ = RuleFor(c => c.Input.CheckType).NotEmpty().Must(t => SupplierPortalVocabulary.CheckTypes.Contains(t, StringComparer.Ordinal)).WithMessage("Unknown kind of check.");
        _ = RuleFor(c => c.Input.Result).NotEmpty().Must(r => SupplierPortalVocabulary.CheckResults.Contains(r, StringComparer.Ordinal)).WithMessage("Unknown result.");
        _ = RuleFor(c => c.Input.ValidUntil).Must((c, until) => until is null || c.Input.CheckedAt is not { } from || until >= from).WithMessage("The validity cannot end before the check.");
        _ = RuleFor(c => c.Input.Notes).MaximumLength(2000);
    }
}
