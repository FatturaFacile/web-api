// <copyright file="ArubaFinancialRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>A financial communication sent to Aruba.</summary>
/// <param name="ComunicationType">The type, see <see cref="Domain.ArubaEInvoicing.ArubaFinancialCommunicationTypes"/>.</param>
/// <param name="FileName">The name of the file.</param>
/// <param name="Content">The file.</param>
/// <param name="ArubaUserId">The user of Aruba the file is sent for, when it is not the main one.</param>
public sealed record ArubaFinancialRequest(string ComunicationType, string FileName, ReadOnlyMemory<byte> Content, string? ArubaUserId);
