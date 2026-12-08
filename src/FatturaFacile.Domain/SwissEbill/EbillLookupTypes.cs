// <copyright file="EbillLookupTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SwissEbill;

/// <summary>
/// The identifiers the participant directory can be asked with.
/// </summary>
public static class EbillLookupTypes
{
    /// <summary>The Swiss enterprise identification number.</summary>
    public const string Uid = "uid";

    /// <summary>The eBill participant id.</summary>
    public const string ParticipantId = "participant_id";

    /// <summary>An IBAN or QR-IBAN.</summary>
    public const string Iban = "iban";

    /// <summary>An email address.</summary>
    public const string Email = "email";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Uid, ParticipantId, Iban, Email];
}
