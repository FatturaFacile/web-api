// <copyright file="CreateSupplierTermCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Registers a cash-discount agreement (Laravel "SupplierTermService::create").
/// </summary>
/// <param name="writer">The agreement writer.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateSupplierTermCommandHandler(SupplierTermWriter writer, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateSupplierTermCommand, SupplierTermDto>
{
    /// <inheritdoc />
    public Task<SupplierTermDto> Handle(CreateSupplierTermCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SupplierTermDto> HandleCoreAsync(CreateSupplierTermCommand request, CancellationToken cancellationToken)
    {
        var term = await writer.CreateAsync(request.Input, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return SupplierTermPresenter.Map(term);
    }
}
