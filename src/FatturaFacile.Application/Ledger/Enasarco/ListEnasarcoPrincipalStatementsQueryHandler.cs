// <copyright file="ListEnasarcoPrincipalStatementsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Enasarco;

/// <summary>
/// Handles <see cref="ListEnasarcoPrincipalStatementsQuery"/>: needs accounting access (Laravel policy "viewRegisters").
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="statements">The statement repository.</param>
public sealed class ListEnasarcoPrincipalStatementsQueryHandler(LedgerAccountingAccess access, IRepository<EnasarcoPrincipalStatement> statements)
    : IRequestHandler<ListEnasarcoPrincipalStatementsQuery, IReadOnlyList<EnasarcoPrincipalStatementDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<EnasarcoPrincipalStatementDto>> Handle(ListEnasarcoPrincipalStatementsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<EnasarcoPrincipalStatementDto>> HandleCoreAsync(ListEnasarcoPrincipalStatementsQuery request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var year = request.Year.GetValueOrDefault();
        var quarter = request.Quarter.GetValueOrDefault();
        var rows = await statements.ListAsync(s => s.Year == year && s.Quarter == quarter, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(s => s.AgentType, StringComparer.Ordinal).ThenBy(s => s.ContactId).Select(EnasarcoPrincipalStatementDto.From)];
    }
}
