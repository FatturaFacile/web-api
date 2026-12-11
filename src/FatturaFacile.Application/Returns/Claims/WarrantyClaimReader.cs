// <copyright file="WarrantyClaimReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;

namespace FatturaFacile.Application.Returns.Claims;

/// <summary>
/// Finds a warranty claim of the company and builds its view.
/// </summary>
/// <param name="claims">The warranty claims.</param>
/// <param name="assembler">The assembler of the views.</param>
public sealed class WarrantyClaimReader(IRepository<WarrantyClaim> claims, WarrantyClaimAssembler assembler)
{
    /// <summary>
    /// Finds a claim.
    /// </summary>
    /// <param name="id">The claim.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The claim record.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The claim does not exist in the company.</exception>
    public Task<WarrantyClaim> RequireAsync(Guid id, CancellationToken cancellationToken) => RequireCoreAsync(id, cancellationToken);

    /// <summary>
    /// Builds the view of a claim.
    /// </summary>
    /// <param name="claim">The claim.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public Task<WarrantyClaimDto> ShowAsync(WarrantyClaim claim, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(claim);
        return ShowCoreAsync(claim, cancellationToken);
    }

    private async Task<WarrantyClaim> RequireCoreAsync(Guid id, CancellationToken cancellationToken) =>
        await claims.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw ReturnsErrors.Claim();

    private async Task<WarrantyClaimDto> ShowCoreAsync(WarrantyClaim claim, CancellationToken cancellationToken) =>
        (await assembler.BuildAsync([claim], cancellationToken).ConfigureAwait(false))[0];
}
