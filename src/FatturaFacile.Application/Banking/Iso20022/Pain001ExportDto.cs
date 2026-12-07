// <copyright file="Pain001ExportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Banking.Iso20022;

/// <summary>
/// A generated pain.001 credit transfer file ("POST /api/v1/banking/iso20022/pain001/export").
/// </summary>
/// <param name="MessageId">The message identification of the file.</param>
/// <param name="PainVersion">The pain.001.001 version ("03" or "09").</param>
/// <param name="Scheme">The payment scheme ("it" or "ch").</param>
/// <param name="Currency">The currency of the transfers.</param>
/// <param name="ExecutionDate">The requested execution date.</param>
/// <param name="DebtorIban">The IBAN that is debited.</param>
/// <param name="TotalAmount">The control sum.</param>
/// <param name="PaymentsCount">The number of credit transfers.</param>
/// <param name="SchemaValid">Whether the file passed the structural checks (the number of transfers and the control sum agree with the body).</param>
/// <param name="Filename">The suggested file name.</param>
/// <param name="Xml">The document.</param>
public sealed record Pain001ExportDto(
    string MessageId,
    string PainVersion,
    string Scheme,
    string Currency,
    DateOnly ExecutionDate,
    string DebtorIban,
    [property: FixedScaleDecimal(2)] decimal TotalAmount,
    int PaymentsCount,
    bool SchemaValid,
    string Filename,
    string Xml);
