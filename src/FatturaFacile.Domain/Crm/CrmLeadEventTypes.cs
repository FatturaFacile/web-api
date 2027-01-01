// <copyright file="CrmLeadEventTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Crm;

/// <summary>The behaviour a lead can show.</summary>
public static class CrmLeadEventTypes
{
    /// <summary>An email was opened.</summary>
    public const string EmailOpened = "email_opened";

    /// <summary>A link was clicked.</summary>
    public const string LinkClicked = "link_clicked";

    /// <summary>A catalog was downloaded.</summary>
    public const string CatalogDownloaded = "catalog_downloaded";

    /// <summary>The site was visited.</summary>
    public const string SiteVisit = "site_visit";

    /// <summary>A form was submitted.</summary>
    public const string FormSubmitted = "form_submitted";

    /// <summary>A call was made.</summary>
    public const string CallMade = "call_made";

    /// <summary>Anything else.</summary>
    public const string Custom = "custom";

    /// <summary>Gets every type.</summary>
    public static IReadOnlyList<string> All { get; } = [EmailOpened, LinkClicked, CatalogDownloaded, SiteVisit, FormSubmitted, CallMade, Custom];
}
