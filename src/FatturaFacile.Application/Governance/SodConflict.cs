// <copyright file="SodConflict.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;

namespace FatturaFacile.Application.Governance;

/// <summary>A rule broken by a set of duties.</summary>
/// <param name="Rule">The rule.</param>
/// <param name="DutyA">The held duty of group A.</param>
/// <param name="DutyB">The held duty of group B.</param>
public sealed record SodConflict(GovSodRule Rule, string DutyA, string DutyB);
