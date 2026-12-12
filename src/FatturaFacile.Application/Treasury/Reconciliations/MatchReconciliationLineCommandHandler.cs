// <copyright file="MatchReconciliationLineCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Banking.Statements;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.Reconciliations;

/// <summary>
/// Handles <see cref="MatchReconciliationLineCommand"/> (Laravel "BankReconciliationService::matchManually"): a line that is not reconciled is
/// matched by a person, and its statement takes the reconciliation status its lines add up to.
/// </summary>
/// <param name="repositories">The repositories.</param>
/// <param name="assembler">The DTO assembler of the statement lines.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class MatchReconciliationLineCommandHandler(ReconciliationRepositories repositories, BankStatementAssembler assembler, ICurrentUserService currentUser, IUnitOfWork unitOfWork)
    : IRequestHandler<MatchReconciliationLineCommand, BankStatementLineDto>
{
    /// <summary>The confidence of a match by a person.</summary>
    public const decimal ManualConfidence = 100m;

    /// <inheritdoc/>
    public Task<BankStatementLineDto> Handle(MatchReconciliationLineCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BankStatementLineDto> HandleCoreAsync(MatchReconciliationLineCommand command, CancellationToken cancellationToken)
    {
        var line = await repositories.Lines.GetByIdAsync(command.LineId, cancellationToken).ConfigureAwait(false)
            ?? throw ReconciliationErrors.LineNotFound();
        if (line.Reconciled)
        {
            throw ReconciliationErrors.LineAlreadyReconciled();
        }

        var amount = Math.Round(command.AllocatedAmount.Value ?? line.Amount, 2, MidpointRounding.AwayFromZero);
        var entityId = command.MatchedEntityId.Value!.Value;
        var type = command.MatchedEntityType.Value!;
        await repositories.Matches.AddAsync(new ReconciliationMatch(command.BankReconciliationId.Value!.Value, line.Id, type, entityId, ReconciliationMatch.Manual, amount, ManualConfidence, currentUser.UserId), cancellationToken).ConfigureAwait(false);
        line.MatchEntity(type, entityId, Math.Abs(amount));
        repositories.Lines.Update(line);
        var statement = await repositories.Statements.GetByIdAsync(line.BankStatementId, cancellationToken).ConfigureAwait(false);
        if (statement is not null)
        {
            var stored = await repositories.Lines.ListAsync(l => l.BankStatementId == statement.Id, cancellationToken).ConfigureAwait(false);
            statement.ApplyReconciliation(stored.Count(l => l.Reconciled || l.Id == line.Id));
            repositories.Statements.Update(statement);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return assembler.Map(line);
    }
}
