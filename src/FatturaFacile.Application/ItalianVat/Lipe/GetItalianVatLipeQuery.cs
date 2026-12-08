// <copyright file="GetItalianVatLipeQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.Lipe;

/// <summary>
/// One LIPE communication.
/// </summary>
/// <param name="Id">The identifier.</param>
public sealed record GetItalianVatLipeQuery(Guid Id) : IQuery<ItalianVatLipeDto>;
