// <copyright file="ListTimeBankLedgerQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Attendance;

/// <summary>Lists the postings of the time bank of an employee.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="EmployeeId">The person, null for the caller.</param>
/// <param name="Bucket">The balance filter.</param>
/// <param name="Type">The kind filter.</param>
/// <param name="From">The first day, inclusive.</param>
/// <param name="To">The last day, inclusive.</param>
public sealed record ListTimeBankLedgerQuery(GridRequest Grid, Guid? EmployeeId, string? Bucket, string? Type, DateOnly? From, DateOnly? To) : IQuery<GridResult<AttTimeBankTransactionDto>>;
