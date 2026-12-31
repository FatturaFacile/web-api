// <copyright file="MemberDocumentFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Members;

/// <summary>The values of a document, as submitted.</summary>
/// <param name="Title">The title.</param>
/// <param name="Category">The category.</param>
/// <param name="ExpiresOn">The expiry (yyyy-MM-dd).</param>
/// <param name="VisibleToMember">Whether the member sees it.</param>
public sealed record MemberDocumentFields(string? Title, string? Category, string? ExpiresOn, bool VisibleToMember);
