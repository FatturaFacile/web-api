// <copyright file="CalculateNetSalaryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PayrollManagement;
using MediatR;

namespace FatturaFacile.Application.Tools.NetSalary;

/// <summary>Handles <see cref="CalculateNetSalaryQuery"/>.</summary>
/// <param name="rules">The effective-dated frontier rules.</param>
/// <param name="tariffs">The imported tariffs.</param>
public sealed class CalculateNetSalaryQueryHandler(IFrontierRulesProvider rules, NetSalaryTariffReader tariffs)
    : IRequestHandler<CalculateNetSalaryQuery, NetSalaryDto>
{
    /// <inheritdoc/>
    public Task<NetSalaryDto> Handle(CalculateNetSalaryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Input, cancellationToken);
    }

    private async Task<NetSalaryDto> HandleCoreAsync(NetSalaryInput input, CancellationToken cancellationToken)
    {
        var ofYear = rules.ForYear(input.Year.GetValueOrDefault());
        var tariff = await tariffs.ReadAsync(input, ofYear, cancellationToken).ConfigureAwait(false);
        return NetSalaryCalculation.Calculate(input, ofYear, tariff);
    }
}
