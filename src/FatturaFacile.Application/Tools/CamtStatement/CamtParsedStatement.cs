// <copyright file="CamtParsedStatement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.CamtStatement;

/// <summary>A statement read from a document, before it is numbered.</summary>
/// <param name="Header">The header.</param>
/// <param name="Movements">The movements, in the order of the file.</param>
internal sealed record CamtParsedStatement(CamtStatementDto Header, IReadOnlyList<CamtMovementDto> Movements);
