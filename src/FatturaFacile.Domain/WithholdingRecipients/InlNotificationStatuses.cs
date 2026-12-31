// <copyright file="InlNotificationStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.WithholdingRecipients;

/// <summary>States of an INL preventive communication.</summary>
public static class InlNotificationStatuses
{
    /// <summary>Prepared, not sent.</summary>
    public const string Draft = "draft";

    /// <summary>Sent to the labour inspectorate.</summary>
    public const string Sent = "sent";

    /// <summary>Cancelled.</summary>
    public const string Cancelled = "cancelled";
}
