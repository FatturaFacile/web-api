// <copyright file="ContractReferences.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.HumanResources.Contracts;

/// <summary>The rules of the contract commands that need the database.</summary>
/// <param name="references">The reference rules.</param>
public sealed class ContractReferences(HrReferences references)
{
    /// <summary>Checks the references of a new contract.</summary>
    /// <param name="command">The command.</param>
    /// <param name="failures">The failures collected so far.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task CheckAsync(CreateContractCommand command, ICollection<ValidationFailure> failures, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        return references.JobGradeAsync(failures, "job_grade_id", command.JobGradeId, cancellationToken);
    }
}
