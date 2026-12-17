// <copyright file="EmployeeLifecycleRecorder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.Lifecycle;

/// <summary>Adds an entry of the employment history together with its audit ledger entry.</summary>
/// <param name="events">The events.</param>
/// <param name="audit">The audit.</param>
/// <param name="currentUser">The current user.</param>
public sealed class EmployeeLifecycleRecorder(IRepository<EmployeeLifecycleEvent> events, HrAudit audit, ICurrentUserService currentUser)
{
    /// <summary>Records the entry; the caller saves the changes.</summary>
    /// <param name="employee">The employee after the change.</param>
    /// <param name="entry">The history entry.</param>
    /// <param name="action">The ledger action.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RecordAsync(Employee employee, EmployeeLifecycleEvent entry, string action, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(employee);
        ArgumentNullException.ThrowIfNull(entry);
        return RecordCoreAsync(employee, entry, action, cancellationToken);
    }

    private async Task RecordCoreAsync(Employee employee, EmployeeLifecycleEvent entry, string action, CancellationToken cancellationToken)
    {
        entry.EmployeeId = employee.Id;
        entry.InitiatedByUserId = currentUser.UserId;
        await events.AddAsync(entry, cancellationToken).ConfigureAwait(false);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["employee_number"] = employee.EmployeeNumber,
            ["from"] = entry.FromStatus,
            ["to"] = entry.ToStatus,
        };
        await audit.AppendAsync(action, nameof(Employee), employee.Id, details, cancellationToken).ConfigureAwait(false);
    }
}
