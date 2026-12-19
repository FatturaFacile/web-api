// <copyright file="DmsLinkRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>The record a new document is linked to.</summary>
/// <param name="Type">The type of the record.</param>
/// <param name="Id">The record.</param>
public sealed record DmsLinkRequest(string Type, Guid Id);
