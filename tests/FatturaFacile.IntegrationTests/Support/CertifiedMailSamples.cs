// <copyright file="CertifiedMailSamples.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Raw certified messages.</summary>
public static class CertifiedMailSamples
{
#pragma warning disable MA0136 // The line endings of the raw strings are replaced with CRLF.

    /// <summary>A PEC envelope with daticert, a garbled signature and a payment order to comply with in ten days.</summary>
    /// <param name="id">Makes the message identifiers unique.</param>
    /// <param name="deliveredOn">The day of delivery.</param>
    /// <returns>The raw message.</returns>
    public static byte[] PaymentOrder(string id, DateOnly deliveredOn)
    {
        var day = deliveredOn.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        var text = $"""
            From: posta-certificata@pec.aruba.it
            To: ufficio@pec.example.it
            Subject: POSTA CERTIFICATA: Atto di precetto
            Message-ID: <trasporto-{id}@pec.aruba.it>
            Content-Type: multipart/signed; protocol="application/pkcs7-signature"; boundary="sig"

            --sig
            Content-Type: multipart/mixed; boundary="mix"

            --mix
            Content-Type: text/plain; charset=utf-8

            Messaggio di posta certificata
            --mix
            Content-Type: application/xml; name="daticert.xml"
            Content-Disposition: attachment; filename="daticert.xml"

            <?xml version="1.0" encoding="UTF-8"?><postacert tipo="posta-certificata" errore="nessuno"><intestazione><mittente>studio@pec.studio.it</mittente><destinatari tipo="certificato">ufficio@pec.example.it</destinatari><oggetto>Atto di precetto</oggetto></intestazione><dati><gestore-emittente>ARUBA PEC S.p.A.</gestore-emittente><data zona="+0100"><giorno>{day}</giorno><ora>10:00:00</ora></data><identificativo>opec-{id}</identificativo><msgid>&lt;orig-{id}@studio.it&gt;</msgid></dati></postacert>
            --mix
            Content-Type: message/rfc822; name="postacert.eml"
            Content-Disposition: inline; filename="postacert.eml"

            From: Studio Legale <studio@pec.studio.it>
            To: ufficio@pec.example.it
            Subject: Atto di precetto
            Message-ID: <orig-{id}@studio.it>
            Content-Type: multipart/mixed; boundary="in"

            --in
            Content-Type: text/plain; charset=utf-8

            Atto di precetto. Si intima di pagare EUR 1.250,50 entro 10 giorni dalla notifica. P.IVA 01234567890.
            --in
            Content-Type: text/plain; name="allegato.txt"
            Content-Disposition: attachment; filename="allegato.txt"

            Allegato ricercabile zafferano
            --in--
            --mix--
            --sig
            Content-Type: application/pkcs7-signature; name="smime.p7s"
            Content-Transfer-Encoding: base64
            Content-Disposition: attachment; filename="smime.p7s"

            AAAA
            --sig--

            """;
        return Encoding.UTF8.GetBytes(text.ReplaceLineEndings("\r\n"));
    }

    /// <summary>A PEC delivery receipt of a message sent by the company.</summary>
    /// <param name="reference">The Message-ID of the sent message.</param>
    /// <returns>The raw message.</returns>
    public static byte[] DeliveryReceipt(string reference) => Encoding.UTF8.GetBytes(
        $"""
        From: posta-certificata@pec.aruba.it
        To: ufficio@pec.example.it
        Subject: CONSEGNA: risposta
        Message-ID: <ricevuta-{reference}>
        X-Ricevuta: avvenuta-consegna
        X-Riferimento-Message-ID: <{reference}>
        Content-Type: text/plain; charset=utf-8

        Il messaggio è stato consegnato.

        """.ReplaceLineEndings("\r\n"));
#pragma warning restore MA0136
}
