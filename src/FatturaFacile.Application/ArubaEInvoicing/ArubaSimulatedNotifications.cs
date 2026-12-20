// <copyright file="ArubaSimulatedNotifications.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Xml.Linq;
using FatturaFacile.Domain.ArubaEInvoicing;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Builds the notifications the simulator makes the SDI send.</summary>
public static class ArubaSimulatedNotifications
{
    private const string SignedExtension = ".p7m";

    /// <summary>Builds a notification of an invoice; an outcome is always an acceptance.</summary>
    /// <param name="transmission">The invoice.</param>
    /// <param name="type">The type, see <see cref="ArubaNotificationTypes.Simulable"/>.</param>
    /// <param name="sequence">The number of the notification of this type for the invoice, from 1.</param>
    /// <param name="at">When the SDI sends it.</param>
    /// <returns>The notification.</returns>
    public static ArubaNotificationFile Build(ArubaTransmission transmission, string type, int sequence, DateTime at)
    {
        ArgumentNullException.ThrowIfNull(transmission);
        ArgumentNullException.ThrowIfNull(type);
        var stem = Path.GetFileNameWithoutExtension(
            transmission.Filename.EndsWith(SignedExtension, StringComparison.OrdinalIgnoreCase) ? transmission.Filename[..^SignedExtension.Length] : transmission.Filename);
        var filename = $"{stem}_{type}_{sequence.ToString("D3", CultureInfo.InvariantCulture)}.xml";
        var outcome = string.Equals(type, ArubaNotificationTypes.Outcome, StringComparison.Ordinal) ? ArubaEsitoCodes.Accepted : null;
        var result = ResultOf(type);
        var xml = new XDocument(
            new XDeclaration("1.0", "UTF-8", standalone: null),
            new XElement(
                "NotificaSimulata",
                new XAttribute("tipo", type),
                new XElement("IdentificativoSdI", transmission.SdiId),
                new XElement("NomeFile", transmission.Filename),
                new XElement("Esito", result),
                new XElement("DataOraRicezione", at.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture))));
        return new ArubaNotificationFile(filename, type, transmission.Filename, transmission.SdiId, result, outcome, at, $"{xml.Declaration}{Environment.NewLine}{xml.Root}");
    }

    private static string ResultOf(string type) => type switch
    {
        ArubaNotificationTypes.Rejection => "rejected",
        ArubaNotificationTypes.Delivery => "delivered",
        ArubaNotificationTypes.NotDelivered => "not_delivered",
        ArubaNotificationTypes.Outcome => "accepted",
        ArubaNotificationTypes.DeadlineExpired => "deadline_expired",
        _ => "undeliverable_address",
    };
}
