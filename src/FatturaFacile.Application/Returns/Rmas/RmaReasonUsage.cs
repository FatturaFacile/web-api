// <copyright file="RmaReasonUsage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// Tells whether a return authorisation or one of its lines uses a reason code, so a code in use is deactivated instead of deleted.
/// </summary>
/// <param name="rmas">The return authorisations.</param>
/// <param name="lines">The lines of the return authorisations.</param>
public sealed class RmaReasonUsage(IRepository<Rma> rmas, IRepository<RmaLine> lines) : IReasonCodeUsage
{
    /// <inheritdoc/>
    public Task<bool> IsInUseAsync(string code, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(code);
        return IsInUseCoreAsync(code, cancellationToken);
    }

    private async Task<bool> IsInUseCoreAsync(string code, CancellationToken cancellationToken) =>
        await rmas.AnyAsync(r => r.ReasonCode == code, cancellationToken).ConfigureAwait(false)
        || await lines.AnyAsync(l => l.ReasonCode == code, cancellationToken).ConfigureAwait(false);
}
