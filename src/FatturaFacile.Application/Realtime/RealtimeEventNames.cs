// <copyright file="RealtimeEventNames.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Realtime;

/// <summary>
/// The names of the hub methods the SPA listens to (the realtime contract; never rename without a client change).
/// </summary>
public static class RealtimeEventNames
{
    /// <summary>
    /// The unread counter or the list of the notifications of one user changed (group "user:{userId}").
    /// </summary>
    public const string NotificationsChanged = "NotificationsChanged";

    /// <summary>
    /// Tenant translation overrides changed (group "tenant:{tenantId}").
    /// </summary>
    public const string TranslationsUpdated = "TranslationsUpdated";

    /// <summary>
    /// An opportunity of the sales pipeline board changed (group "tenant:{tenantId}").
    /// </summary>
    public const string SalesPipelineChanged = "SalesPipelineChanged";

    /// <summary>
    /// A document of the OCR inbox is ready or failed (group "tenant:{tenantId}").
    /// </summary>
    public const string OcrInboxChanged = "OcrInboxChanged";
}
