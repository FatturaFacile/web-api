// <copyright file="ListPayrollCertificatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="ListPayrollCertificatesQuery"/>.</summary>
/// <param name="certificates">The salary certificates.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListPayrollCertificatesQueryHandler(IRepository<PayrollSalaryCertificate> certificates, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListPayrollCertificatesQuery, GridResult<PayrollSalaryCertificateDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PayrollSalaryCertificateDto>> Handle(ListPayrollCertificatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PayrollSalaryCertificateDto>> HandleCoreAsync(ListPayrollCertificatesQuery request, CancellationToken cancellationToken)
    {
        var query = certificates.Query();
        if (request.EmployeeId is { } employeeId)
        {
            query = query.Where(c => c.EmployeeId == employeeId);
        }

        if (request.Year is { } year)
        {
            query = query.Where(c => c.Year == year);
        }

        var ordered = query.OrderByDescending(c => c.Year).ThenBy(c => c.EmployeeId);
        var result = await gridQuery.ExecuteAsync(ordered, PayrollListing.SalaryCertificates, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<PayrollSalaryCertificateDto>);
    }
}
