// <copyright file="RunLeasePostingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LeaseAccounting.Posting;

/// <summary>Posts the periods of every active lease of the company.</summary>
/// <param name="ThroughDate">The last date a period may end on.</param>
public sealed record RunLeasePostingsCommand(Optional<DateOnly?> ThroughDate) : ICommand<IReadOnlyList<LeaseRunResultDto>>;
