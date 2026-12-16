// <copyright file="PostLeasePeriodsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LeaseAccounting.Posting;

/// <summary>Posts the periods of one lease that ended by a date. Each period has its own transaction.</summary>
/// <param name="Id">The lease.</param>
/// <param name="ThroughDate">The last date a period may end on.</param>
public sealed record PostLeasePeriodsCommand(Guid Id, Optional<DateOnly?> ThroughDate) : ICommand<IReadOnlyList<LeasePostingDto>>;
