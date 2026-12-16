// <copyright file="CreateHoldingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FxHedging.Securities;

/// <summary>Handles <see cref="CreateHoldingCommand"/>.</summary>
/// <param name="writer">The position writer.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateHoldingCommandHandler(HoldingWriter writer, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<CreateHoldingCommand, HoldingDto>
{
    /// <inheritdoc/>
    public Task<HoldingDto> Handle(CreateHoldingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<HoldingDto> HandleCoreAsync(CreateHoldingCommand request, CancellationToken cancellationToken)
    {
        var holding = await writer.CreateAsync(request, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<HoldingDto>(holding);
    }
}
