// <copyright file="CheckStatutoryEligibilityQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Checks the dimensional thresholds with the current ledger, without storing anything.</summary>
/// <param name="Id">The dossier.</param>
/// <param name="Standard">The standard to check; the dossier's when <see langword="null"/>.</param>
public sealed record CheckStatutoryEligibilityQuery(Guid Id, string? Standard) : IQuery<EligibilityCheckDto>;
