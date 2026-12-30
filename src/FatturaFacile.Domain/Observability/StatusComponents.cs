// <copyright file="StatusComponents.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Observability;

/// <summary>The core components of the SLO report and the public status page.</summary>
public static class StatusComponents
{
    /// <summary>The API.</summary>
    public const string CoreApi = "core_api";

    /// <summary>Electronic invoicing.</summary>
    public const string ElectronicInvoicing = "electronic_invoicing";

    /// <summary>Sign-in.</summary>
    public const string Authentication = "authentication";

    /// <summary>The background workers.</summary>
    public const string BackgroundWorkers = "background_workers";

    /// <summary>The database.</summary>
    public const string Database = "database";

    /// <summary>The longest component.</summary>
    public const int MaxLength = 40;

    /// <summary>Gets every component.</summary>
    public static IReadOnlyList<string> All { get; } = [CoreApi, ElectronicInvoicing, Authentication, BackgroundWorkers, Database];
}
