// <copyright file="MeetingAttendancePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Associations.Meetings;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The body of the attendance of a meeting.</summary>
/// <param name="Entries">The attendance per participant.</param>
public sealed record MeetingAttendancePayload([property: JsonPropertyName("entries")] IReadOnlyList<MeetingAttendanceEntry>? Entries);
