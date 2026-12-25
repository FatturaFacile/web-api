// <copyright file="GetCustomsImportBillQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Customs.ImportBills;

/// <summary>Handles <see cref="GetCustomsImportBillQuery"/>.</summary>
/// <param name="store">The bills.</param>
public sealed class GetCustomsImportBillQueryHandler(CustomsImportBillStore store) : IRequestHandler<GetCustomsImportBillQuery, CustomsImportBillDto>
{
    /// <inheritdoc/>
    public Task<CustomsImportBillDto> Handle(GetCustomsImportBillQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomsImportBillDto> HandleCoreAsync(GetCustomsImportBillQuery request, CancellationToken cancellationToken) =>
        store.Present(await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false));
}
