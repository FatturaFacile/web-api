// <copyright file="IntercompanyMatrixEntityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// An entity of the quadrature matrix.
/// </summary>
/// <param name="TenantId">The entity.</param>
/// <param name="Name">Its name.</param>
public sealed record IntercompanyMatrixEntityDto(Guid TenantId, string Name);
