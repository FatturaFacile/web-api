// <copyright file="PecReceiptKinds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DebtCollection;

/// <summary>The kinds of receipt of a certified e-mail (PEC).</summary>
public static class PecReceiptKinds
{
    /// <summary>The acceptance receipt (ricevuta di accettazione).</summary>
    public const string Acceptance = "accettazione";

    /// <summary>The delivery receipt (ricevuta di consegna).</summary>
    public const string Delivery = "consegna";

    /// <summary>The failed delivery notice (mancata consegna).</summary>
    public const string DeliveryFailed = "mancata_consegna";

    /// <summary>The refused acceptance notice (non accettazione).</summary>
    public const string NotAccepted = "non_accettazione";
}
