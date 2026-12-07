// <copyright file="Pain002ReaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Banking.Iso20022;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Application.Banking.Iso20022;

public sealed class Pain002ReaderTests
{
    public const string Report =
        "<Document xmlns=\"urn:iso:std:iso:20022:tech:xsd:pain.002.001.03\"><CstmrPmtStsRpt>"
        + "<GrpHdr><MsgId>STS-1</MsgId></GrpHdr>"
        + "<OrgnlGrpInfAndSts><OrgnlMsgId>FF2026</OrgnlMsgId><GrpSts>PART</GrpSts></OrgnlGrpInfAndSts>"
        + "<OrgnlPmtInfAndSts><PmtInfSts>ACSC</PmtInfSts>"
        + "<TxInfAndSts><OrgnlEndToEndId>INV-1</OrgnlEndToEndId><TxSts>ACCP</TxSts></TxInfAndSts>"
        + "<TxInfAndSts><OrgnlEndToEndId>INV-2</OrgnlEndToEndId><TxSts>RJCT</TxSts><StsRsnInf><Rsn><Cd>AC04</Cd></Rsn></StsRsnInf></TxInfAndSts>"
        + "<TxInfAndSts><OrgnlEndToEndId>INV-3</OrgnlEndToEndId><TxSts>PDNG</TxSts></TxInfAndSts>"
        + "<TxInfAndSts><OrgnlEndToEndId>INV-4</OrgnlEndToEndId></TxInfAndSts>"
        + "</OrgnlPmtInfAndSts></CstmrPmtStsRpt></Document>";

    [Fact]
    public void Parse_SummarisesTheReportAndClassifiesEachPayment()
    {
        var report = Pain002Reader.Parse(Report);

        Assert.Equal(("STS-1", "FF2026", "PART", 2, 1, 1), (report.MessageId, report.OriginalMessageId, report.GroupStatus, report.Accepted, report.Rejected, report.Pending));
        Assert.Equal(
            [("INV-1", "ACCP", "accepted", default(string)), ("INV-2", "RJCT", "rejected", "AC04"), ("INV-3", "PDNG", "pending", null), ("INV-4", "ACSC", "accepted", null)],
            report.Transactions.Select(t => (t.EndToEndId, t.Status, t.Outcome, t.ReasonCode)));
    }

    [Fact]
    public void Parse_FallsBackToPendingWhenNeitherLevelGivesAStatus()
    {
        const string xml = "<Document><CstmrPmtStsRpt><OrgnlPmtInfAndSts><TxInfAndSts><OrgnlEndToEndId>A</OrgnlEndToEndId></TxInfAndSts></OrgnlPmtInfAndSts></CstmrPmtStsRpt></Document>";

        var report = Pain002Reader.Parse(xml);

        Assert.Equal((null, null, null, 0, 0, 1), (report.MessageId, report.OriginalMessageId, report.GroupStatus, report.Accepted, report.Rejected, report.Pending));
        Assert.Equal("PDNG", Assert.Single(report.Transactions).Status);
    }

    [Fact]
    public void Parse_AReportWithoutPaymentsIsEmpty()
    {
        var report = Pain002Reader.Parse("<Document><CstmrPmtStsRpt><GrpHdr><MsgId>X</MsgId></GrpHdr></CstmrPmtStsRpt></Document>");

        Assert.Empty(report.Transactions);
    }

    [Theory]
    [InlineData("<Document><BkToCstmrStmt/></Document>")]
    [InlineData("<broken")]
    public void Parse_RefusesADocumentThatIsNotAStatusReport(string xml) =>
        Assert.IsType<BusinessRuleViolationException>(Record.Exception(() => Pain002Reader.Parse(xml)));

    [Fact]
    public void Parse_RejectsNullContent() =>
        Assert.Throws<ArgumentNullException>(() => Pain002Reader.Parse(null!));
}
