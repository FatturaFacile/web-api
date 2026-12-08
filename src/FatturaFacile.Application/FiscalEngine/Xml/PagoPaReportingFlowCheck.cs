// <copyright file="PagoPaReportingFlowCheck.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Xml.Linq;

namespace FatturaFacile.Application.FiscalEngine.Xml;

/// <summary>
/// pagoPA reporting flow (flusso di rendicontazione) against the versioned structural profile (not an official pagoPA schema).
/// </summary>
public sealed class PagoPaReportingFlowCheck : IXmlSchemaCheck
{
    private const string Profile = "pagopa-fdr-profile-v1.xsd";
    private const string PaymentElement = "datiSingoliPagamenti";

    /// <inheritdoc/>
    public string Schema => "pagopa-fdr";

    /// <inheritdoc/>
    public string Version => "pagoPA FdR profile v1";

    /// <inheritdoc/>
    public IReadOnlyList<string> Errors(string xml)
    {
        if (PagoPaCanonical.Load(xml) is not { } source)
        {
            return [XmlSchemaFiles.Malformed];
        }

        string? Read(params string[] names) => PagoPaCanonical.Text(source, names);

        var flow = new XElement(
            "flow",
            PagoPaCanonical.Optional("flowId", Read("flow_id", "identificativoFlusso")),
            PagoPaCanonical.Optional("iur", Read("iur", "identificativoUnivocoRegolamento")),
            PagoPaCanonical.Optional("flowDate", Read("flow_date", "dataOraFlusso")),
            PagoPaCanonical.Optional("pspId", Read("psp_id", "codiceIdentificativoUnivoco")),
            PagoPaCanonical.Optional("pspName", Read("psp_name", "denominazioneMittente")),
            PagoPaCanonical.Optional("regulationDate", Read("regulation_date", "dataRegolamento")),
            PagoPaCanonical.Optional("totalPaymentsCount", Read("total_payments_count", "numeroTotalePagamenti")),
            PagoPaCanonical.Amount("totalAmountCents", "totalAmountEuro", Read("total_amount_cents"), Read("importoTotalePagamenti", "total_amount")),
            new XElement(
                "payments",
                source.DescendantsAndSelf().Where(e => string.Equals(e.Name.LocalName, PaymentElement, StringComparison.Ordinal)).Select(Payment)));
        return XmlSchemaFiles.Validate(new XDocument(flow), Profile);
    }

    private static XElement Payment(XElement entry)
    {
        string? Read(params string[] names) => PagoPaCanonical.Text(entry, names);

        return new XElement(
            "payment",
            PagoPaCanonical.Optional("iuv", Read("iuv", "identificativoUnivocoVersamento")),
            PagoPaCanonical.Optional("iur", Read("iur", "identificativoUnivocoRiscossione")),
            PagoPaCanonical.Amount("amountCents", "amountEuro", Read("paid_amount_cents"), Read("singoloImportoPagato", "paid_amount")),
            PagoPaCanonical.Optional("outcomeCode", Read("outcome_code", "codiceEsitoSingoloPagamento")),
            PagoPaCanonical.Optional("settlementDate", Read("settlement_date", "dataEsitoSingoloPagamento")));
    }
}
