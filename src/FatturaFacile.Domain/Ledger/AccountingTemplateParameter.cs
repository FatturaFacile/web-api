// <copyright file="AccountingTemplateParameter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// A parameter of an accounting template: an account the user binds, the amount or the tax rate.
/// </summary>
/// <param name="Key">The parameter key (lowercase letters, digits and underscores).</param>
/// <param name="Type">The parameter type, see <see cref="AccountingTemplateRules.ParameterTypes"/>.</param>
public sealed record AccountingTemplateParameter(string Key, string Type);
