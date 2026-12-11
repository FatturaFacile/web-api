// <copyright file="IReasonCodeUsage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Returns.Common;

/// <summary>
/// Tells whether a record of the returns module uses a reason code. Every slice that stores a reason code (customer returns,
/// RMAs, supplier returns) registers one, so a code in use is deactivated instead of deleted.
/// </summary>
public interface IReasonCodeUsage
{
    /// <summary>
    /// Determines whether a record of the active company uses the reason code.
    /// </summary>
    /// <param name="code">The reason code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the code is in use.</returns>
    public Task<bool> IsInUseAsync(string code, CancellationToken cancellationToken);
}
