// <copyright file="RetentionTargetOutcome.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Privacy.Governance.Retention;

/// <summary>
/// What a retention rule did to the rows of its entity.
/// </summary>
/// <param name="Evaluated">The expired rows found.</param>
/// <param name="Anonymized">The rows deleted or anonymized (zero in a dry run).</param>
public sealed record RetentionTargetOutcome(int Evaluated, int Anonymized);
