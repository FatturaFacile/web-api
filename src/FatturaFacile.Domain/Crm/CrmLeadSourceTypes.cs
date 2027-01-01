// <copyright file="CrmLeadSourceTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Crm;

/// <summary>The kinds of lead source; each one reads and signs its deliveries in its own way.</summary>
public static class CrmLeadSourceTypes
{
    /// <summary>A generic web form.</summary>
    public const string WebForm = "web_form";

    /// <summary>A WordPress form plugin.</summary>
    public const string WordPress = "wordpress";

    /// <summary>A Webflow form.</summary>
    public const string Webflow = "webflow";

    /// <summary>Meta (Facebook and Instagram) Lead Ads.</summary>
    public const string MetaLeadAds = "meta_lead_ads";

    /// <summary>LinkedIn Lead Gen Forms.</summary>
    public const string LinkedInLeadGen = "linkedin_lead_gen";

    /// <summary>Leads typed by hand.</summary>
    public const string Manual = "manual";

    /// <summary>Leads imported from a file.</summary>
    public const string Csv = "csv";

    /// <summary>Gets every kind.</summary>
    public static IReadOnlyList<string> All { get; } = [WebForm, WordPress, Webflow, MetaLeadAds, LinkedInLeadGen, Manual, Csv];
}
