// <copyright file="PagoPaReceiptCheck.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Xml.Linq;

namespace FatturaFacile.Application.FiscalEngine.Xml;

/// <summary>
/// pagoPA telematic receipt (RT) against the versioned structural profile (not an official pagoPA schema).
/// </summary>
public sealed class PagoPaReceiptCheck : IXmlSchemaCheck
{
    private const string Profile = "pagopa-rt-profile-v1.xsd";

    /// <inheritdoc/>
    public string Schema => "pagopa-rt";

    /// <inheritdoc/>
    public string Version => "pagoPA RT profile v1";

    /// <inheritdoc/>
    public IReadOnlyList<string> Errors(string xml)
    {
        if (PagoPaCanonical.Load(xml) is not { } source)
        {
            return [XmlSchemaFiles.Malformed];
        }

        string? Read(params string[] names) => PagoPaCanonical.Text(source, names);

        var receipt = new XElement(
            "receipt",
            PagoPaCanonical.Optional("iuv", Read("iuv", "identificativoUnivocoVersamento")),
            PagoPaCanonical.Optional("ccp", Read("ccp", "codiceContestoPagamento")),
            PagoPaCanonical.Optional("noticeNumber", Read("notice_number", "numeroAvviso")),
            PagoPaCanonical.Optional("pspId", Read("psp_id", "identificativoPSP", "codiceIdentificativoUnivoco")),
            PagoPaCanonical.Optional("pspName", Read("psp_name", "denominazioneAttestante", "ragioneSociale")),
            PagoPaCanonical.Optional("paymentChannel", Read("payment_channel", "canalePagamento", "tipoVersamento")),
            PagoPaCanonical.Amount("paidAmountCents", "paidAmountEuro", Read("paid_amount_cents"), Read("importoTotalePagato", "paid_amount")),
            PagoPaCanonical.Amount("feeCents", "feeEuro", Read("fee_cents"), Read("commissioniApplicatePSP", "fee")),
            PagoPaCanonical.Optional("paymentTimestamp", Read("payment_timestamp", "dataEsitoSingoloPagamento", "dataOraMessaggioRicevuta", "dataOraMessaggio")));
        return XmlSchemaFiles.Validate(new XDocument(receipt), Profile);
    }
}
