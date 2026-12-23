// <copyright file="IntrastatFileDeclaration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intrastat;

namespace FatturaFacile.Application.Intrastat;

/// <summary>A declaration with its lines, as it goes into a file.</summary>
/// <param name="Declaration">The declaration.</param>
/// <param name="Lines">The lines, by section and number.</param>
public sealed record IntrastatFileDeclaration(IntrastatDeclaration Declaration, IReadOnlyList<IntrastatDeclarationLine> Lines);
