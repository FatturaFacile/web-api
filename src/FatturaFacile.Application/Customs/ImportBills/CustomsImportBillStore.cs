// <copyright file="CustomsImportBillStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Customs.ImportBills;

/// <summary>Finds and presents the import bills of the company.</summary>
/// <param name="bills">The bills.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CustomsImportBillStore(IRepository<CustomsImportBill> bills, IMapper mapper)
{
    /// <summary>Gets a tracked bill.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bill.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The bill does not exist in the company.</exception>
    public async Task<CustomsImportBill> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await bills.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is { IsDeleted: false } found
            ? found
            : throw CustomsErrors.ImportBillNotFound();

    /// <summary>Presents a bill.</summary>
    /// <param name="bill">The bill.</param>
    /// <returns>The presentation.</returns>
    public CustomsImportBillDto Present(CustomsImportBill bill) => mapper.Map<CustomsImportBillDto>(bill);
}
