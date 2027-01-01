// <copyright file="RtiStatementResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>A statement, or its PDF.</summary>
public sealed record RtiStatementResultDto(RtiStatementDto Statement, byte[]? Pdf);
