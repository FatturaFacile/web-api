// <copyright file="PostEntryCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.AnalyticalAccounting.Entries;

/// <summary>Validates <see cref="PostEntryCommand"/>.</summary>
public sealed class PostEntryCommandValidator : AbstractValidator<PostEntryCommand>
{
    /// <summary>Initializes a new instance of the <see cref="PostEntryCommandValidator"/> class.</summary>
    /// <param name="lookups">The database checks.</param>
    public PostEntryCommandValidator(CenterLookups lookups)
    {
        this.Check((command, failures) => EntryRules.Check(failures, command));
        this.CheckLookups((command, failures, cancellationToken) => EntryRules.CheckLookupsAsync(failures, command, lookups, cancellationToken));
    }
}
