// <copyright file="EdecCustomsGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;

namespace FatturaFacile.Application.Customs.Gateways;

/// <summary>
/// The BAZG e-dec channel. Live transmission (SOAP with a client certificate) is not available: every submission is
/// refused, so that nothing is ever presented as sent.
/// </summary>
public sealed class EdecCustomsGateway : ICustomsGateway
{
    /// <inheritdoc/>
    public string Name => CustomsChannels.Edec;

    /// <inheritdoc/>
    public Task<CustomsSubmissionResult> SubmitAsync(string message, CancellationToken cancellationToken) =>
        Task.FromException<CustomsSubmissionResult>(CustomsErrors.ChannelUnavailable());
}
