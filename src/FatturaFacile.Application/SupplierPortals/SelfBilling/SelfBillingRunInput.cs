// <copyright file="SelfBillingRunInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>What a run bills.</summary>
/// <param name="AgreementId">The agreement id.</param>
/// <param name="PeriodFrom">The period from.</param>
/// <param name="PeriodTo">The period to.</param>
/// <param name="SourceIds">The source ids.</param>
/// <param name="Generate">The generate.</param>
public sealed record SelfBillingRunInput(Guid? AgreementId, DateOnly? PeriodFrom, DateOnly? PeriodTo, IReadOnlyList<Guid>? SourceIds, bool? Generate);
