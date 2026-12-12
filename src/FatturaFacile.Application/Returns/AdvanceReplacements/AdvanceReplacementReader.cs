// <copyright file="AdvanceReplacementReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;

namespace FatturaFacile.Application.Returns.AdvanceReplacements;

/// <summary>
/// Finds an advance replacement of the company and builds its view.
/// </summary>
/// <param name="replacements">The advance replacements.</param>
/// <param name="assembler">The assembler of the views.</param>
public sealed class AdvanceReplacementReader(IRepository<AdvanceReplacement> replacements, AdvanceReplacementAssembler assembler)
{
    /// <summary>
    /// Finds an advance replacement.
    /// </summary>
    /// <param name="id">The advance replacement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The advance replacement record.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The advance replacement does not exist in the company.</exception>
    public Task<AdvanceReplacement> RequireAsync(Guid id, CancellationToken cancellationToken) => RequireCoreAsync(id, cancellationToken);

    /// <summary>
    /// Builds the view of an advance replacement.
    /// </summary>
    /// <param name="replacement">The advance replacement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public Task<AdvanceReplacementDto> ShowAsync(AdvanceReplacement replacement, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(replacement);
        return ShowCoreAsync(replacement, cancellationToken);
    }

    private async Task<AdvanceReplacement> RequireCoreAsync(Guid id, CancellationToken cancellationToken) =>
        await replacements.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw ReturnsErrors.AdvanceReplacement();

    private async Task<AdvanceReplacementDto> ShowCoreAsync(AdvanceReplacement replacement, CancellationToken cancellationToken) =>
        (await assembler.BuildAsync([replacement], cancellationToken).ConfigureAwait(false))[0];
}
