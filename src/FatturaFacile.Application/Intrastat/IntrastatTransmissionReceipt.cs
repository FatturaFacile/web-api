// <copyright file="IntrastatTransmissionReceipt.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intrastat;

/// <summary>What a channel reports after delivering a file; a channel that only drops the file has no protocol yet.</summary>
/// <param name="ProtocolNumber">The protocol of the receiving service.</param>
/// <param name="Detail">What the channel says about the delivery.</param>
public sealed record IntrastatTransmissionReceipt(string? ProtocolNumber, string Detail);
