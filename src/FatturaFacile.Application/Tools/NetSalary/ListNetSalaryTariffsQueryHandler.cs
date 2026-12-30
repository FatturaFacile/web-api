// <copyright file="ListNetSalaryTariffsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Tools.NetSalary;

/// <summary>Handles <see cref="ListNetSalaryTariffsQuery"/>.</summary>
/// <param name="tariffs">The imported tariffs.</param>
public sealed class ListNetSalaryTariffsQueryHandler(NetSalaryTariffReader tariffs)
    : IRequestHandler<ListNetSalaryTariffsQuery, IReadOnlyList<NetSalaryTariffDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<NetSalaryTariffDto>> Handle(ListNetSalaryTariffsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return tariffs.ListAsync(request.Year, cancellationToken);
    }
}
