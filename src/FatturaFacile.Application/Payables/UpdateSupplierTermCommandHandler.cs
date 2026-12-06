// <copyright file="UpdateSupplierTermCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Changes a cash-discount agreement (Laravel "SupplierTermService::update").
/// </summary>
/// <param name="writer">The agreement writer.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateSupplierTermCommandHandler(SupplierTermWriter writer, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateSupplierTermCommand, SupplierTermDto>
{
    /// <inheritdoc />
    public Task<SupplierTermDto> Handle(UpdateSupplierTermCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SupplierTermDto> HandleCoreAsync(UpdateSupplierTermCommand request, CancellationToken cancellationToken)
    {
        var term = await writer.UpdateAsync(request.Id, request.Input, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return SupplierTermPresenter.Map(term);
    }
}
