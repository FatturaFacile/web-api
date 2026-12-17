// <copyright file="UpdateCmmsPlanCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Cmms.Plans;

/// <summary>Handles <see cref="UpdateCmmsPlanCommand"/>.</summary>
/// <param name="writer">The plan writer.</param>
/// <param name="book">The plan reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateCmmsPlanCommandHandler(CmmsPlanWriter writer, CmmsPlanBook book, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateCmmsPlanCommand, CmmsPlanDto>
{
    /// <inheritdoc/>
    public Task<CmmsPlanDto> Handle(UpdateCmmsPlanCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CmmsPlanDto> HandleCoreAsync(UpdateCmmsPlanCommand request, CancellationToken cancellationToken)
    {
        var plan = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var detail = await book.DetailAsync(plan, cancellationToken).ConfigureAwait(false);
        await writer.ApplyAsync(plan, detail, request, isNew: false, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(plan, cancellationToken).ConfigureAwait(false);
    }
}
