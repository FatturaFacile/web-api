// <copyright file="Pain001TestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Helpers of the ISO 20022 pain.001 export and upload HTTP tests: the routes, a payable supplier invoice and a pain.002 report.
/// </summary>
public static class Pain001TestSupport
{
    /// <summary>
    /// The route of the pain.001 export.
    /// </summary>
    public const string ExportPath = BankingTestSupport.Iso20022Root + "/pain001/export";

    /// <summary>
    /// The route of the ISO 20022 upload hub.
    /// </summary>
    public const string UploadPath = BankingTestSupport.Iso20022Root + "/upload";

    /// <summary>
    /// A valid IBAN of a supplier.
    /// </summary>
    public const string SupplierIban = "IT60X0542811101000000123456";

    /// <summary>
    /// A pain.002 payment status report with an accepted and a rejected payment.
    /// </summary>
    public const string StatusReport =
        "<Document xmlns=\"urn:iso:std:iso:20022:tech:xsd:pain.002.001.03\"><CstmrPmtStsRpt><GrpHdr><MsgId>STS-1</MsgId></GrpHdr>"
        + "<OrgnlGrpInfAndSts><OrgnlMsgId>FF2026</OrgnlMsgId><GrpSts>PART</GrpSts></OrgnlGrpInfAndSts>"
        + "<OrgnlPmtInfAndSts><TxInfAndSts><OrgnlEndToEndId>F-1</OrgnlEndToEndId><TxSts>ACCP</TxSts></TxInfAndSts>"
        + "<TxInfAndSts><OrgnlEndToEndId>F-2</OrgnlEndToEndId><TxSts>RJCT</TxSts><StsRsnInf><Rsn><Cd>AC04</Cd></Rsn></StsRsnInf></TxInfAndSts>"
        + "</OrgnlPmtInfAndSts></CstmrPmtStsRpt></Document>";

    /// <summary>
    /// A pain.001 file (which the upload refuses).
    /// </summary>
    public const string CreditTransferFile = "<Document xmlns=\"urn:iso:std:iso:20022:tech:xsd:pain.001.001.03\"><CstmrCdtTrfInitn/></Document>";

    /// <summary>
    /// Seeds a supplier with an IBAN and an unpaid invoice of it (net 100, so 122 payable).
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenant">The tenant.</param>
    /// <param name="number">The invoice number.</param>
    /// <param name="iban">The IBAN of the supplier, or <see langword="null"/> for none.</param>
    /// <param name="paid">What was already paid.</param>
    /// <returns>The identifier of the invoice.</returns>
    public static Task<Guid> AddPayableInvoiceAsync(this ApiFactory factory, Guid tenant, string number = "F-1", string? iban = SupplierIban, decimal paid = 0m)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return AddPayableInvoiceCoreAsync(factory, tenant, number, iban, paid);
    }

    private static async Task<Guid> AddPayableInvoiceCoreAsync(ApiFactory factory, Guid tenant, string number, string? iban, decimal paid)
    {
        var supplier = await factory.AddContactAsync(tenant, "Acme Srl " + number, ContactTypes.Supplier, "IT", contact => contact.SetBanking(iban, null));
        var invoice = await factory.AddPassiveInvoiceAsync(tenant, supplier, new PassiveInvoiceSeed { Number = number, Net = 100m, Paid = paid });
        return invoice.Id;
    }
}
