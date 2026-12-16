// <copyright file="CreateCashPoolCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FxHedging.CashPools;

/// <summary>Handles <see cref="CreateCashPoolCommand"/>.</summary>
/// <param name="writer">The pool writer.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateCashPoolCommandHandler(CashPoolWriter writer, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<CreateCashPoolCommand, CashPoolDto>
{
    /// <inheritdoc/>
    public Task<CashPoolDto> Handle(CreateCashPoolCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CashPoolDto> HandleCoreAsync(CreateCashPoolCommand request, CancellationToken cancellationToken)
    {
        var pool = await writer.CreateAsync(request, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<CashPoolDto>(pool);
    }
}
