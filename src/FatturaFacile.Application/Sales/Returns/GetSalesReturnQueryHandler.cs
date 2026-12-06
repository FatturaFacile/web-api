// <copyright file="GetSalesReturnQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Returns;

/// <summary>
/// Handles <see cref="GetSalesReturnQuery"/>.
/// </summary>
/// <param name="returns">The return repository.</param>
/// <param name="assembler">The DTO assembler.</param>
public sealed class GetSalesReturnQueryHandler(IRepository<SalesReturn> returns, SalesReturnAssembler assembler)
    : IRequestHandler<GetSalesReturnQuery, SalesReturnDto>
{
    /// <inheritdoc/>
    public Task<SalesReturnDto> Handle(GetSalesReturnQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<SalesReturnDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var salesReturn = await returns.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(SalesReturn), id);
        return await assembler.AssembleAsync(salesReturn, cancellationToken).ConfigureAwait(false);
    }
}
