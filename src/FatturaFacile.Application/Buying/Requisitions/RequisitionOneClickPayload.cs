// <copyright file="RequisitionOneClickPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// The signed content of a one-click approval link. It binds the link to one approver, one action and one approval step of
/// one submission, so it stops working as soon as that step is decided.
/// </summary>
/// <param name="TenantId">The tenant.</param>
/// <param name="RequisitionId">The requisition.</param>
/// <param name="Level">The approval level.</param>
/// <param name="Submission">The submission instant in milliseconds.</param>
/// <param name="ApproverId">The approver.</param>
/// <param name="Action">"approve" or "reject".</param>
/// <param name="Channel">"email_one_click" or "push_one_click".</param>
/// <param name="ExpiresAt">The expiry, in Unix seconds.</param>
public sealed record RequisitionOneClickPayload(
    [property: JsonPropertyName("tid")] Guid TenantId,
    [property: JsonPropertyName("rid")] Guid RequisitionId,
    [property: JsonPropertyName("lvl")] int Level,
    [property: JsonPropertyName("sub")] long Submission,
    [property: JsonPropertyName("uid")] Guid ApproverId,
    [property: JsonPropertyName("act")] string Action,
    [property: JsonPropertyName("ch")] string Channel,
    [property: JsonPropertyName("exp")] long ExpiresAt)
{
    /// <summary>The channel of a link sent by email.</summary>
    public const string EmailChannel = "email_one_click";

    /// <summary>The channel of a link sent by push notification.</summary>
    public const string PushChannel = "push_one_click";

    /// <summary>
    /// The value that identifies a submission; milliseconds survive the precision of both database providers.
    /// </summary>
    /// <param name="submittedAt">When the requisition was submitted.</param>
    /// <returns>The value.</returns>
    public static long SubmissionOf(DateTime? submittedAt) => (submittedAt?.Ticks ?? 0L) / TimeSpan.TicksPerMillisecond;
}
