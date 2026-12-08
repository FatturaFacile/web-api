// <copyright file="ItalianVatCuContent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ItalianVat;

/// <summary>
/// The recipient, reason and amounts of a certification as computed from the withholding register.
/// </summary>
/// <param name="Recipient">The recipient.</param>
/// <param name="ReasonCode">The reason (causale).</param>
/// <param name="Figures">The amounts.</param>
public sealed record ItalianVatCuContent(ItalianVatCuRecipient Recipient, string ReasonCode, ItalianVatCuFigures Figures);
