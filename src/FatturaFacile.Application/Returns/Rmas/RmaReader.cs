// <copyright file="RmaReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// Finds a return authorisation of the company and builds its view.
/// </summary>
/// <param name="rmas">The return authorisations.</param>
/// <param name="assembler">The assembler of the views.</param>
public sealed class RmaReader(IRepository<Rma> rmas, RmaAssembler assembler)
{
    /// <summary>
    /// Finds a return authorisation.
    /// </summary>
    /// <param name="id">The return.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The return authorisation record.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The return does not exist in the company.</exception>
    public Task<Rma> RequireAsync(Guid id, CancellationToken cancellationToken) => RequireCoreAsync(id, cancellationToken);

    /// <summary>
    /// Builds the view of a return authorisation.
    /// </summary>
    /// <param name="rma">The return.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view with the lines.</returns>
    public Task<RmaDto> ShowAsync(Rma rma, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rma);
        return ShowCoreAsync(rma, cancellationToken);
    }

    private async Task<Rma> RequireCoreAsync(Guid id, CancellationToken cancellationToken) =>
        await rmas.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw ReturnsErrors.Rma();

    private async Task<RmaDto> ShowCoreAsync(Rma rma, CancellationToken cancellationToken) =>
        (await assembler.BuildAsync([rma], cancellationToken).ConfigureAwait(false))[0];
}
