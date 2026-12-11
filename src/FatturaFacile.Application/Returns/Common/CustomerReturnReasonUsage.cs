// <copyright file="CustomerReturnReasonUsage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;

namespace FatturaFacile.Application.Returns.Common;

/// <summary>
/// Tells whether a customer return or one of its lines uses a reason code, so a code in use is deactivated instead of deleted.
/// </summary>
/// <param name="returns">The customer returns.</param>
/// <param name="lines">The lines of the customer returns.</param>
public sealed class CustomerReturnReasonUsage(IRepository<CustomerReturn> returns, IRepository<CustomerReturnLine> lines) : IReasonCodeUsage
{
    /// <inheritdoc/>
    public Task<bool> IsInUseAsync(string code, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(code);
        return IsInUseCoreAsync(code, cancellationToken);
    }

    private async Task<bool> IsInUseCoreAsync(string code, CancellationToken cancellationToken) =>
        await returns.AnyAsync(r => r.ReasonCode == code, cancellationToken).ConfigureAwait(false)
        || await lines.AnyAsync(l => l.ReasonCode == code, cancellationToken).ConfigureAwait(false);
}
