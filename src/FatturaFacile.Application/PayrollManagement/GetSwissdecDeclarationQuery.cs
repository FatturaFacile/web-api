// <copyright file="GetSwissdecDeclarationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Gets the salary declaration of a year.</summary>
/// <param name="Year">The year.</param>
/// <param name="Version">The version of the declaration (the default one when it is not sent).</param>
public sealed record GetSwissdecDeclarationQuery(int? Year, string? Version) : IQuery<SwissdecDeclarationDto>;
