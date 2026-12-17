// <copyright file="ICmmsReorderNotifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Cmms.Reorders;

/// <summary>Delivers the notifications of the reorder requests; a transport failure must not fail the request.</summary>
public interface ICmmsReorderNotifier
{
    /// <summary>Delivers one notification.</summary>
    /// <param name="notice">The notification.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>A task.</returns>
    public Task NotifyAsync(CmmsReorderNotice notice, CancellationToken cancellationToken);
}
