// <copyright file="RfqNoticeKind.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// The notices sent to the invited suppliers (Laravel "RfqInvitationMail", "RfqDeadlineExtendedMail", "RfqCancelledMail",
/// "RfqAwardNotificationMail" and "RfqRegretNotificationMail").
/// </summary>
public enum RfqNoticeKind
{
    /// <summary>
    /// The invitation to bid, with the personal portal link.
    /// </summary>
    Invitation = 0,

    /// <summary>
    /// The submission deadline was extended.
    /// </summary>
    DeadlineExtended = 1,

    /// <summary>
    /// The RFQ was cancelled.
    /// </summary>
    Cancelled = 2,

    /// <summary>
    /// The supplier won all or part of the RFQ.
    /// </summary>
    Awarded = 3,

    /// <summary>
    /// The supplier did not win.
    /// </summary>
    Regret = 4,
}
