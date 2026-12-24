// <copyright file="IntrastatRecordField.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intrastat;

/// <summary>A fixed-position field of a record of the telematic file.</summary>
/// <param name="Start">The position of the first character, from 1.</param>
/// <param name="Length">The number of characters.</param>
/// <param name="Kind">'X' alphanumeric, '9' numeric, 'S' numeric with the sign in the last digit.</param>
/// <param name="Name">The name of the value.</param>
public sealed record IntrastatRecordField(int Start, int Length, char Kind, string Name);
