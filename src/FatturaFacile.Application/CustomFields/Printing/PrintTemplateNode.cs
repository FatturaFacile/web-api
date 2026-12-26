// <copyright file="PrintTemplateNode.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>A parsed piece of a template.</summary>
/// <param name="Kind">text, var, if, unless or each.</param>
/// <param name="Value">The text or the expression.</param>
/// <param name="Branch">The content of a block.</param>
public sealed record PrintTemplateNode(string Kind, string Value, PrintTemplateBranch? Branch = null);
