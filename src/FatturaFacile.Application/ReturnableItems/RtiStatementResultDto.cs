// <copyright file="RtiStatementResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>A statement, or its PDF.</summary>
/// <param name="Statement">The statement.</param>
/// <param name="Pdf">The pdf.</param>
public sealed record RtiStatementResultDto(RtiStatementDto Statement, ReadOnlyMemory<byte>? Pdf);
