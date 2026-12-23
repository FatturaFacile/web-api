// <copyright file="IPayrollEmployeeStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Payroll.Employees;

/// <summary>
/// Reads and writes the payroll view of the employees, their absences and their children. The records are stored in
/// the employee master data, the payroll employee profile, the employment contract, the payroll absences and
/// the payroll children; every read and delete honours the tenant and soft delete filters.
/// </summary>
public interface IPayrollEmployeeStore
{
    /// <summary>
    /// Lists the employees of the active company.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The employees.</returns>
    public Task<IReadOnlyList<PayrollEmployee>> ListAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets an employee.
    /// </summary>
    /// <param name="id">The employee identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The employee, or <see langword="null"/>.</returns>
    public Task<PayrollEmployee?> GetAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates the employee when <see cref="PayrollEmployee.Id"/> is unknown (a new identifier is assigned),
    /// otherwise updates it.
    /// </summary>
    /// <param name="record">The payroll view of the employee.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifier of the stored employee.</returns>
    public Task<Guid> SaveAsync(PayrollEmployee record, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes an employee.
    /// </summary>
    /// <param name="id">The employee identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="false"/> when the employee does not exist.</returns>
    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists the absences of the active company.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The absences.</returns>
    public Task<IReadOnlyList<PayrollAbsenceRecord>> ListAbsencesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates or updates an absence.
    /// </summary>
    /// <param name="record">The absence.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifier of the stored absence.</returns>
    public Task<Guid> SaveAbsenceAsync(PayrollAbsenceRecord record, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes an absence.
    /// </summary>
    /// <param name="id">The absence identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="false"/> when the absence does not exist.</returns>
    public Task<bool> DeleteAbsenceAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists the children of the employees of the active company.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The children.</returns>
    public Task<IReadOnlyList<PayrollChildRecord>> ListChildrenAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates or updates a child.
    /// </summary>
    /// <param name="record">The child.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifier of the stored child.</returns>
    public Task<Guid> SaveChildAsync(PayrollChildRecord record, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a child.
    /// </summary>
    /// <param name="id">The child identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="false"/> when the child does not exist.</returns>
    public Task<bool> DeleteChildAsync(Guid id, CancellationToken cancellationToken = default);
}
