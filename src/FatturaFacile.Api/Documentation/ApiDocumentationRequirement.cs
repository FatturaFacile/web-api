// <copyright file="ApiDocumentationRequirement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Authorization;

namespace FatturaFacile.Api.Documentation;

/// <summary>
/// The requirement to read the API documentation (Laravel "viewApiDocs" gate).
/// </summary>
public sealed class ApiDocumentationRequirement : IAuthorizationRequirement;
