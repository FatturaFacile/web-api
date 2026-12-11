// <copyright file="SupplierReturnReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;

namespace FatturaFacile.Application.Returns.SupplierReturns;

/// <summary>
/// Finds a return to the supplier of the company and builds its view.
/// </summary>
/// <param name="returns">The supplier returns.</param>
/// <param name="assembler">The assembler of the views.</param>
public sealed class SupplierReturnReader(IRepository<SupplierReturn> returns, SupplierReturnAssembler assembler)
{
    /// <summary>
    /// Finds a return.
    /// </summary>
    /// <param name="id">The return.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The return record.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The return does not exist in the company.</exception>
    public Task<SupplierReturn> RequireAsync(Guid id, CancellationToken cancellationToken) => RequireCoreAsync(id, cancellationToken);

    /// <summary>
    /// Builds the view of a return.
    /// </summary>
    /// <param name="supplierReturn">The return.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view with the lines.</returns>
    public Task<SupplierReturnDto> ShowAsync(SupplierReturn supplierReturn, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(supplierReturn);
        return ShowCoreAsync(supplierReturn, cancellationToken);
    }

    private async Task<SupplierReturn> RequireCoreAsync(Guid id, CancellationToken cancellationToken) =>
        await returns.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw ReturnsErrors.SupplierReturn();

    private async Task<SupplierReturnDto> ShowCoreAsync(SupplierReturn supplierReturn, CancellationToken cancellationToken) =>
        (await assembler.BuildAsync([supplierReturn], cancellationToken).ConfigureAwait(false))[0];
}
