// <copyright file="OmniInboundKinds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>What a provider callback can report.</summary>
public static class OmniInboundKinds
{
    /// <summary>A delivery receipt.</summary>
    public const string Status = "status";

    /// <summary>A text of the customer.</summary>
    public const string Message = "message";

    /// <summary>A tap on an interactive button.</summary>
    public const string Button = "button";
}
