// <copyright file="ListAdrDriversQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Lists the driver certificates.</summary>
public sealed record ListAdrDriversQuery : IQuery<IReadOnlyList<AdrDriverCertificateDto>>;
