// <copyright file="ListEnasarcoParametersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Enasarco;

/// <summary>
/// Handles <see cref="ListEnasarcoParametersQuery"/>: needs accounting access (Laravel policy "viewRegisters").
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="parameters">The parameter repository.</param>
public sealed class ListEnasarcoParametersQueryHandler(LedgerAccountingAccess access, IRepository<EnasarcoParameter> parameters)
    : IRequestHandler<ListEnasarcoParametersQuery, IReadOnlyList<EnasarcoParameterDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<EnasarcoParameterDto>> Handle(ListEnasarcoParametersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<EnasarcoParameterDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var rows = await parameters.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderByDescending(p => p.Year).ThenBy(p => p.AgentType, StringComparer.Ordinal).Select(EnasarcoParameterDto.From)];
    }
}
