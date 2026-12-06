// <copyright file="CreateDropshipmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Dropshipments;

/// <summary>
/// Places the supplier order of a dropship sales order (Laravel policy "create": every member with write access).
/// </summary>
/// <param name="creator">The creator of the order and the dropshipment.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateDropshipmentCommandHandler(
    DropshipmentCreator creator,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateDropshipmentCommand, DropshipmentDto>
{
    /// <inheritdoc/>
    public Task<DropshipmentDto> Handle(CreateDropshipmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DropshipmentDto> HandleCoreAsync(CreateDropshipmentCommand request, CancellationToken cancellationToken)
    {
        var dropship = await creator.CreateAsync(request.Input, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return DropshipmentPresenter.Map(dropship);
    }
}
