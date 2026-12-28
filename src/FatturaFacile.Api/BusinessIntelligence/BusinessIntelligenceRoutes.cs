// <copyright file="BusinessIntelligenceRoutes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.BusinessIntelligence;

/// <summary>Route constants of the business intelligence endpoints.</summary>
public static class BusinessIntelligenceRoutes
{
    /// <summary>The route prefix.</summary>
    public const string Root = "api/v{version:apiVersion}/business-intelligence";

    /// <summary>The module that gates the endpoints.</summary>
    public const string Module = "business_intelligence";

    /// <summary>The prefix of the message keys.</summary>
    public const string Messages = "bi.message.";
}
