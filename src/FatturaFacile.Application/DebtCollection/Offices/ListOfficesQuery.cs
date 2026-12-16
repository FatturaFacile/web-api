// <copyright file="ListOfficesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.Offices;

/// <summary>Lists the enforcement offices by canton and name.</summary>
public sealed record ListOfficesQuery : IQuery<IReadOnlyList<EnforcementOfficeDto>>;
