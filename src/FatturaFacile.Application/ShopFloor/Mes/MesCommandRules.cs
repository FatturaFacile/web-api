// <copyright file="MesCommandRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.ShopFloor.Mes;

/// <summary>The validation rules every MES command shares.</summary>
public static class MesCommandRules
{
    /// <summary>Checks the idempotency key and the expected version.</summary>
    /// <param name="command">The command.</param>
    /// <param name="failures">The failures.</param>
    public static void Check(IMesCommand command, ICollection<ValidationFailure> failures)
    {
        ArgumentNullException.ThrowIfNull(command);
        ArgumentNullException.ThrowIfNull(failures);
        var key = command.IdempotencyKey.Value;
        if (string.IsNullOrEmpty(key))
        {
            ContractRules.Add(failures, "idempotency_key", "The idempotency key field is required.");
        }
        else if (key.Length is < 8 or > 64 || !key.All(c => char.IsAsciiLetterOrDigit(c) || c is '.' or '_' or '-'))
        {
            ContractRules.Add(failures, "idempotency_key", "The idempotency key field format is invalid.");
        }

        ContractRules.WholeNumber(failures, "expected_version", command.ExpectedVersion, Presence.Optional, 0);
    }
}
