// <copyright file="CustomsAssessmentXml.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Builds assessment decisions for the tests.</summary>
public static class CustomsAssessmentXml
{
    /// <summary>Builds a decision.</summary>
    /// <param name="mrn">The movement reference number.</param>
    /// <param name="documentType">The document type.</param>
    /// <param name="version">The version.</param>
    /// <param name="duty">The duty total.</param>
    /// <param name="vat">The VAT total, charged at 8.1 percent.</param>
    /// <returns>The XML bytes.</returns>
    public static byte[] Build(string mrn, string documentType, int version = 1, decimal duty = 0m, decimal vat = 0m)
    {
        var goods = vat == 0m
            ? string.Empty
            : string.Create(CultureInfo.InvariantCulture, $"<goodsItem><valuationDetails><VAT><rate>8.1</rate><basisForAssessment>{vat * 10m}</basisForAssessment><amount>{vat}</amount></VAT></valuationDetails></goodsItem>");
        return Encoding.UTF8.GetBytes(string.Create(
            CultureInfo.InvariantCulture,
            $"<receiptRequestResponse xmlns=\"http://www.e-dec.ch/xml/schema/edecReceiptResponse/v3\"><{documentType}><documentInformation><documentNumber>{mrn}</documentNumber><documentVersion>{version}</documentVersion><documentDate>2026-03-10</documentDate></documentInformation><valuationSummary><dutyAndAdditionalTaxes><totalAmount>{duty}</totalAmount></dutyAndAdditionalTaxes><VAT><totalAmount>{vat}</totalAmount></VAT></valuationSummary>{goods}</{documentType}></receiptRequestResponse>"));
    }
}
