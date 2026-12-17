// <copyright file="SignOffHash.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Domain.Plm;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>Fingerprints a decision so that a later change of the record can be noticed.</summary>
public static class SignOffHash
{
    /// <summary>Computes the SHA-256 of the parts.</summary>
    /// <param name="order">The order.</param>
    /// <param name="subject">The department or step.</param>
    /// <param name="userId">The user.</param>
    /// <param name="decision">The decision.</param>
    /// <param name="at">The time.</param>
    /// <returns>The lowercase hexadecimal fingerprint.</returns>
    public static string Compute(ChangeOrder order, string subject, Guid userId, string decision, DateTime at)
    {
        ArgumentNullException.ThrowIfNull(order);
        var text = string.Join('|', order.Id, order.Code, subject, userId, decision, at.ToString("O", CultureInfo.InvariantCulture));
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
    }
}
