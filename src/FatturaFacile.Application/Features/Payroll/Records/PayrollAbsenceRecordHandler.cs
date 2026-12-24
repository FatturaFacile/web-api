// <copyright file="PayrollAbsenceRecordHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Features.Payroll.Commands;
using FatturaFacile.Application.Features.Payroll.Queries;
using FatturaFacile.Application.Payroll.Employees;
using MediatR;

namespace FatturaFacile.Application.Features.Payroll.Records;

/// <summary>
/// Handles the payroll record requests of the absences over <see cref="IPayrollEmployeeStore"/>.
/// </summary>
/// <param name="store">The payroll employee records.</param>
public sealed class PayrollAbsenceRecordHandler(IPayrollEmployeeStore store) :
    IRequestHandler<GetPayrollRecordsQuery<PayrollAbsenceRecord>, IReadOnlyList<PayrollAbsenceRecord>>,
    IRequestHandler<SavePayrollRecordCommand<PayrollAbsenceRecord>, Guid>,
    IRequestHandler<DeletePayrollRecordCommand<PayrollAbsenceRecord>, bool>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PayrollAbsenceRecord>> Handle(GetPayrollRecordsQuery<PayrollAbsenceRecord> request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        return ReadAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<Guid> Handle(SavePayrollRecordCommand<PayrollAbsenceRecord> request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        return request.Record is null
            ? throw new ArgumentException("Il record da salvare è obbligatorio.", nameof(request))
            : store.SaveAbsenceAsync(request.Record, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<bool> Handle(DeletePayrollRecordCommand<PayrollAbsenceRecord> request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        return store.DeleteAbsenceAsync(request.Id, cancellationToken);
    }

    private async Task<IReadOnlyList<PayrollAbsenceRecord>> ReadAsync(GetPayrollRecordsQuery<PayrollAbsenceRecord> request, CancellationToken cancellationToken)
    {
        var records = await store.ListAbsencesAsync(cancellationToken).ConfigureAwait(false);

        return request.Filter is null ? records : [.. records.AsQueryable().Where(request.Filter)];
    }
}
