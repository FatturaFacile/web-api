// <copyright file="CreateStatementSchemeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.StatementSchemes;

/// <summary>
/// Handles <see cref="CreateStatementSchemeCommand"/>: the scheme and its rows are saved together, the rows in the order they were sent.
/// </summary>
/// <param name="schemes">The scheme repository.</param>
/// <param name="rows">The row repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateStatementSchemeCommandHandler(IRepository<StatementScheme> schemes, IRepository<StatementSchemeRow> rows, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateStatementSchemeCommand, StatementSchemeDto>
{
    /// <inheritdoc/>
    public Task<StatementSchemeDto> Handle(CreateStatementSchemeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<StatementSchemeDto> HandleCoreAsync(CreateStatementSchemeCommand command, CancellationToken cancellationToken)
    {
        var scheme = new StatementScheme(command.Name.Value ?? string.Empty, command.StatementType.Value ?? string.Empty, command.Description.Value);
        await schemes.AddAsync(scheme, cancellationToken).ConfigureAwait(false);
        var created = new List<StatementSchemeRow>();
        var inputs = command.Rows.Value ?? [];
        for (var order = 0; order < inputs.Count; order++)
        {
            var input = inputs[order];
            var row = new StatementSchemeRow(
                scheme.Id,
                order,
                new StatementRowDefinition(
                    input.Code ?? string.Empty,
                    input.Label ?? string.Empty,
                    input.RowType ?? string.Empty,
                    input.Sign,
                    input.AccountPrefixes ?? [],
                    [.. (input.Formula ?? []).Select(o => new StatementFormulaOperand(o.Row ?? string.Empty, o.Sign))]));
            await rows.AddAsync(row, cancellationToken).ConfigureAwait(false);
            created.Add(row);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return StatementSchemeDto.From(scheme, created);
    }
}
