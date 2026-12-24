// <copyright file="LocalCustomsGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;

namespace FatturaFacile.Application.Customs.Gateways;

/// <summary>
/// The offline channel: nothing reaches customs. Its reference starts with LOCAL so that it can never be mistaken for a
/// real movement reference number.
/// </summary>
public sealed class LocalCustomsGateway : ICustomsGateway
{
    private const int SuffixLength = 16;

    /// <inheritdoc/>
    public string Name => Domain.Customs.CustomsChannels.Local;

    /// <inheritdoc/>
    public Task<CustomsSubmissionResult> SubmitAsync(string message, CancellationToken cancellationToken) =>
        Task.FromResult(new CustomsSubmissionResult(IsAccepted: true, message, "LOCAL" + RandomNumberGenerator.GetHexString(SuffixLength), Version: 1));
}
