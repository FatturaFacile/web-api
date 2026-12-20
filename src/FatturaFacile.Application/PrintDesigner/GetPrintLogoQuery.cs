// <copyright file="GetPrintLogoQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Reads a stored logo.</summary>
/// <param name="Name">The file name returned by the upload.</param>
public sealed record GetPrintLogoQuery(string Name) : IQuery<PrintLogoFile>;
