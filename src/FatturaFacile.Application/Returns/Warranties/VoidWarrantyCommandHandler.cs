// <copyright file="VoidWarrantyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using MediatR;

namespace FatturaFacile.Application.Returns.Warranties;

/// <summary>
/// Handles <see cref="VoidWarrantyCommand"/> (Laravel "WarrantyService::void"): a void warranty covers nothing and cannot change.
/// </summary>
/// <param name="warranties">The warranties.</param>
/// <param name="assembler">The view builder.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class VoidWarrantyCommandHandler(IRepository<Warranty> warranties, WarrantyAssembler assembler, IUnitOfWork unitOfWork)
    : IRequestHandler<VoidWarrantyCommand, WarrantyDto>
{
    /// <inheritdoc/>
    public Task<WarrantyDto> Handle(VoidWarrantyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WarrantyDto> HandleCoreAsync(VoidWarrantyCommand command, CancellationToken cancellationToken)
    {
        var warranty = await warranties.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw ReturnsErrors.Warranty();
        if (warranty.IsVoid)
        {
            throw ReturnsErrors.VoidLocked();
        }

        warranty.Void(command.Reason.Value!);
        warranties.Update(warranty);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await assembler.BuildAsync([warranty], cancellationToken).ConfigureAwait(false))[0];
    }
}
