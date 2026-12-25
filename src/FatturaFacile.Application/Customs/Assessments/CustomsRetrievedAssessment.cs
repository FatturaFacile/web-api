// <copyright file="CustomsRetrievedAssessment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>A downloaded or uploaded decision.</summary>
/// <param name="Xml">The decision.</param>
/// <param name="SignedEnvelope">The message that carried its signature.</param>
/// <param name="Pdf">The PDF, when the source gives it.</param>
public sealed record CustomsRetrievedAssessment(ReadOnlyMemory<byte> Xml, ReadOnlyMemory<byte>? SignedEnvelope = null, ReadOnlyMemory<byte>? Pdf = null);
