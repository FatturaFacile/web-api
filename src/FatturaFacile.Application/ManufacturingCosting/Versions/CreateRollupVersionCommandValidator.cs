// <copyright file="CreateRollupVersionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ManufacturingCosting.Structure;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ManufacturingCosting.Versions;

/// <summary>Validates <see cref="CreateRollupVersionCommand"/>.</summary>
public sealed partial class CreateRollupVersionCommandValidator : AbstractValidator<CreateRollupVersionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateRollupVersionCommandValidator"/> class.</summary>
    /// <param name="store">The versions.</param>
    /// <param name="source">The production structure.</param>
    public CreateRollupVersionCommandValidator(RollupVersionStore store, IProductionStructureSource source)
    {
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "code", command.Code, Presence.Required, 40);
            if (command.Code.Value is { Length: > 0 } code && !CodePattern.IsMatch(code))
            {
                ContractRules.Add(failures, "code", "The code field format is invalid.");
            }

            ClmValidation.ExactLength(failures, "currency_code", command.CurrencyCode, Presence.Optional, 3);
            RollupVersionRules.Check(failures, command);
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.Code.Value is { Length: > 0 and <= 40 } code && await store.CodeTakenAsync(code, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "code", "The code has already been taken.");
            }

            await RollupVersionRules.CheckItemsAsync(failures, command, source, cancellationToken).ConfigureAwait(false);
        });
    }

    [GeneratedRegex("^[A-Za-z0-9._-]+$", RegexOptions.NonBacktracking)]
    private static partial Regex CodePattern { get; }
}
