// <copyright file="IntrastatFileBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Domain.Intrastat;

namespace FatturaFacile.Application.Intrastat;

/// <summary>
/// Builds the file of one or more declarations: a text file of records separated by semicolons, with a header record ("HDR"), one
/// record for each declaration ("DEC") and one for each of its lines ("LIN"). The layout is the port's own, because the spec does not
/// list the record layout of the customs agency.
/// </summary>
public static class IntrastatFileBuilder
{
    private const string Separator = ";";
    private const string DefaultSequence = "01";
    private const string NoValue = "";

    /// <summary>Builds the file.</summary>
    /// <param name="declarations">The declarations, with their lines.</param>
    /// <param name="request">What the client sent to build the file.</param>
    /// <param name="today">The date used when the request has none.</param>
    /// <returns>The file.</returns>
    public static IntrastatFile Build(IReadOnlyList<IntrastatFileDeclaration> declarations, IntrastatFileRequest request, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(declarations);
        ArgumentNullException.ThrowIfNull(request);
        var ordered = declarations.OrderBy(d => d.Declaration.Year).ThenBy(d => d.Declaration.Period).ThenBy(d => d.Declaration.ReferenceNumber).ToList();
        var date = request.TransmissionDate.Value ?? today;
        var sequence = request.Sequence.Value ?? DefaultSequence;
        var builder = new StringBuilder();
        AppendRecord(
            builder,
            "HDR",
            request.Channel.Value,
            request.CustomsSectionCode.Value,
            request.SenderCode.Value,
            request.UserCode.Value,
            request.SiteProgressive.Value?.ToString("D3", CultureInfo.InvariantCulture),
            date.ToString("yyyyMMdd", CultureInfo.InvariantCulture),
            sequence,
            Number(ordered.Count));
        foreach (var item in ordered)
        {
            AppendDeclaration(builder, item);
        }

        var content = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false).GetBytes(builder.ToString());
        var digest = Convert.ToHexStringLower(SHA256.HashData(content));
        return new IntrastatFile(NameOf(request, ordered, date, sequence), content, digest);
    }

    private static string NameOf(IntrastatFileRequest request, List<IntrastatFileDeclaration> declarations, DateOnly date, string sequence)
    {
        var stamp = date.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
        if (string.Equals(request.Channel.Value, IntrastatFileChannels.Customs, StringComparison.Ordinal))
        {
            var user = (request.UserCode.Value ?? string.Empty).ToUpperInvariant();
            var site = (request.SiteProgressive.Value ?? 0).ToString("D3", CultureInfo.InvariantCulture);
            return string.Create(CultureInfo.InvariantCulture, $"{user}{site}_{stamp}_{sequence.ToUpperInvariant()}.txt");
        }

        var sender = request.SenderCode.Value ?? declarations.Select(d => d.Declaration.ObligatedVatNumber).FirstOrDefault(v => !string.IsNullOrEmpty(v)) ?? "INTRA";
        return string.Create(CultureInfo.InvariantCulture, $"{sender.ToUpperInvariant()}_{stamp}_{sequence.ToUpperInvariant()}.txt");
    }

    private static void AppendDeclaration(StringBuilder builder, IntrastatFileDeclaration item)
    {
        var declaration = item.Declaration;
        AppendRecord(
            builder,
            "DEC",
            IntrastatFlows.ModelOf(declaration.Flow),
            Number(declaration.Year),
            declaration.Periodicity,
            Number(declaration.Period),
            Number(declaration.ReferenceNumber),
            Number(declaration.ContentCode),
            Number(declaration.SpecialCaseCode),
            declaration.ObligatedVatNumber,
            declaration.DelegateVatNumber,
            Flag(declaration.IncludesStatisticalData),
            Flag(declaration.HasAnnualFlowsAbove20Million),
            Number(item.Lines.Count));
        foreach (var line in item.Lines)
        {
            AppendRecord(
                builder,
                "LIN",
                Number(line.Section),
                Number(line.LineNumber),
                line.PartnerCountryCode,
                line.PartnerVatNumber,
                Number(line.AmountEur),
                Number(line.AmountCurrency),
                line.TransactionNatureA,
                line.TransactionNatureB,
                line.Cn8Code,
                Number(line.NetMassKg),
                Number(line.SupplementaryUnits),
                Number(line.StatisticalValueEur),
                line.DeliveryTerms,
                line.TransportMode,
                line.GoodsCountryCode,
                line.OriginCountryCode,
                line.ProvinceCode,
                line.InvoiceNumber,
                line.InvoiceDate?.ToString("yyyyMMdd", CultureInfo.InvariantCulture),
                line.ServiceCode,
                line.SupplyMode,
                line.PaymentMethod,
                line.PaymentCountryCode,
                Number(line.CorrectedMonth),
                Number(line.CorrectedQuarter),
                Number(line.CorrectedYear),
                line.Sign,
                line.CorrectedCustomsSection,
                Number(line.CorrectedProtocolYear),
                line.CorrectedProtocolNumber,
                Number(line.CorrectedLineNumber),
                Flag(line.IsCancellation));
        }
    }

    private static void AppendRecord(StringBuilder builder, params string?[] fields)
    {
        _ = builder.AppendJoin(Separator, fields.Select(Clean)).Append("\r\n");
    }

    private static string Clean(string? value) =>
        value is null ? NoValue : value.Replace(';', ' ').Replace('\r', ' ').Replace('\n', ' ');

    private static string Number(long? value) => value?.ToString(CultureInfo.InvariantCulture) ?? NoValue;

    private static string Flag(bool value) => value ? "1" : "0";
}
