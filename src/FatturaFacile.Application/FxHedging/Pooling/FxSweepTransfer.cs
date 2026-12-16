// <copyright file="FxSweepTransfer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>The planned transfer of one participant; it is signed from the participant: positive pays up to the master account, negative is funded down.</summary>
/// <param name="ParticipantId">The participant.</param>
/// <param name="BalanceBefore">The balance of the account before the sweep.</param>
/// <param name="TransferAmount">The amount transferred.</param>
/// <param name="BalanceAfter">The balance of the account after the sweep (unchanged when the offset is virtual).</param>
/// <param name="Direction">The direction, see <see cref="FatturaFacile.Domain.FxHedging.FxSweepDirections"/>.</param>
/// <param name="IsVirtual">Whether the offset is virtual.</param>
public sealed record FxSweepTransfer(Guid ParticipantId, decimal BalanceBefore, decimal TransferAmount, decimal BalanceAfter, string Direction, bool IsVirtual);
