// <copyright file="ReconcileBankStatementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Academy.Missions;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// Handles <see cref="ReconcileBankStatementCommand"/>: the open lines that name one open invoice are booked, the others are filed
/// under the first reconciliation rule that applies, and the rest keeps an exception code.
/// </summary>
/// <param name="statements">The statement repository.</param>
/// <param name="reconciler">The reconciler.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="academy">The Academy ERP event publisher.</param>
public sealed class ReconcileBankStatementCommandHandler(
    IRepository<BankStatement> statements,
    BankLineReconciler reconciler,
    BankStatementAssembler assembler,
    IUnitOfWork unitOfWork,
    IAcademyErpEventPublisher academy)
    : IRequestHandler<ReconcileBankStatementCommand, BankStatementDto>
{
    /// <inheritdoc/>
    public Task<BankStatementDto> Handle(ReconcileBankStatementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<BankStatementDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var statement = await statements.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(BankStatement), id);
        _ = await reconciler.ReconcileStatementAsync(id, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await academy.PublishAsync(
            AcademyErpEvents.BankReconciliationCompleted,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["bank_statement_id"] = statement.Id },
            cancellationToken).ConfigureAwait(false);
        return await assembler.AssembleAsync(statement, cancellationToken).ConfigureAwait(false);
    }
}
