// <copyright file="EbillEventSources.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SwissEbill;

/// <summary>
/// Who caused an event of a transmission.
/// </summary>
public static class EbillEventSources
{
    /// <summary>The application itself.</summary>
    public const string System = "system";

    /// <summary>A user.</summary>
    public const string User = "user";

    /// <summary>A webhook of the gateway.</summary>
    public const string GatewayWebhook = "gateway_webhook";
}
