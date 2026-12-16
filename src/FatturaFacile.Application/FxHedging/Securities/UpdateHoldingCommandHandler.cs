// <copyright file="UpdateHoldingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FxHedging.Securities;

/// <summary>Handles <see cref="UpdateHoldingCommand"/>.</summary>
/// <param name="writer">The position writer.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateHoldingCommandHandler(HoldingWriter writer, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<UpdateHoldingCommand, HoldingDto>
{
    /// <inheritdoc/>
    public Task<HoldingDto> Handle(UpdateHoldingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<HoldingDto> HandleCoreAsync(UpdateHoldingCommand request, CancellationToken cancellationToken)
    {
        var holding = await writer.UpdateAsync(request.Id, request, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<HoldingDto>(holding);
    }
}
