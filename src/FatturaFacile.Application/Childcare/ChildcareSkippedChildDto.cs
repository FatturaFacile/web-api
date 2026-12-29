// <copyright file="ChildcareSkippedChildDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Childcare;

/// <summary>A child a run could not bill safely.</summary>
/// <param name="ChildId">The child.</param>
/// <param name="ReferenceCode">The reference code.</param>
/// <param name="Reason">Why.</param>
public sealed record ChildcareSkippedChildDto(Guid ChildId, string ReferenceCode, string Reason);
