// <copyright file="PaymentFlowFileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.PaymentFlows;

/// <summary>A rendered payment file.</summary>
/// <param name="Flow">The flow.</param>
/// <param name="PainVersion">The pain.001.001 version.</param>
/// <param name="MessageId">The message identification.</param>
/// <param name="Transactions">The number of payments.</param>
/// <param name="ControlSum">The total.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Filename">The file name.</param>
/// <param name="Sha256">The SHA-256 of the file.</param>
/// <param name="Xml">The file.</param>
public sealed record PaymentFlowFileDto(
    string Flow,
    string PainVersion,
    string MessageId,
    int Transactions,
    decimal ControlSum,
    string Currency,
    string Filename,
    string Sha256,
    string Xml);
