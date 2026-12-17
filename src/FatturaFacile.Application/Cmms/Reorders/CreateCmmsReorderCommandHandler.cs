// <copyright file="CreateCmmsReorderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Cmms.Common;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Cmms.Reorders;

/// <summary>Handles <see cref="CreateCmmsReorderCommand"/>.</summary>
/// <param name="spareParts">The spare parts.</param>
/// <param name="desk">The reorder desk.</param>
public sealed class CreateCmmsReorderCommandHandler(IRepository<CmmsSparePart> spareParts, CmmsReorderDesk desk)
    : IRequestHandler<CreateCmmsReorderCommand, CmmsReorderRequestDto>
{
    /// <inheritdoc/>
    public Task<CmmsReorderRequestDto> Handle(CreateCmmsReorderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CmmsReorderRequestDto> HandleCoreAsync(CreateCmmsReorderCommand request, CancellationToken cancellationToken)
    {
        var part = await spareParts.GetByIdAsync(request.SparePartId!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw CmmsErrors.ReorderSparePartInvalid();
        var created = await desk.RequestAsync(part, request.Quantity!.Value, request.Notes, cancellationToken).ConfigureAwait(false);
        return await desk.DescribeAsync(created, cancellationToken).ConfigureAwait(false);
    }
}
