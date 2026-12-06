// <copyright file="RejectSalesReturnCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Returns;

/// <summary>
/// Handles <see cref="RejectSalesReturnCommand"/> (Laravel "SalesReturnController::reject"): the return is found first (404),
/// then only a sales manager may refuse it (403).
/// </summary>
/// <param name="returns">The return repository.</param>
/// <param name="guard">The sales manager guard.</param>
/// <param name="transitions">The state transitions.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RejectSalesReturnCommandHandler(
    IRepository<SalesReturn> returns,
    SalesManagerGuard guard,
    SalesReturnTransitions transitions,
    SalesReturnAssembler assembler,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RejectSalesReturnCommand, SalesReturnDto>
{
    /// <inheritdoc/>
    public Task<SalesReturnDto> Handle(RejectSalesReturnCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SalesReturnDto> HandleCoreAsync(RejectSalesReturnCommand command, CancellationToken cancellationToken)
    {
        var salesReturn = await returns.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(SalesReturn), command.Id);
        await guard.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        await transitions.RejectAsync(salesReturn, command.Reason!, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await assembler.AssembleAsync(salesReturn, cancellationToken).ConfigureAwait(false);
    }
}
