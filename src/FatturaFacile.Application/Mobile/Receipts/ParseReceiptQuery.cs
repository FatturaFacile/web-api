// <copyright file="ParseReceiptQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Mobile.Receipts;

/// <summary>
/// Reads the expense fields out of the OCR text of a receipt (Laravel "MobileReceiptController@parse").
/// </summary>
/// <param name="Text">The text, 10000 characters at most.</param>
public sealed record ParseReceiptQuery(string? Text) : IQuery<ReceiptParseResult>;
