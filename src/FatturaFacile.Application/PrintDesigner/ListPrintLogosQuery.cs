// <copyright file="ListPrintLogosQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Lists the logos stored for the company, the newest first, with the flag that tells whether a letterhead profile uses them.</summary>
public sealed record ListPrintLogosQuery : IQuery<IReadOnlyList<PrintLogoDto>>;
