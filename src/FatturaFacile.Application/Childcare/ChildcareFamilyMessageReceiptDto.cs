// <copyright file="ChildcareFamilyMessageReceiptDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Childcare;

/// <summary>The identifier of a message sent by a family.</summary>
/// <param name="Id">The message.</param>
public sealed record ChildcareFamilyMessageReceiptDto(Guid Id);
