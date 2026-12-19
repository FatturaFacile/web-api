// <copyright file="SavePayrollAgreementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="SavePayrollAgreementCommand"/>.</summary>
/// <param name="agreements">The agreements.</param>
/// <param name="finder">The agreement finder.</param>
/// <param name="tenant">The current company.</param>
public sealed class SavePayrollAgreementCommandHandler(IRepository<PayrollCollectiveAgreement> agreements, PayrollAgreements finder, ITenantProvider tenant)
    : IRequestHandler<SavePayrollAgreementCommand, PayrollCollectiveAgreementDto>
{
    /// <inheritdoc/>
    public Task<PayrollCollectiveAgreementDto> Handle(SavePayrollAgreementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayrollCollectiveAgreementDto> HandleCoreAsync(SavePayrollAgreementCommand request, CancellationToken cancellationToken)
    {
        var existing = request.Id is { } id ? await finder.RequireOwnedAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var code = request.Code.Value!;
        var selfId = existing?.Id ?? Guid.Empty;
        var taken = await agreements.AnyAsync(a => a.Code == code && a.Id != selfId, cancellationToken).ConfigureAwait(false);
        if (taken)
        {
            throw PayrollErrors.AgreementCodeTaken();
        }

        var row = existing ?? new PayrollCollectiveAgreement();
        row.Code = code;
        row.Name = request.Name.Value!;
        if (request.WeeklyHours.Value is { } hours)
        {
            row.WeeklyHours = hours;
        }

        if (request.Installments.Value is { } installments)
        {
            row.Installments = installments;
        }

        if (request.FourteenthMonth.Value is { } month)
        {
            row.FourteenthMonth = month;
        }

        if (request.EmployerInpsRatePercent.HasValue)
        {
            row.EmployerInpsRatePercent = request.EmployerInpsRatePercent.Value;
        }

        if (request.Notes.HasValue)
        {
            row.Notes = request.Notes.Value;
        }

        if (existing is null)
        {
            row.AssignTenant(tenant.TenantId);
            await agreements.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            agreements.Update(row);
        }

        return await finder.WithLevelsAsync(row, cancellationToken).ConfigureAwait(false);
    }
}
