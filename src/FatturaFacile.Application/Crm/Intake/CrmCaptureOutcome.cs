// <copyright file="CrmCaptureOutcome.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Leads;
using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Crm.Intake;

/// <summary>What happened to a captured lead.</summary>
/// <param name="Lead">The stored lead.</param>
/// <param name="Status">"created", "merged" or "duplicate_ignored".</param>
/// <param name="Duplicates">The records it looks like.</param>
public sealed record CrmCaptureOutcome(CrmLead Lead, string Status, IReadOnlyList<CrmDuplicateMatch> Duplicates);
