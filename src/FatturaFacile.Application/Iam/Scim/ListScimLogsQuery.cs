// <copyright file="ListScimLogsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Lists the SCIM provisioning log of the active tenant, newest first.
/// </summary>
/// <param name="Resource">Only this resource kind ("user" or "group").</param>
/// <param name="Status">Only this outcome ("success" or "failure").</param>
/// <param name="Operation">Only this operation (create, replace, patch, delete).</param>
/// <param name="Page">The page, from 1.</param>
/// <param name="PerPage">The page size, 5 to 100.</param>
public sealed record ListScimLogsQuery(string? Resource, string? Status, string? Operation, int Page = 1, int PerPage = 25) : IQuery<ScimLogPage>;
