// <copyright file="FpaNotificationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Sdi.Documents;

/// <summary>
/// A receipt of the SDI timeline.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="Type">The receipt code.</param>
/// <param name="OutcomeCode">The outcome code.</param>
/// <param name="ErrorCodes">The errors.</param>
/// <param name="ReceivedAt">When it arrived.</param>
public sealed record FpaNotificationDto(Guid Id, string Type, string? OutcomeCode, JsonElement? ErrorCodes, DateTime? ReceivedAt);
