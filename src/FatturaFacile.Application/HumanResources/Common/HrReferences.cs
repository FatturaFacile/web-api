// <copyright file="HrReferences.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.HumanResources.Common;

/// <summary>Checks that the identifiers sent by a client name records of the active tenant.</summary>
/// <param name="employees">The employees.</param>
/// <param name="departments">The departments.</param>
/// <param name="positions">The positions.</param>
/// <param name="teams">The teams.</param>
/// <param name="grades">The job grades.</param>
/// <param name="units">The business units.</param>
/// <param name="costCenters">The cost centers.</param>
public sealed class HrReferences(
    IRepository<Employee> employees,
    IRepository<Department> departments,
    IRepository<Position> positions,
    IRepository<Team> teams,
    IRepository<JobGrade> grades,
    IRepository<BusinessUnit> units,
    IRepository<CostCenter> costCenters)
{
    /// <summary>Checks an employee reference.</summary>
    /// <param name="failures">The failures collected so far.</param>
    /// <param name="field">The request field.</param>
    /// <param name="value">The sent value.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task EmployeeAsync(ICollection<ValidationFailure> failures, string field, Optional<Guid?> value, CancellationToken cancellationToken) =>
        CheckAsync(employees, failures, field, value, cancellationToken);

    /// <summary>Checks a department reference.</summary>
    /// <param name="failures">The failures collected so far.</param>
    /// <param name="field">The request field.</param>
    /// <param name="value">The sent value.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task DepartmentAsync(ICollection<ValidationFailure> failures, string field, Optional<Guid?> value, CancellationToken cancellationToken) =>
        CheckAsync(departments, failures, field, value, cancellationToken);

    /// <summary>Checks a position reference.</summary>
    /// <param name="failures">The failures collected so far.</param>
    /// <param name="field">The request field.</param>
    /// <param name="value">The sent value.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task PositionAsync(ICollection<ValidationFailure> failures, string field, Optional<Guid?> value, CancellationToken cancellationToken) =>
        CheckAsync(positions, failures, field, value, cancellationToken);

    /// <summary>Checks a team reference.</summary>
    /// <param name="failures">The failures collected so far.</param>
    /// <param name="field">The request field.</param>
    /// <param name="value">The sent value.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task TeamAsync(ICollection<ValidationFailure> failures, string field, Optional<Guid?> value, CancellationToken cancellationToken) =>
        CheckAsync(teams, failures, field, value, cancellationToken);

    /// <summary>Checks a job grade reference.</summary>
    /// <param name="failures">The failures collected so far.</param>
    /// <param name="field">The request field.</param>
    /// <param name="value">The sent value.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task JobGradeAsync(ICollection<ValidationFailure> failures, string field, Optional<Guid?> value, CancellationToken cancellationToken) =>
        CheckAsync(grades, failures, field, value, cancellationToken);

    /// <summary>Checks a business unit reference.</summary>
    /// <param name="failures">The failures collected so far.</param>
    /// <param name="field">The request field.</param>
    /// <param name="value">The sent value.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task BusinessUnitAsync(ICollection<ValidationFailure> failures, string field, Optional<Guid?> value, CancellationToken cancellationToken) =>
        CheckAsync(units, failures, field, value, cancellationToken);

    /// <summary>Checks a cost center reference.</summary>
    /// <param name="failures">The failures collected so far.</param>
    /// <param name="field">The request field.</param>
    /// <param name="value">The sent value.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task CostCenterAsync(ICollection<ValidationFailure> failures, string field, Optional<Guid?> value, CancellationToken cancellationToken) =>
        CheckAsync(costCenters, failures, field, value, cancellationToken);

    private static Task CheckAsync<TEntity>(IRepository<TEntity> repository, ICollection<ValidationFailure> failures, string field, Optional<Guid?> value, CancellationToken cancellationToken)
        where TEntity : class, IEntity
    {
        ArgumentNullException.ThrowIfNull(failures);
        return CheckCoreAsync(repository, failures, field, value, cancellationToken);
    }

    private static async Task CheckCoreAsync<TEntity>(IRepository<TEntity> repository, ICollection<ValidationFailure> failures, string field, Optional<Guid?> value, CancellationToken cancellationToken)
        where TEntity : class, IEntity
    {
        if (value.Or(fallback: null) is { } id && !await repository.AnyAsync(x => x.Id == id, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, field, $"The selected {ContractRules.Label(field)} is invalid.");
        }
    }
}
