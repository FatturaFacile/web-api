// <copyright file="ReceiptTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CertifiedMail;

/// <summary>
/// Legal proof receipts: PEC receipts (DPR 68/2005) and receipts of the Swiss recognized platforms.
/// </summary>
public static class ReceiptTypes
{
    /// <summary>PEC acceptance.</summary>
    public const string Acceptance = "accettazione";

    /// <summary>PEC non acceptance.</summary>
    public const string NonAcceptance = "non_accettazione";

    /// <summary>PEC taking charge.</summary>
    public const string TakenInCharge = "presa_in_carico";

    /// <summary>PEC delivery.</summary>
    public const string Delivered = "avvenuta_consegna";

    /// <summary>PEC missed delivery.</summary>
    public const string NotDelivered = "mancata_consegna";

    /// <summary>PEC virus detection.</summary>
    public const string VirusDetected = "rilevazione_virus";

    /// <summary>PEC notice of a delivery problem.</summary>
    public const string DeliveryWarning = "preavviso_errore_consegna";

    /// <summary>Platform dispatch receipt.</summary>
    public const string DispatchReceipt = "dispatch_receipt";

    /// <summary>Platform delivery receipt.</summary>
    public const string DeliveryReceipt = "delivery_receipt";

    /// <summary>Platform read receipt.</summary>
    public const string ReadReceipt = "read_receipt";

    /// <summary>Platform delivery failure.</summary>
    public const string DeliveryFailure = "delivery_failure";

    private static readonly string[] Deliveries = [Delivered, DeliveryReceipt];

    private static readonly string[] Acceptances = [Acceptance, DispatchReceipt];

    private static readonly string[] Failures = [NonAcceptance, NotDelivered, VirusDetected, DeliveryWarning, DeliveryFailure];

    private static readonly string[] All =
    [
        Acceptance, NonAcceptance, TakenInCharge, Delivered, NotDelivered, VirusDetected, DeliveryWarning,
        DispatchReceipt, DeliveryReceipt, ReadReceipt, DeliveryFailure,
    ];

    /// <summary>Whether the code is a receipt type.</summary>
    /// <param name="code">The code.</param>
    /// <returns>True when known.</returns>
    public static bool IsKnown(string? code) => code is not null && All.Contains(code, StringComparer.Ordinal);

    /// <summary>Whether the receipt proves the delivery.</summary>
    /// <param name="type">The type.</param>
    /// <returns>True for delivery receipts.</returns>
    public static bool IsDelivery(string type) => Deliveries.Contains(type, StringComparer.Ordinal);

    /// <summary>Whether the receipt proves the acceptance.</summary>
    /// <param name="type">The type.</param>
    /// <returns>True for acceptance receipts.</returns>
    public static bool IsAcceptance(string type) => Acceptances.Contains(type, StringComparer.Ordinal);

    /// <summary>Whether the receipt reports a failure.</summary>
    /// <param name="type">The type.</param>
    /// <returns>True for failures.</returns>
    public static bool IsFailure(string type) => Failures.Contains(type, StringComparer.Ordinal);

    /// <summary>The stage of the delivery chain, used to order receipts of the same instant.</summary>
    /// <param name="type">The type.</param>
    /// <returns>3 for outcomes, 1 for acceptance, 2 otherwise.</returns>
    public static int Stage(string type)
    {
        var outcome = IsDelivery(type) || IsFailure(type);
        var earlier = IsAcceptance(type) ? 1 : 2;
        return outcome ? 3 : earlier;
    }

    /// <summary>Maps the daticert.xml "tipo" attribute to a receipt type.</summary>
    /// <param name="daticertType">The attribute.</param>
    /// <returns>The receipt type, or null for a transport envelope.</returns>
    public static string? FromDaticert(string? daticertType) => daticertType?.Trim().ToUpperInvariant() switch
    {
        "ACCETTAZIONE" => Acceptance,
        "NON-ACCETTAZIONE" => NonAcceptance,
        "PRESA-IN-CARICO" => TakenInCharge,
        "AVVENUTA-CONSEGNA" => Delivered,
        "ERRORE-CONSEGNA" => NotDelivered,
        "PREAVVISO-ERRORE-CONSEGNA" => DeliveryWarning,
        "RILEVAZIONE-VIRUS" => VirusDetected,
        _ => null,
    };
}
