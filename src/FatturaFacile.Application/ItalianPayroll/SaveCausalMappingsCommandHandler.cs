// <copyright file="SaveCausalMappingsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ItalianPayroll;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>Handles <see cref="SaveCausalMappingsCommand"/>.</summary>
/// <param name="mappings">The causal mappings.</param>
/// <param name="tenant">The current company.</param>
public sealed class SaveCausalMappingsCommandHandler(IRepository<ItalianPayrollCausalMapping> mappings, ITenantProvider tenant)
    : IRequestHandler<SaveCausalMappingsCommand, IReadOnlyDictionary<string, string>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<string, string>> Handle(SaveCausalMappingsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<string, string>> HandleCoreAsync(SaveCausalMappingsCommand request, CancellationToken cancellationToken)
    {
        var format = request.ConsultantFormat!;
        var rows = (await mappings.ListAsync(m => m.ConsultantFormat == format, cancellationToken).ConfigureAwait(false)).ToList();
        foreach (var input in request.Mappings!)
        {
            var row = rows.Find(m => string.Equals(m.CausalCode, input.CausalCode, StringComparison.Ordinal));
            if (row is null)
            {
                row = new ItalianPayrollCausalMapping { ConsultantFormat = format, CausalCode = input.CausalCode!, ExternalCode = input.ExternalCode! };
                row.AssignTenant(tenant.TenantId);
                await mappings.AddAsync(row, cancellationToken).ConfigureAwait(false);
                rows.Add(row);
            }
            else
            {
                row.ExternalCode = input.ExternalCode!;
                mappings.Update(row);
            }
        }

        return rows.OrderBy(m => m.CausalCode, StringComparer.Ordinal).ToDictionary(m => m.CausalCode, m => m.ExternalCode, StringComparer.Ordinal);
    }
}
