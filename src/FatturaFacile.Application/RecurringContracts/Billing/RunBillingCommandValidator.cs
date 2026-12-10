// <copyright file="RunBillingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.RecurringContracts;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.RecurringContracts.Billing;

/// <summary>
/// Validates <see cref="RunBillingCommand"/> (Laravel "contract_ids.*" rules): every contract must be a UUID of a contract of the
/// company.
/// </summary>
public sealed class RunBillingCommandValidator : AbstractValidator<RunBillingCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RunBillingCommandValidator"/> class.
    /// </summary>
    /// <param name="contracts">The contracts.</param>
    public RunBillingCommandValidator(IRepository<RecurringContract> contracts)
    {
        ArgumentNullException.ThrowIfNull(contracts);
        _ = RuleFor(c => c).CustomAsync(async (command, context, cancellationToken) =>
        {
            var failures = new List<ValidationFailure>();
            if (command.ContractIds.Value is { } ids)
            {
                await CheckContractsAsync(contracts, ids, failures, cancellationToken).ConfigureAwait(false);
            }

            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }

    private static async Task CheckContractsAsync(IRepository<RecurringContract> contracts, IReadOnlyList<string> ids, ICollection<ValidationFailure> failures, CancellationToken cancellationToken)
    {
        var parsed = new Dictionary<int, Guid>();
        for (var index = 0; index < ids.Count; index++)
        {
            var key = "contract_ids." + index.ToString(CultureInfo.InvariantCulture);
            if (Guid.TryParseExact(ids[index], "D", out var id))
            {
                parsed[index] = id;
            }
            else
            {
                ContractRules.Add(failures, key, $"The {ContractRules.Label(key)} field must be a valid UUID.");
            }
        }

        var wanted = parsed.Values.Distinct().ToList();
        var known = (await contracts.ListAsync(c => wanted.Contains(c.Id), cancellationToken).ConfigureAwait(false)).Select(c => c.Id).ToHashSet();
        foreach (var index in parsed.Where(pair => !known.Contains(pair.Value)).Select(pair => pair.Key))
        {
            ContractRules.Add(failures, "contract_ids." + index.ToString(CultureInfo.InvariantCulture), $"The selected contract_ids.{index.ToString(CultureInfo.InvariantCulture)} is invalid.");
        }
    }
}
