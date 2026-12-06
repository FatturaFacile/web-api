// <copyright file="GetPaymentImportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.PaymentImports;

/// <summary>
/// Handles <see cref="GetPaymentImportQuery"/>.
/// </summary>
/// <param name="imports">The import repository.</param>
/// <param name="assembler">The DTO assembler.</param>
public sealed class GetPaymentImportQueryHandler(IRepository<PaymentImport> imports, PaymentImportAssembler assembler)
    : IRequestHandler<GetPaymentImportQuery, PaymentImportDto>
{
    /// <inheritdoc/>
    public Task<PaymentImportDto> Handle(GetPaymentImportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<PaymentImportDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var paymentImport = await imports.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PaymentImport), id);
        return await assembler.AssembleAsync(paymentImport, cancellationToken).ConfigureAwait(false);
    }
}
