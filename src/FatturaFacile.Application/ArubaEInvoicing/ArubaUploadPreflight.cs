// <copyright file="ArubaUploadPreflight.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Purchases.PassiveInvoices;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Checks an invoice file before it is handed to Aruba: its name, its kind, that it is a FatturaPA invoice and who sends it.</summary>
/// <param name="envelope">Opens signed files.</param>
public sealed class ArubaUploadPreflight(IP7mReader envelope)
{
    private const int MaxFileNameLength = 50;
    private const string SignedExtension = ".p7m";
    private const string PlainExtension = ".xml";

    /// <summary>Checks a file.</summary>
    /// <param name="kind">The kind, see <see cref="ArubaUploadKinds"/>.</param>
    /// <param name="fileName">The name of the file.</param>
    /// <param name="content">The file.</param>
    /// <param name="skipExtraSchema">Whether the checks of the content of the invoice are skipped.</param>
    /// <param name="senderVat">The VAT number the sender must have, if any.</param>
    /// <returns>The problems found and, when the file could be read, the invoice.</returns>
    public ArubaPreflightCheck Check(string kind, string fileName, ReadOnlyMemory<byte> content, bool skipExtraSchema, string? senderVat)
    {
        ArgumentNullException.ThrowIfNull(kind);
        ArgumentNullException.ThrowIfNull(fileName);
        var problems = new List<string>();
        CheckName(kind, fileName, problems);
        FatturaPaFile? file = null;
        if (content.IsEmpty)
        {
            problems.Add("The file is empty.");
        }
        else
        {
            file = Read(content, problems);
        }

        if (file is not null)
        {
            CheckContent(file, skipExtraSchema, senderVat, problems);
        }

        return new ArubaPreflightCheck(problems, file);
    }

    private static string Normalize(string? vat)
    {
        var text = (vat ?? string.Empty).Trim().ToUpperInvariant();
        return text.StartsWith("IT", StringComparison.Ordinal) ? text[2..] : text;
    }

    private static void CheckName(string kind, string fileName, List<string> problems)
    {
        if (fileName.Length > MaxFileNameLength)
        {
            problems.Add($"The file name must not be longer than {MaxFileNameLength} characters.");
        }

        if (!fileName.All(c => char.IsAsciiLetterOrDigit(c) || c is '.' or '_' or '-'))
        {
            problems.Add("The file name may only contain letters, digits, dots, underscores and hyphens.");
        }

        var signed = string.Equals(kind, ArubaUploadKinds.SignedFile, StringComparison.Ordinal);
        if (signed && !fileName.EndsWith(SignedExtension, StringComparison.OrdinalIgnoreCase))
        {
            problems.Add("A signed file must have the .p7m extension.");
        }
        else if (!signed && !fileName.EndsWith(PlainExtension, StringComparison.OrdinalIgnoreCase))
        {
            problems.Add("An unsigned file must have the .xml extension.");
        }
    }

    private static void CheckContent(FatturaPaFile file, bool skipExtraSchema, string? senderVat, List<string> problems)
    {
        if (!skipExtraSchema)
        {
            if (file.Documents.Count == 0)
            {
                problems.Add("The file contains no invoice.");
            }

            if (file.Supplier.Vat is null && file.Supplier.FiscalCode is null)
            {
                problems.Add("The supplier of the invoice has neither a VAT number nor a fiscal code.");
            }
        }

        if (!string.IsNullOrWhiteSpace(senderVat) && !string.Equals(Normalize(senderVat), Normalize(file.Supplier.Vat), StringComparison.Ordinal))
        {
            problems.Add("The sender VAT number does not match the supplier of the invoice.");
        }
    }

    private FatturaPaFile? Read(ReadOnlyMemory<byte> content, List<string> problems)
    {
        try
        {
            return FatturaPaReader.Parse(envelope.Open(content).Xml);
        }
        catch (BusinessRuleViolationException exception)
        {
            problems.Add(exception.Message);
            return null;
        }
    }
}
