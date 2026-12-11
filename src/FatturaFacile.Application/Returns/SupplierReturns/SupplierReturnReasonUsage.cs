// <copyright file="SupplierReturnReasonUsage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;

namespace FatturaFacile.Application.Returns.SupplierReturns;

/// <summary>
/// Tells whether a return to the supplier uses a reason code, so a code in use is deactivated instead of deleted.
/// </summary>
/// <param name="returns">The supplier returns.</param>
public sealed class SupplierReturnReasonUsage(IRepository<SupplierReturn> returns) : IReasonCodeUsage
{
    /// <inheritdoc/>
    public Task<bool> IsInUseAsync(string code, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(code);
        return returns.AnyAsync(r => r.ReasonCode == code, cancellationToken);
    }
}
