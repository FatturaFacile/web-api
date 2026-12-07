// <copyright file="GetBankStatementQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// Handles <see cref="GetBankStatementQuery"/>: the statement with its lines, or 404 when it does not exist (or belongs to
/// another company).
/// </summary>
/// <param name="statements">The statement repository.</param>
/// <param name="assembler">The DTO assembler.</param>
public sealed class GetBankStatementQueryHandler(IRepository<BankStatement> statements, BankStatementAssembler assembler)
    : IRequestHandler<GetBankStatementQuery, BankStatementDto>
{
    /// <inheritdoc/>
    public Task<BankStatementDto> Handle(GetBankStatementQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<BankStatementDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var statement = await statements.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(BankStatement), id);
        return await assembler.AssembleAsync(statement, cancellationToken).ConfigureAwait(false);
    }
}
