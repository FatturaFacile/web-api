// <copyright file="SandboxCustomsGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;

namespace FatturaFacile.Application.Customs.Gateways;

/// <summary>
/// The simulator behind the Passar and AIDA channels: it accepts a declaration that holds a payload and answers with a
/// well-formed but simulated movement reference number. Nothing leaves the application.
/// </summary>
/// <param name="name">The channel.</param>
/// <param name="country">The country letters of the simulated number.</param>
/// <param name="year">The year of the simulated number.</param>
public sealed class SandboxCustomsGateway(string name, string country, int year) : ICustomsGateway
{
    /// <inheritdoc/>
    public string Name { get; } = name;

    /// <inheritdoc/>
    public Task<CustomsSubmissionResult> SubmitAsync(string message, CancellationToken cancellationToken)
    {
        var result = string.IsNullOrWhiteSpace(message)
            ? new CustomsSubmissionResult(IsAccepted: false, message ?? string.Empty, RejectionReason: "The payload is empty.")
            : new CustomsSubmissionResult(IsAccepted: true, message, Mrn.Simulated(country, year), Version: 1);
        return Task.FromResult(result);
    }
}
