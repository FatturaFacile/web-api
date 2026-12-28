// <copyright file="CustomsSignatureCheck.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>The outcome of a signature check, kept with the decision as its verification record.</summary>
/// <param name="Status">The status, see <see cref="Domain.Customs.CustomsSignatureStatuses"/>.</param>
/// <param name="Reason">Why the signature has this status.</param>
public sealed record CustomsSignatureCheck(string Status, string? Reason = null);
