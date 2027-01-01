// <copyright file="VaultState.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The certificate vault of a supplier.</summary>
/// <param name="Country">The country whose certificates apply.</param>
/// <param name="Matrix">The validity matrix.</param>
/// <param name="BlockingIssues">The blocking issues.</param>
public sealed record VaultState(string Country, IReadOnlyList<CertificationMatrixRow> Matrix, IReadOnlyList<ComplianceIssue> BlockingIssues);
