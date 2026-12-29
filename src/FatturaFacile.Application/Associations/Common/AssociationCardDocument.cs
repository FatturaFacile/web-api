// <copyright file="AssociationCardDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.Associations;

namespace FatturaFacile.Application.Associations.Common;

/// <summary>The digital card as a PDF, shared by the office and the member area.</summary>
public static class AssociationCardDocument
{
    /// <summary>Renders the card of a membership.</summary>
    /// <param name="memberName">The name of the person.</param>
    /// <param name="membership">The membership, with its card number.</param>
    /// <param name="typeName">The name of the type, when known.</param>
    /// <param name="yearName">The name of the year, when known.</param>
    /// <param name="qrPayload">The signed QR text, when the person has a QR.</param>
    /// <returns>The PDF.</returns>
    public static byte[] Render(string memberName, AssociationMembership membership, string? typeName, string? yearName, string? qrPayload)
    {
        ArgumentNullException.ThrowIfNull(membership);
        List<string> lines =
        [
            $"Member: {memberName}",
            $"Card Number: {membership.CardNumber}",
            $"Type: {typeName ?? "Standard"}",
            $"Year: {yearName ?? membership.ValidFrom.Year.ToString(CultureInfo.InvariantCulture)}",
            $"Valid From: {membership.ValidFrom.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}",
            $"Valid To: {membership.ValidTo.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}",
            $"Status: {membership.Status}",
            $"QR Payload: {qrPayload ?? "N/A"}",
        ];
        return SimplePdfWriter.Write("Membership Card", lines);
    }
}
