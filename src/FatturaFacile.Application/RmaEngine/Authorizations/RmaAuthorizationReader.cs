// <copyright file="RmaAuthorizationReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RmaEngine.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.RmaEngine;

namespace FatturaFacile.Application.RmaEngine.Authorizations;

/// <summary>
/// Loads a return of the engine and shows it with its lines, history and linked documents.
/// </summary>
/// <param name="rmas">The returns.</param>
/// <param name="assembler">The assembler of the views.</param>
public sealed class RmaAuthorizationReader(IRepository<RmaAuthorization> rmas, RmaAuthorizationAssembler assembler)
{
    /// <summary>
    /// Gets a tracked return, or fails when it does not exist.
    /// </summary>
    /// <param name="id">The return.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked return.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The return does not exist.</exception>
    public Task<RmaAuthorization> RequireAsync(Guid id, CancellationToken cancellationToken) => RequireCoreAsync(id, cancellationToken);

    /// <summary>
    /// Builds the detail view of a return.
    /// </summary>
    /// <param name="rma">The return.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view with its lines, history and documents.</returns>
    public Task<RmaAuthorizationDto> ShowAsync(RmaAuthorization rma, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rma);
        return ShowCoreAsync(rma, cancellationToken);
    }

    private async Task<RmaAuthorization> RequireCoreAsync(Guid id, CancellationToken cancellationToken) =>
        await rmas.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw RmaEngineErrors.Rma();

    private async Task<RmaAuthorizationDto> ShowCoreAsync(RmaAuthorization rma, CancellationToken cancellationToken) =>
        (await assembler.BuildAsync([rma], detailed: true, cancellationToken).ConfigureAwait(false))[0];
}
