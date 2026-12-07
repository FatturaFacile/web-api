// <copyright file="UnmatchBankLineCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// Handles <see cref="UnmatchBankLineCommand"/>: the line is open again; a line that is not reconciled is returned unchanged.
/// </summary>
/// <param name="reconciler">The reconciler.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UnmatchBankLineCommandHandler(BankLineReconciler reconciler, BankStatementAssembler assembler, IUnitOfWork unitOfWork)
    : IRequestHandler<UnmatchBankLineCommand, BankStatementLineDto>
{
    /// <inheritdoc/>
    public Task<BankStatementLineDto> Handle(UnmatchBankLineCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.LineId, cancellationToken);
    }

    private async Task<BankStatementLineDto> HandleCoreAsync(Guid lineId, CancellationToken cancellationToken)
    {
        var line = await reconciler.UnmatchAsync(lineId, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return assembler.Map(line);
    }
}
