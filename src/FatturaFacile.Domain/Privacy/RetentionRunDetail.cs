// <copyright file="RetentionRunDetail.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Privacy;

/// <summary>
/// The outcome of one retention rule in a purge run.
/// </summary>
/// <param name="ModuleCode">The module code of the rule.</param>
/// <param name="Evaluated">The rows evaluated.</param>
/// <param name="Anonymized">The rows deleted or anonymized.</param>
/// <param name="StatutorySkipped">The rows kept because of a statutory retention duty.</param>
public sealed record RetentionRunDetail(string ModuleCode, int Evaluated, int Anonymized, int StatutorySkipped);
