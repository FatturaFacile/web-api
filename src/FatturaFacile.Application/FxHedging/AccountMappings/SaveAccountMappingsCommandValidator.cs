// <copyright file="SaveAccountMappingsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.FxHedging;
using FluentValidation;

namespace FatturaFacile.Application.FxHedging.AccountMappings;

/// <summary>Validates <see cref="SaveAccountMappingsCommand"/> (Laravel "SaveAccountMappingsRequest").</summary>
public sealed class SaveAccountMappingsCommandValidator : AbstractValidator<SaveAccountMappingsCommand>
{
    private const int MaxMappings = 30;

    /// <summary>Initializes a new instance of the <see cref="SaveAccountMappingsCommandValidator"/> class.</summary>
    public SaveAccountMappingsCommandValidator()
    {
        this.Check((command, failures) =>
        {
            var rows = command.Mappings.Value;
            if (rows is null || rows.Count == 0)
            {
                ContractRules.Add(failures, "mappings", "The mappings field is required.");
                return;
            }

            if (rows.Count > MaxMappings)
            {
                ContractRules.Add(failures, "mappings", $"The mappings field must not have more than {MaxMappings.ToString(CultureInfo.InvariantCulture)} items.");
            }

            for (var index = 0; index < rows.Count; index++)
            {
                var prefix = "mappings." + index.ToString(CultureInfo.InvariantCulture) + ".";
                ContractRules.OneOf(failures, prefix + "role", rows[index].Role, Presence.Required, FxAccountRoles.All);
                _ = ContractRules.Filled(failures, prefix + "account_id", rows[index].AccountId, Presence.Required);
            }
        });
    }
}
