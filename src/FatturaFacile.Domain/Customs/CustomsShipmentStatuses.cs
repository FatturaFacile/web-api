// <copyright file="CustomsShipmentStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Customs;

/// <summary>The states of a shipment request.</summary>
public static class CustomsShipmentStatuses
{
    /// <summary>Waiting for an answer.</summary>
    public const string Pending = "pending";

    /// <summary>Turned into a dossier.</summary>
    public const string Accepted = "accepted";

    /// <summary>Refused.</summary>
    public const string Refused = "refused";
}
