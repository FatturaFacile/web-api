// <copyright file="ReportModules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Reports;

/// <summary>
/// The sections an ERP daily summary can contain (Laravel "NotificationPreference::MODULES").
/// </summary>
public static class ReportModules
{
    /// <summary>The key figures of the company.</summary>
    public const string Dashboard = "dashboard";

    /// <summary>Invoicing and collections.</summary>
    public const string Billing = "billing";

    /// <summary>Tax and payment deadlines.</summary>
    public const string Deadlines = "deadlines";

    /// <summary>Customer relationships.</summary>
    public const string Crm = "crm";

    /// <summary>Appointments.</summary>
    public const string Calendar = "calendar";

    /// <summary>Stock.</summary>
    public const string Inventory = "inventory";

    /// <summary>Support tickets.</summary>
    public const string Support = "support";

    /// <summary>News.</summary>
    public const string News = "news";

    /// <summary>Generated insights.</summary>
    public const string Insights = "insights";

    /// <summary>Gets every section, in the order of the report.</summary>
    public static IReadOnlyList<string> All { get; } = [Dashboard, Billing, Deadlines, Crm, Calendar, Inventory, Support, News, Insights];
}
