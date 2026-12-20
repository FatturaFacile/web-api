// <copyright file="AssistantQuestionLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Assistant;

/// <summary>
/// Every question asked to the assistant, regardless of outcome, with its thread and user feedback ("assistant_question_logs").
/// </summary>
public sealed class AssistantQuestionLog : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the role name.
    /// </summary>
    public const int RoleMaxLength = 60;

    /// <summary>
    /// The maximum length of the resolver name.
    /// </summary>
    public const int ResolverMaxLength = 60;

    /// <summary>
    /// The maximum length of the query key.
    /// </summary>
    public const int QueryKeyMaxLength = 80;

    /// <summary>
    /// The maximum length of the outcome value.
    /// </summary>
    public const int OutcomeMaxLength = 20;

    /// <summary>
    /// The maximum length of the feedback rating.
    /// </summary>
    public const int FeedbackMaxLength = 20;

    /// <summary>
    /// The maximum length of the feedback comment.
    /// </summary>
    public const int FeedbackCommentMaxLength = 1000;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets or sets the optional conversation thread identifier.
    /// </summary>
    public Guid? ThreadId { get; set; }

    /// <summary>
    /// Gets or sets the caller user identifier.
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// Gets or sets the caller role in the tenant at the time of the question.
    /// </summary>
    public string? Role { get; set; }

    /// <summary>
    /// Gets or sets the natural-language question asked by the user.
    /// </summary>
    public string Question { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the resolver used (e.g. "keywords" or "model:...").
    /// </summary>
    public string Resolver { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the matched catalogue query key, if any.
    /// </summary>
    public string? QueryKey { get; set; }

    /// <summary>
    /// Gets or sets the validated integer parameters serialized as JSON.
    /// </summary>
    public string ParametersJson { get; set; } = "{}";

    /// <summary>
    /// Gets or sets the outcome, see <see cref="AssistantOutcomes"/>.
    /// </summary>
    public string Outcome { get; set; } = AssistantOutcomes.Unmatched;

    /// <summary>
    /// Gets or sets the number of rows returned.
    /// </summary>
    public int RowCount { get; set; }

    /// <summary>
    /// Gets or sets the user feedback rating, see <see cref="AssistantFeedbackRatings"/>.
    /// </summary>
    public string? Feedback { get; set; }

    /// <summary>
    /// Gets or sets the optional user feedback comment.
    /// </summary>
    public string? FeedbackComment { get; set; }

    /// <summary>
    /// Gets or sets the timestamp when feedback was recorded.
    /// </summary>
    public DateTime? FeedbackAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
