// <copyright file="ReportDeliveryStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Reports;

/// <summary>
/// The states of a scheduled report delivery.
/// </summary>
public static class ReportDeliveryStatuses
{
    /// <summary>Waiting to be sent.</summary>
    public const string Queued = "queued";

    /// <summary>Handed to the mail provider.</summary>
    public const string Sent = "sent";

    /// <summary>Opened by the recipient.</summary>
    public const string Opened = "opened";

    /// <summary>A link was followed by the recipient.</summary>
    public const string Clicked = "clicked";

    /// <summary>The provider refused it.</summary>
    public const string Failed = "failed";

    /// <summary>The report could not be built.</summary>
    public const string GenerationFailed = "generation_failed";
}
