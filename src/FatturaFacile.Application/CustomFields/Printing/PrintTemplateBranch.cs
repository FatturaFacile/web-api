// <copyright file="PrintTemplateBranch.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>The content of a block and what follows its "else".</summary>
/// <param name="Nodes">The content.</param>
/// <param name="Otherwise">The content after "else".</param>
public sealed record PrintTemplateBranch(IReadOnlyList<PrintTemplateNode> Nodes, IReadOnlyList<PrintTemplateNode> Otherwise);
