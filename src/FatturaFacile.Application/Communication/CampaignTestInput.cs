// <copyright file="CampaignTestInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>Which recipient the test message is written for.</summary>
public sealed class CampaignTestInput
{
    /// <summary>Gets the position of the recipient, from zero.</summary>
    public int Position { get; init; }
}
