// <copyright file="CategorizeBankLineCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// Handles <see cref="CategorizeBankLineCommand"/>: the line is filed under the category and, when its ledger account and the
/// bank ledger account are known, booked in the general ledger. A line that is reconciled already is refused with 422.
/// </summary>
/// <param name="reconciler">The reconciler.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CategorizeBankLineCommandHandler(BankLineReconciler reconciler, BankStatementAssembler assembler, IUnitOfWork unitOfWork)
    : IRequestHandler<CategorizeBankLineCommand, BankStatementLineDto>
{
    /// <inheritdoc/>
    public Task<BankStatementLineDto> Handle(CategorizeBankLineCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BankStatementLineDto> HandleCoreAsync(CategorizeBankLineCommand command, CancellationToken cancellationToken)
    {
        var line = await reconciler.CategorizeAsync(command.LineId, command.Category.Value!, command.LedgerAccountCode.Value, command.Notes.Value, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return assembler.Map(line);
    }
}
