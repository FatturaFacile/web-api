// <copyright file="TimePresenceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>A person who is working or on a break now.</summary>
/// <param name="EmployeeId">The user.</param>
/// <param name="EmployeeName">The name of the user.</param>
/// <param name="State">"working" or "on_break".</param>
/// <param name="Since">The instant of the last clock event, in local time with its offset.</param>
/// <param name="Source">The source of the last clock event.</param>
public sealed record TimePresenceDto(Guid EmployeeId, string EmployeeName, string State, string Since, string Source);
