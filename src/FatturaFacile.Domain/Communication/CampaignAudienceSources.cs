// <copyright file="CampaignAudienceSources.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Communication;

/// <summary>Where the audience of a campaign comes from.</summary>
public static class CampaignAudienceSources
{
    /// <summary>The members of a CRM segment.</summary>
    public const string Segment = "segment";

    /// <summary>The recipient list of the campaign.</summary>
    public const string List = "list";
}
