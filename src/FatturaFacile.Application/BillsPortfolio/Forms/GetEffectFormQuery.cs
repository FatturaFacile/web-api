// <copyright file="GetEffectFormQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.BillsPortfolio.Attachments;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BillsPortfolio.Forms;

/// <summary>Prints the form of a bill.</summary>
/// <param name="Id">The effect.</param>
/// <param name="Language">The language: it (default), de, fr or en.</param>
public sealed record GetEffectFormQuery(Guid Id, string? Language) : IQuery<ScanFile>;
