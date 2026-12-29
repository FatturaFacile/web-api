// <copyright file="CampaignListInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>A recipient list sent by a client.</summary>
public sealed class CampaignListInput
{
    /// <summary>Gets the CSV text or the cells copied from a spreadsheet.</summary>
    public string? Text { get; init; }

    /// <summary>Gets the field of the address; detected when omitted.</summary>
    public string? EmailColumn { get; init; }
}
