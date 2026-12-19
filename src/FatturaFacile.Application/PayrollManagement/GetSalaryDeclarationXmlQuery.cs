// <copyright file="GetSalaryDeclarationXmlQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Builds the yearly salary declaration as an XML file.</summary>
/// <param name="Year">The year.</param>
/// <param name="Version">The version of the layout, 6.0 when none.</param>
public sealed record GetSalaryDeclarationXmlQuery(int? Year, string? Version) : IQuery<PayrollDownloadFile>;
