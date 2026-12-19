// <copyright file="ListLetterheadProfilesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Lists the letterhead profiles of the company, the default first and then by brand name.</summary>
public sealed record ListLetterheadProfilesQuery : IQuery<IReadOnlyList<PrintLetterheadProfileDto>>;
