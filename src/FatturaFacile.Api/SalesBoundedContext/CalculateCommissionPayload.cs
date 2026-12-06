// <copyright file="CalculateCommissionPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.BoundedContext.Commissions;
using FluentValidation;

namespace FatturaFacile.Api.SalesBoundedContext;

/// <summary>
/// The body of the "POST /api/v1/sales-bounded-context/commissions" request, read field by field so that every type error is reported at once.
/// </summary>
public sealed class CalculateCommissionPayload
{
    private readonly JsonFieldReader _reader;
    private readonly CalculateCommissionCommand _command;

    private CalculateCommissionPayload(JsonFieldReader reader, CalculateCommissionCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static CalculateCommissionPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new CalculateCommissionCommand
        {
            StatementNumber = reader.ReadString(body, "statement_number"),
            AgentName = reader.ReadString(body, "agent_name"),
            AgentJurisdiction = reader.ReadString(body, "agent_jurisdiction"),
            AccrualBasis = reader.ReadString(body, "accrual_basis"),
            PeriodLabel = reader.ReadString(body, "period_label"),
            Currency = reader.ReadString(body, "currency"),
            CommissionableBase = reader.ReadDecimal(body, "commissionable_base"),
            TierRules = reader.ReadStructure(body, "tier_rules"),
            SplitOverridePct = reader.ReadDecimal(body, "split_override_pct"),
        };
        return new CalculateCommissionPayload(reader, command);
    }

    /// <summary>
    /// Builds the command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<CalculateCommissionCommand> EnsureTypesAsync(IValidator<CalculateCommissionCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);
}
