// <copyright file="DraftClmContractCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Clm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Clm.Contracts;

/// <summary>
/// Validates <see cref="DraftClmContractCommand"/>: the common contract rules, the number that must not be taken, the
/// templates that must be UUIDs and the custom clauses.
/// </summary>
public sealed class DraftClmContractCommandValidator : ClmContractFieldsValidator<DraftClmContractCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DraftClmContractCommandValidator"/> class.
    /// </summary>
    /// <param name="contracts">The contracts.</param>
    public DraftClmContractCommandValidator(IRepository<ClmContractAgreement> contracts)
        : base(isCreate: true)
    {
        ArgumentNullException.ThrowIfNull(contracts);
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "contract_number", command.ContractNumber, Presence.Optional, ClmContractAgreement.NumberMaxLength);
            ClmValidation.Uuids(failures, "clause_template_ids", command.ClauseTemplateIds);
            CheckClauses(failures, "custom_clauses", command.CustomClauses, codeRequired: false);
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.ContractNumber.Value is { } number
                && await contracts.AnyAsync(c => c.ContractNumber == number, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "contract_number", "The contract number has already been taken.");
            }
        });
    }
}
