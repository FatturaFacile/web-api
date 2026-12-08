// <copyright file="ParticipantRecord.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissEbill.Gateways;

/// <summary>
/// An entry of the eBill participant directory.
/// </summary>
/// <param name="ParticipantId">The participant id.</param>
/// <param name="Status">The enrollment status.</param>
/// <param name="ChannelType">The kind of recipient.</param>
/// <param name="DisplayName">The name shown by the directory.</param>
/// <param name="Uid">The UID.</param>
/// <param name="Email">The email address.</param>
public sealed record ParticipantRecord(
    string ParticipantId,
    string Status,
    string? ChannelType,
    string? DisplayName = null,
    string? Uid = null,
    string? Email = null);
