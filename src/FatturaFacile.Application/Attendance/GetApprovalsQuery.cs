// <copyright file="GetApprovalsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Attendance;

/// <summary>Reads the work queue of the personnel office: pending corrections, days with anomalies and the overtime to approve, for a month.</summary>
/// <param name="Year">The year, this one when missing.</param>
/// <param name="Month">The month, this one when missing.</param>
/// <param name="Jurisdiction">The labour law filter.</param>
/// <param name="EmployeeId">The person filter.</param>
public sealed record GetApprovalsQuery(int? Year, int? Month, string? Jurisdiction, Guid? EmployeeId) : IQuery<AttApprovalsDto>;
