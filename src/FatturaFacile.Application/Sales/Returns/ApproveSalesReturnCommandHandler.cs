// <copyright file="ApproveSalesReturnCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Returns;

/// <summary>
/// Handles <see cref="ApproveSalesReturnCommand"/> (Laravel "SalesReturnController::approve"): the return is found first (404),
/// then only a sales manager may authorise it (403).
/// </summary>
/// <param name="returns">The return repository.</param>
/// <param name="guard">The sales manager guard.</param>
/// <param name="transitions">The state transitions.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ApproveSalesReturnCommandHandler(
    IRepository<SalesReturn> returns,
    SalesManagerGuard guard,
    SalesReturnTransitions transitions,
    SalesReturnAssembler assembler,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ApproveSalesReturnCommand, SalesReturnDto>
{
    /// <inheritdoc/>
    public Task<SalesReturnDto> Handle(ApproveSalesReturnCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<SalesReturnDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var salesReturn = await returns.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(SalesReturn), id);
        await guard.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        await transitions.ApproveAsync(salesReturn, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await assembler.AssembleAsync(salesReturn, cancellationToken).ConfigureAwait(false);
    }
}
