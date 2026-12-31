// <copyright file="ResolveRetailSyncConflictCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The rules of <see cref="ResolveRetailSyncConflictCommand"/>.</summary>
public sealed class ResolveRetailSyncConflictCommandValidator : AbstractValidator<ResolveRetailSyncConflictCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ResolveRetailSyncConflictCommandValidator"/> class.</summary>
    public ResolveRetailSyncConflictCommandValidator()
    {
        _ = RuleFor(c => c.Action).Must(a => string.Equals(a, "discard", StringComparison.Ordinal) || string.Equals(a, "reassign", StringComparison.Ordinal)).OverridePropertyName("action");
        _ = RuleFor(c => c.PosSessionId).NotEmpty().When(c => string.Equals(c.Action, "reassign", StringComparison.Ordinal)).OverridePropertyName("pos_session_id");
        _ = RuleFor(c => c.Note).MaximumLength(190).OverridePropertyName("note");
    }
}
