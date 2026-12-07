// <copyright file="BankStatementAssembler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// Builds the responses of the bank statements.
/// </summary>
/// <param name="lines">The line repository.</param>
/// <param name="mapper">The mapper.</param>
public sealed class BankStatementAssembler(IRepository<BankStatementLine> lines, IMapper mapper)
{
    /// <summary>
    /// Loads the lines of a statement and assembles its DTO.
    /// </summary>
    /// <param name="statement">The statement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The statement with its lines.</returns>
    public Task<BankStatementDto> AssembleAsync(BankStatement statement, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(statement);
        return AssembleCoreAsync(statement, cancellationToken);
    }

    /// <summary>
    /// Maps one line.
    /// </summary>
    /// <param name="line">The line.</param>
    /// <returns>The DTO.</returns>
    public BankStatementLineDto Map(BankStatementLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return mapper.Map<BankStatementLineDto>(line);
    }

    private async Task<BankStatementDto> AssembleCoreAsync(BankStatement statement, CancellationToken cancellationToken)
    {
        var rows = await lines.ListAsync(l => l.BankStatementId == statement.Id, cancellationToken).ConfigureAwait(false);
        IReadOnlyList<BankStatementLineDto> mapped = [.. rows.OrderBy(static l => l.LineNumber).Select(Map)];
        return mapper.Map<BankStatementDto>(statement) with { Lines = mapped, ReconciledEntries = rows.Count(static l => l.Reconciled) };
    }
}
