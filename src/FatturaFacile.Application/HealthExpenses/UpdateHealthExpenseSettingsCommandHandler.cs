// <copyright file="UpdateHealthExpenseSettingsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.HealthExpenses;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HealthExpenses;

/// <summary>Handles <see cref="UpdateHealthExpenseSettingsCommand"/>.</summary>
/// <param name="reader">The settings reader.</param>
/// <param name="settings">The settings.</param>
/// <param name="protector">Protects the fiscal code of the owner.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateHealthExpenseSettingsCommandHandler(
    HealthExpenseSettingsReader reader,
    IRepository<HealthExpenseSetting> settings,
    ISecretProtector protector,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateHealthExpenseSettingsCommand, HealthExpenseSettingDto>
{
    /// <inheritdoc/>
    public Task<HealthExpenseSettingDto> Handle(UpdateHealthExpenseSettingsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<HealthExpenseSettingDto> HandleCoreAsync(UpdateHealthExpenseSettingsCommand request, CancellationToken cancellationToken)
    {
        var row = await reader.FindAsync(cancellationToken).ConfigureAwait(false);
        if (row is null)
        {
            row = new HealthExpenseSetting();
            await settings.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }

        row.IsEnabled = request.IsEnabled ?? row.IsEnabled;
        row.SubjectType = request.SubjectType ?? row.SubjectType;
        row.OwnerFiscalCodeProtected = request.OwnerFiscalCode is { } code ? protector.Protect(code) : row.OwnerFiscalCodeProtected;
        row.RegionCode = request.RegionCode ?? row.RegionCode;
        row.AslCode = request.AslCode ?? row.AslCode;
        row.SsaCode = request.SsaCode ?? row.SsaCode;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<HealthExpenseSettingDto>(row);
    }
}
