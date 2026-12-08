// <copyright file="ApprovalMatrixRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// A condition of an approval matrix (table "approval_matrix_rules"). The procurement endpoints write one kind: the matrix
/// applies to the documents of one cost center.
/// </summary>
public sealed class ApprovalMatrixRule : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The field name of a cost center rule.
    /// </summary>
    public const string CostCenterField = "cost_center_id";

    /// <summary>
    /// The equality operator.
    /// </summary>
    public const string EqualsOperator = "=";

    /// <summary>
    /// The maximum length of the field name and of the operator.
    /// </summary>
    public const int TextMaxLength = 255;

    /// <summary>
    /// Initializes a new instance of the <see cref="ApprovalMatrixRule"/> class.
    /// </summary>
    /// <param name="approvalMatrixId">The matrix.</param>
    /// <param name="fieldName">The field the rule tests.</param>
    /// <param name="ruleOperator">The comparison operator.</param>
    public ApprovalMatrixRule(Guid approvalMatrixId, string fieldName, string ruleOperator)
    {
        if (approvalMatrixId == Guid.Empty)
        {
            throw new ArgumentException("The matrix is required.", nameof(approvalMatrixId));
        }

        ApprovalMatrixId = approvalMatrixId;
        FieldName = CatalogText.Required(fieldName, TextMaxLength, nameof(fieldName));
        Operator = CatalogText.Required(ruleOperator, TextMaxLength, nameof(ruleOperator));
    }

    private ApprovalMatrixRule()
    {
        FieldName = string.Empty;
        Operator = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the matrix.
    /// </summary>
    public Guid ApprovalMatrixId { get; }

    /// <summary>
    /// Gets the field the rule tests.
    /// </summary>
    public string FieldName { get; }

    /// <summary>
    /// Gets the comparison operator.
    /// </summary>
    public string Operator { get; }

    /// <summary>
    /// Gets the text the field is compared with.
    /// </summary>
    public string? ValueString { get; private set; }

    /// <summary>
    /// Gets the number the field is compared with (reserved).
    /// </summary>
    public decimal? ValueNumeric { get; }

    /// <summary>
    /// Gets the JSON value the field is compared with (reserved).
    /// </summary>
    public string? ValueJson { get; }

    /// <summary>
    /// Gets the cost center of a cost center rule.
    /// </summary>
    public Guid? CostCenterId { get; private set; }

    /// <summary>
    /// Creates the rule that restricts a matrix to a cost center.
    /// </summary>
    /// <param name="approvalMatrixId">The matrix.</param>
    /// <param name="costCenterId">The cost center.</param>
    /// <returns>The rule.</returns>
    public static ApprovalMatrixRule ForCostCenter(Guid approvalMatrixId, Guid costCenterId)
    {
        return new ApprovalMatrixRule(approvalMatrixId, CostCenterField, EqualsOperator)
        {
            ValueString = costCenterId.ToString("D", CultureInfo.InvariantCulture),
            CostCenterId = costCenterId,
        };
    }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
