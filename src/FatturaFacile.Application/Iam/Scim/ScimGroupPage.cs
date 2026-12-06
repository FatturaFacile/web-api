// <copyright file="ScimGroupPage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// A page of provisioned groups.
/// </summary>
/// <param name="Items">The groups.</param>
/// <param name="Total">The number of groups matching the filter.</param>
/// <param name="StartIndex">The 1-based index of the first group.</param>
public sealed record ScimGroupPage(IReadOnlyList<ScimGroupResource> Items, int Total, int StartIndex);
