// <copyright file="ICustomsGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.Gateways;

/// <summary>A way to hand a declaration over to customs.</summary>
public interface ICustomsGateway
{
    /// <summary>Gets the channel, stored on declarations and messages.</summary>
    public string Name { get; }

    /// <summary>Hands a declaration message over to customs.</summary>
    /// <param name="message">The message.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer.</returns>
    public Task<CustomsSubmissionResult> SubmitAsync(string message, CancellationToken cancellationToken);
}
