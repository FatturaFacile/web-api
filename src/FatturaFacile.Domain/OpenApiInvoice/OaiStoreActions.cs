// <copyright file="OaiStoreActions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.OpenApiInvoice;

/// <summary>The actions a store supports.</summary>
public static class OaiStoreActions
{
    /// <summary>Closes the store.</summary>
    public const string Close = "close";

    /// <summary>Reports an outage of the PEM.</summary>
    public const string EmergencyReport = "emergency-report";

    /// <summary>Tells a period without connection.</summary>
    public const string OfflineCommunication = "offline-communication";

    /// <summary>Tells a period without activity.</summary>
    public const string InactivityCommunication = "inactivity-communication";

    /// <summary>The route constraint matching the actions.</summary>
    public const string Pattern = "^(" + Close + "|" + EmergencyReport + "|" + OfflineCommunication + "|" + InactivityCommunication + ")$";
}
