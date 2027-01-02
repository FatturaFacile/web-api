// <copyright file="DecideReimbursementPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The body of a reimbursement decision.</summary>
/// <param name="Approved">The decision.</param>
/// <param name="Reason">Why it is rejected.</param>
public sealed record DecideReimbursementPayload(bool? Approved, string? Reason);
