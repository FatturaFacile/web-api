// <copyright file="GetStorageUsageQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Gets the storage quota and the bytes in use.</summary>
public sealed record GetStorageUsageQuery : IRequest<DmsStorageUsageDto>;
