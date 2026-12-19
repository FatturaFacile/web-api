// <copyright file="PrintTemplateState.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PrintDesigner;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>A template with its protected zones and version history, as loaded or as about to be saved.</summary>
/// <param name="Template">The template.</param>
/// <param name="Zones">The protected zones.</param>
/// <param name="Versions">The versions.</param>
public sealed record PrintTemplateState(PrintDocumentTemplate Template, IReadOnlyList<ProtectedRegulatoryZone> Zones, IReadOnlyList<PrintDocumentTemplateVersion> Versions);
