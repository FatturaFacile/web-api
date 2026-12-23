// <copyright file="PayrollChildRecordHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Features.Payroll.Commands;
using FatturaFacile.Application.Features.Payroll.Queries;
using FatturaFacile.Application.Payroll.Employees;
using MediatR;

namespace FatturaFacile.Application.Features.Payroll.Records;

/// <summary>
/// Handles the payroll record requests of the children over <see cref="IPayrollEmployeeStore"/>.
/// </summary>
/// <param name="store">The payroll employee records.</param>
public sealed class PayrollChildRecordHandler(IPayrollEmployeeStore store) :
    IRequestHandler<GetPayrollRecordsQuery<PayrollChildRecord>, IReadOnlyList<PayrollChildRecord>>,
    IRequestHandler<SavePayrollRecordCommand<PayrollChildRecord>, Guid>,
    IRequestHandler<DeletePayrollRecordCommand<PayrollChildRecord>, bool>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PayrollChildRecord>> Handle(GetPayrollRecordsQuery<PayrollChildRecord> request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        return ReadAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<Guid> Handle(SavePayrollRecordCommand<PayrollChildRecord> request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        return request.Record is null
            ? throw new ArgumentException("Il record da salvare è obbligatorio.", nameof(request))
            : store.SaveChildAsync(request.Record, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<bool> Handle(DeletePayrollRecordCommand<PayrollChildRecord> request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        return store.DeleteChildAsync(request.Id, cancellationToken);
    }

    private async Task<IReadOnlyList<PayrollChildRecord>> ReadAsync(GetPayrollRecordsQuery<PayrollChildRecord> request, CancellationToken cancellationToken)
    {
        var records = await store.ListChildrenAsync(cancellationToken).ConfigureAwait(false);

        return request.Filter is null ? records : [.. records.AsQueryable().Where(request.Filter)];
    }
}
