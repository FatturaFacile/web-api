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
/// templates that must exist and the custom clauses.
/// </summary>
public sealed class DraftClmContractCommandValidator : ClmContractFieldsValidator<DraftClmContractCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DraftClmContractCommandValidator"/> class.
    /// </summary>
    /// <param name="contracts">The contracts.</param>
    /// <param name="templates">The clause templates.</param>
    public DraftClmContractCommandValidator(IRepository<ClmContractAgreement> contracts, IRepository<ClmClauseTemplate> templates)
        : base(isCreate: true)
    {
        ArgumentNullException.ThrowIfNull(contracts);
        ArgumentNullException.ThrowIfNull(templates);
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

            var ids = (command.ClauseTemplateIds.Value ?? [])
                .Select(text => Guid.TryParse(text, out var id) ? id : (Guid?)null)
                .OfType<Guid>()
                .Distinct()
                .ToList();
            if (ids.Count > 0 && (await templates.ListAsync(t => ids.Contains(t.Id), cancellationToken).ConfigureAwait(false)).Count != ids.Count)
            {
                ContractRules.Add(failures, "clause_template_ids", "The selected clause template ids is invalid.");
            }
        });
    }
}
