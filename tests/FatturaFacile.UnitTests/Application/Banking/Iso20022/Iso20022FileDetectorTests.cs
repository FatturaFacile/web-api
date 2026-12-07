// <copyright file="Iso20022FileDetectorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Banking.Iso20022;

namespace FatturaFacile.UnitTests.Application.Banking.Iso20022;

public sealed class Iso20022FileDetectorTests
{
    [Theory]
    [InlineData("<Document xmlns=\"urn:iso:std:iso:20022:tech:xsd:pain.002.001.03\"><CstmrPmtStsRpt/></Document>", Iso20022FileType.StatusReport)]
    [InlineData("<Document><CstmrPmtStsRpt/></Document>", Iso20022FileType.StatusReport)]
    [InlineData("<Document xmlns=\"urn:iso:std:iso:20022:tech:xsd:PAIN.001.001.03\"/>", Iso20022FileType.PaymentInitiation)]
    [InlineData("<Document><CstmrCdtTrfInitn/></Document>", Iso20022FileType.PaymentInitiation)]
    [InlineData("<Document xmlns=\"urn:iso:std:iso:20022:tech:xsd:camt.053.001.02\"><BkToCstmrStmt/></Document>", Iso20022FileType.Statement)]
    [InlineData("CBI FLAT FILE", Iso20022FileType.Statement)]
    [InlineData("", Iso20022FileType.Statement)]
    public void Detect_ClassifiesByTheHeadOfTheFile(string content, Iso20022FileType expected) =>
        Assert.Equal(expected, Iso20022FileDetector.Detect(content));

    [Fact]
    public void Detect_PrefersTheStatusReportWhenBothMarkersAppear() =>
        Assert.Equal(Iso20022FileType.StatusReport, Iso20022FileDetector.Detect("<Document>pain.001 pain.002</Document>"));

    [Fact]
    public void Detect_LooksOnlyAtTheHead()
    {
        var content = new string(' ', 3000) + "<CstmrPmtStsRpt/>";

        Assert.Equal(Iso20022FileType.Statement, Iso20022FileDetector.Detect(content));
    }

    [Fact]
    public void Detect_RejectsNullContent() =>
        Assert.Throws<ArgumentNullException>(() => Iso20022FileDetector.Detect(null!));
}
