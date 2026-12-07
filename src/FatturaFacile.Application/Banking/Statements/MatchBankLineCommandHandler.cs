// <copyright file="MatchBankLineCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// Handles <see cref="MatchBankLineCommand"/>: the line is booked as the payment of the invoice (and in the general ledger when
/// the bank ledger account is known). A line that is reconciled already, a direction that does not fit the invoice, a currency
/// mismatch or a line above the open amount (with the handling "none") is refused with 422.
/// </summary>
/// <param name="reconciler">The reconciler.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class MatchBankLineCommandHandler(BankLineReconciler reconciler, BankStatementAssembler assembler, IUnitOfWork unitOfWork)
    : IRequestHandler<MatchBankLineCommand, BankStatementLineDto>
{
    /// <inheritdoc/>
    public Task<BankStatementLineDto> Handle(MatchBankLineCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BankStatementLineDto> HandleCoreAsync(MatchBankLineCommand command, CancellationToken cancellationToken)
    {
        var handling = command.DifferenceHandling.Value ?? BankingVocabulary.DifferenceNone;
        var line = await reconciler.MatchAsync(command.LineId, command.InvoiceId.Value!.Value, handling, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return assembler.Map(line);
    }
}
