// <copyright file="GetAttendanceSettingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Attendance;

/// <summary>Reads the attendance configuration of the company.</summary>
public sealed record GetAttendanceSettingsQuery : IQuery<AttSettingDto>;
