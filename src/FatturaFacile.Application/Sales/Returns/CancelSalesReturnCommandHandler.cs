// <copyright file="CancelSalesReturnCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Returns;

/// <summary>
/// Handles <see cref="CancelSalesReturnCommand"/> (Laravel "SalesReturnController::cancel").
/// </summary>
/// <param name="returns">The return repository.</param>
/// <param name="transitions">The state transitions.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CancelSalesReturnCommandHandler(
    IRepository<SalesReturn> returns,
    SalesReturnTransitions transitions,
    SalesReturnAssembler assembler,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CancelSalesReturnCommand, SalesReturnDto>
{
    /// <inheritdoc/>
    public Task<SalesReturnDto> Handle(CancelSalesReturnCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<SalesReturnDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var salesReturn = await returns.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(SalesReturn), id);
        await transitions.CancelAsync(salesReturn, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await assembler.AssembleAsync(salesReturn, cancellationToken).ConfigureAwait(false);
    }
}
