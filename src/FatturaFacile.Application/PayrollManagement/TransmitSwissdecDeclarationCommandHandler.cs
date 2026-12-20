// <copyright file="TransmitSwissdecDeclarationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="TransmitSwissdecDeclarationCommand"/>: the declaration is recorded with a receipt; no certified channel exists yet.</summary>
/// <param name="declarations">The builder of the declaration.</param>
/// <param name="transmissions">The recorded transmissions.</param>
/// <param name="tenant">The current company.</param>
/// <param name="clock">The clock.</param>
public sealed class TransmitSwissdecDeclarationCommandHandler(
    SalaryDeclarations declarations,
    IRepository<PayrollSwissdecTransmission> transmissions,
    ITenantProvider tenant,
    IDateTimeProvider clock) : IRequestHandler<TransmitSwissdecDeclarationCommand, SwissdecReceiptDto>
{
    /// <inheritdoc/>
    public Task<SwissdecReceiptDto> Handle(TransmitSwissdecDeclarationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SwissdecReceiptDto> HandleCoreAsync(TransmitSwissdecDeclarationCommand request, CancellationToken cancellationToken)
    {
        var year = request.Year!.Value;
        var declaration = await declarations.BuildAsync(year, request.Version ?? SalaryDeclarationVersions.Default, cancellationToken).ConfigureAwait(false);
        if (declaration.Employees.Count == 0)
        {
            throw PayrollErrors.SwissdecDeclarationEmpty();
        }

        var now = clock.UtcNow;
        var row = new PayrollSwissdecTransmission
        {
            Year = year,
            Version = declaration.Version,
            Status = PayrollSwissdecTransmission.Recorded,
            ReceivedAt = now,
            EmployeeCount = declaration.Employees.Count,
            TotalGrossSalary = declaration.TotalGrossSalary,
        };
        row.DeclarationId = string.Create(CultureInfo.InvariantCulture, $"SD-{year}-{row.Id:N}");
        row.AssignTenant(tenant.TenantId);
        await transmissions.AddAsync(row, cancellationToken).ConfigureAwait(false);
        return new SwissdecReceiptDto(row.DeclarationId, now, row.Status);
    }
}
