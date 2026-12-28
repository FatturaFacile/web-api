// <copyright file="ListDataSourcesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>Lists the datasets the user can read.</summary>
public sealed record ListDataSourcesQuery : IRequest<DataSourcesDto>;
