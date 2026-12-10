// <copyright file="UpdateClmContractCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Clm;

namespace FatturaFacile.Application.Clm.Contracts;

/// <summary>
/// Validates <see cref="UpdateClmContractCommand"/>: the common contract rules, the state and the clauses.
/// </summary>
public sealed class UpdateClmContractCommandValidator : ClmContractFieldsValidator<UpdateClmContractCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateClmContractCommandValidator"/> class.
    /// </summary>
    public UpdateClmContractCommandValidator()
        : base(isCreate: false)
    {
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "status", command.Status, Presence.Optional, ClmContractStatuses.All);
            ContractRules.Text(failures, "change_summary", command.ChangeSummary, Presence.Optional, ClmContractVersion.SummaryMaxLength);
            CheckClauses(failures, "clauses", command.Clauses, codeRequired: true);
        });
    }
}
