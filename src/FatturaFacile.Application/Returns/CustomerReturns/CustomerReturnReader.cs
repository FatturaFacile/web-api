// <copyright file="CustomerReturnReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;

namespace FatturaFacile.Application.Returns.CustomerReturns;

/// <summary>
/// Loads a customer return of the active company and builds its view.
/// </summary>
/// <param name="returns">The customer returns.</param>
/// <param name="assembler">The view builder.</param>
public sealed class CustomerReturnReader(IRepository<CustomerReturn> returns, CustomerReturnAssembler assembler)
{
    /// <summary>
    /// Gets a customer return, tracked by the unit of work.
    /// </summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The customer return.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The return does not exist in the company.</exception>
    public Task<CustomerReturn> RequireAsync(Guid id, CancellationToken cancellationToken) => RequireCoreAsync(id, cancellationToken);

    /// <summary>
    /// Builds the view of a customer return.
    /// </summary>
    /// <param name="customerReturn">The customer return.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public Task<CustomerReturnDto> ShowAsync(CustomerReturn customerReturn, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(customerReturn);
        return ShowCoreAsync(customerReturn, cancellationToken);
    }

    private async Task<CustomerReturn> RequireCoreAsync(Guid id, CancellationToken cancellationToken) =>
        await returns.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw ReturnsErrors.CustomerReturn();

    private async Task<CustomerReturnDto> ShowCoreAsync(CustomerReturn customerReturn, CancellationToken cancellationToken) =>
        (await assembler.BuildAsync([customerReturn], cancellationToken).ConfigureAwait(false))[0];
}
