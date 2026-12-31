// <copyright file="CustomsMessage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs;

/// <summary>The message of a declaration for the channel of the company.</summary>
/// <param name="Content">The content.</param>
/// <param name="ContentType">Its media type.</param>
public sealed record CustomsMessage(string Content, string ContentType);
