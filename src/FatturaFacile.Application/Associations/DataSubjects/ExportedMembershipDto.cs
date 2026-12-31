// <copyright file="ExportedMembershipDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.DataSubjects;

/// <summary>A membership of the exported person.</summary>
/// <param name="CardNumber">The card number.</param>
/// <param name="Status">The status.</param>
/// <param name="ValidFrom">The start.</param>
/// <param name="ValidTo">The end.</param>
public sealed record ExportedMembershipDto(string? CardNumber, string Status, DateOnly ValidFrom, DateOnly ValidTo);
