// <copyright file="CustomerSatisfactionOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// Settings of the customer satisfaction surveys, section "CustomerSatisfaction".
/// </summary>
public sealed class CustomerSatisfactionOptions
{
    /// <summary>The configuration section.</summary>
    public const string SectionName = "CustomerSatisfaction";

    /// <summary>Gets or sets the public address of the API, used by the one-click and opt-out links.</summary>
    public string ApiUrl { get; set; } = "https://localhost:5001";

    /// <summary>Gets or sets the public landing page; null appends "/survey" to the address of the frontend.</summary>
    public string? LandingUrl { get; set; }

    /// <summary>Gets or sets the invitations one run sends per company.</summary>
    public int BatchSize { get; set; } = 200;

    /// <summary>Gets or sets the days a link stays valid after it was sent.</summary>
    public int LinkExpiryDays { get; set; } = 30;

    /// <summary>Gets or sets the largest voice note in kilobytes.</summary>
    public int VoiceMaxKb { get; set; } = 10240;

    /// <summary>Gets or sets the directory of the voice notes; App_Data/customer-satisfaction when empty.</summary>
    public string? VoiceDirectory { get; set; }
}
