// <copyright file="DeleteStatementSchemeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.StatementSchemes;

/// <summary>
/// Handles <see cref="DeleteStatementSchemeCommand"/>: the scheme is soft-deleted and its rows with it, so no orphan row stays.
/// </summary>
/// <param name="schemes">The scheme repository.</param>
/// <param name="rows">The row repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteStatementSchemeCommandHandler(IRepository<StatementScheme> schemes, IRepository<StatementSchemeRow> rows, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteStatementSchemeCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteStatementSchemeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteStatementSchemeCommand command, CancellationToken cancellationToken)
    {
        var scheme = await schemes.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false)
            ?? throw LedgerErrors.StatementSchemeMissing();
        foreach (var row in await rows.ListAsync(r => r.SchemeId == scheme.Id, cancellationToken).ConfigureAwait(false))
        {
            rows.Remove(row);
        }

        schemes.Remove(scheme);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
