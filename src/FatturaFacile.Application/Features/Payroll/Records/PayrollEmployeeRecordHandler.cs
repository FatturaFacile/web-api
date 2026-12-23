// <copyright file="PayrollEmployeeRecordHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Application.Features.Payroll.Commands;
using FatturaFacile.Application.Features.Payroll.Queries;
using FatturaFacile.Application.Payroll.Employees;
using FatturaFacile.Domain.Entities;
using MediatR;

namespace FatturaFacile.Application.Features.Payroll.Records;

/// <summary>
/// Handles the payroll record requests of the employees over <see cref="IPayrollEmployeeStore"/>.
/// </summary>
/// <param name="store">The payroll employee records.</param>
/// <param name="unitOfWork">The payroll unit of work.</param>
public sealed class PayrollEmployeeRecordHandler(IPayrollEmployeeStore store, IUnitOfWork unitOfWork) :
    IRequestHandler<GetPayrollRecordsQuery<PayrollEmployee>, IReadOnlyList<PayrollEmployee>>,
    IRequestHandler<SavePayrollRecordCommand<PayrollEmployee>, Guid>,
    IRequestHandler<DeletePayrollRecordCommand<PayrollEmployee>, bool>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PayrollEmployee>> Handle(GetPayrollRecordsQuery<PayrollEmployee> request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        return ReadAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<Guid> Handle(SavePayrollRecordCommand<PayrollEmployee> request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        return request.Record is null
            ? throw new ArgumentException("Il record da salvare è obbligatorio.", nameof(request))
            : store.SaveAsync(request.Record, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<bool> Handle(DeletePayrollRecordCommand<PayrollEmployee> request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        return DeleteEmployeeAsync(request.Id, cancellationToken);
    }

    private async Task<IReadOnlyList<PayrollEmployee>> ReadAsync(GetPayrollRecordsQuery<PayrollEmployee> request, CancellationToken cancellationToken)
    {
        var records = await store.ListAsync(cancellationToken).ConfigureAwait(false);

        return request.Filter is null ? records : [.. records.AsQueryable().Where(request.Filter)];
    }

    private async Task<bool> DeleteEmployeeAsync(Guid id, CancellationToken cancellationToken)
    {
        var payslips = await unitOfWork.Repository<Payslip>().FindAsync(p => p.EmployeeId == id, cancellationToken).ConfigureAwait(false);

        return payslips.Count > 0
            ? throw new InvalidOperationException("Il dipendente ha già buste paga: registrare la data di uscita invece di eliminarlo.")
            : await store.DeleteAsync(id, cancellationToken).ConfigureAwait(false);
    }
}
