// <copyright file="RfqLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// The log messages of the RFQ module (the portal token never appears in a message).
/// </summary>
internal static partial class RfqLog
{
    [LoggerMessage(EventId = 2000, Level = LogLevel.Warning, Message = "The {Kind} notice of RFQ {RfqId} for supplier {SupplierId} could not be delivered")]
    public static partial void NoticeFailed(ILogger logger, Exception exception, RfqNoticeKind kind, Guid rfqId, Guid supplierId);

    [LoggerMessage(EventId = 2001, Level = LogLevel.Information, Message = "The {Kind} notice of RFQ {RfqId} was skipped: supplier {SupplierId} has no e-mail address")]
    public static partial void NoticeSkipped(ILogger logger, RfqNoticeKind kind, Guid rfqId, Guid supplierId);
}
