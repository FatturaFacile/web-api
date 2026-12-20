// <copyright file="SaveWageTypeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="SaveWageTypeCommand"/>.</summary>
/// <param name="wageTypes">The wage types.</param>
/// <param name="tenant">The current company.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveWageTypeCommandHandler(IRepository<PayrollWageTypeRecord> wageTypes, ITenantProvider tenant, IMapper mapper)
    : IRequestHandler<SaveWageTypeCommand, PayrollWageTypeDto>
{
    /// <inheritdoc/>
    public Task<PayrollWageTypeDto> Handle(SaveWageTypeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayrollWageTypeDto> HandleCoreAsync(SaveWageTypeCommand request, CancellationToken cancellationToken)
    {
        PayrollWageTypeRecord? existing = null;
        if (request.Id is { } id)
        {
            existing = await wageTypes.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw PayrollErrors.WageTypeNotFound();
            if (existing.TenantId is null)
            {
                throw PayrollErrors.SharedRowReadOnly();
            }
        }

        var code = request.Code.Value!;
        if (existing is { IsSystem: true } && !string.Equals(existing.Code, code, StringComparison.Ordinal))
        {
            throw PayrollErrors.WageTypeSystemCode();
        }

        var self = existing?.Id;
        if (await wageTypes.AnyAsync(w => w.Code == code && w.Id != self, cancellationToken).ConfigureAwait(false))
        {
            throw PayrollErrors.WageTypeCodeTaken();
        }

        var row = existing ?? new PayrollWageTypeRecord();
        row.Code = code;
        row.Name = request.Name.Value!;
        row.Kind = request.Kind.Value!;
        row.SubjectToAhv = request.SubjectToAhv.Value ?? row.SubjectToAhv;
        row.SubjectToAlv = request.SubjectToAlv.Value ?? row.SubjectToAlv;
        row.SubjectToUvg = request.SubjectToUvg.Value ?? row.SubjectToUvg;
        row.SubjectToKtg = request.SubjectToKtg.Value ?? row.SubjectToKtg;
        row.SubjectToBvg = request.SubjectToBvg.Value ?? row.SubjectToBvg;
        row.SubjectToWithholdingTax = request.SubjectToWithholdingTax.Value ?? row.SubjectToWithholdingTax;
        row.IsIrregular = request.IsIrregular.Value ?? row.IsIrregular;
        row.CertificateBox = request.CertificateBox.Or(row.CertificateBox);
        row.SortOrder = request.SortOrder.Value ?? row.SortOrder;
        row.IsActive = request.IsActive.Value ?? row.IsActive;
        if (existing is null)
        {
            row.AssignTenant(tenant.TenantId);
            await wageTypes.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            wageTypes.Update(row);
        }

        return mapper.Map<PayrollWageTypeDto>(row);
    }
}
