// <copyright file="ChatConversations.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Assistant.Commands;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Application.Reports.Links;
using FatturaFacile.Application.Workflows.Instances;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Exceptions;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Link previews and assistant questions asked from a chat, always with the rights of the linked member.</summary>
/// <param name="actors">The people behind the chat accounts.</param>
/// <param name="gate">The module access gate.</param>
/// <param name="subjects">The documents.</param>
/// <param name="users">The languages of the members.</param>
/// <param name="cards">The chat texts.</param>
/// <param name="tenant">The active company.</param>
/// <param name="acting">The acting member.</param>
/// <param name="sender">The mediator.</param>
/// <param name="links">The web application address.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of a conversation.")]
public sealed class ChatConversations(
    ChatActors actors,
    IModuleAccessGate gate,
    IWorkflowSubjectDirectory subjects,
    IUserDirectory users,
    ApprovalCards cards,
    ITenantProvider tenant,
    IActingUser acting,
    ISender sender,
    IOptions<ReportLinkOptions> links)
{
    private const string AssistantModule = "assistant";

    private const int MaxRows = 5;

    private const int MaxLinks = 5;

    private static readonly (string Segment, string Type)[] Segments =
    [
        ("purchase-orders", "purchase_order"),
        ("purchase-requisitions", "purchase_requisition"),
        ("sales-quotes", "sales_quote"),
        ("expense-reports", "expense_report"),
        ("passive-invoices", "passive_invoice"),
        ("documents", "dms_document"),
        ("projects", "project"),
    ];

    /// <summary>Previews the ERP links the member may read.</summary>
    /// <param name="platform">The platform.</param>
    /// <param name="externalUserId">The person on the platform.</param>
    /// <param name="urls">The links.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The previews by address; other links and refused records are left out.</returns>
    public Task<IReadOnlyDictionary<string, ChatPreview>> PreviewAsync(string platform, string externalUserId, IReadOnlyList<string> urls, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(urls);
        return PreviewCoreAsync(platform, externalUserId, urls, cancellationToken);
    }

    /// <summary>Answers a question with the read-only assistant.</summary>
    /// <param name="platform">The platform.</param>
    /// <param name="externalUserId">The person on the platform.</param>
    /// <param name="question">The question.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer text.</returns>
    public async Task<string> AnswerAsync(string platform, string externalUserId, string question, CancellationToken cancellationToken)
    {
        if (await actors.MemberAsync(platform, externalUserId, cancellationToken).ConfigureAwait(false) is not { } userId)
        {
            return await cards.TextAsync("not_linked", "Link your account in the ERP first.", locale: null, cancellationToken).ConfigureAwait(false);
        }

        var locale = (await users.FindAsync(userId, cancellationToken).ConfigureAwait(false))?.Locale;
        var unavailable = await cards.TextAsync("assistant_unavailable", "The assistant cannot answer that.", locale, cancellationToken).ConfigureAwait(false);
        if (!await gate.AllowsAsync(userId, tenant.TenantId, AssistantModule, ModuleAccessLevel.Read, cancellationToken).ConfigureAwait(false))
        {
            return unavailable;
        }

        using (acting.ActAs(userId))
        {
            try
            {
                var answer = await sender.Send(new AskAssistantCommand(question, ThreadId: null), cancellationToken).ConfigureAwait(false);
                var text = new StringBuilder(answer.Description ?? unavailable);
                foreach (var row in answer.Rows.Take(MaxRows))
                {
                    _ = text.Append('\n').AppendJoin(" | ", row.Values.Select(v => Convert.ToString(v, CultureInfo.InvariantCulture)));
                }

                return text.ToString();
            }
            catch (Exception exception) when (exception is DomainException or ValidationException)
            {
                return unavailable;
            }
        }
    }

    private async Task<IReadOnlyDictionary<string, ChatPreview>> PreviewCoreAsync(string platform, string externalUserId, IReadOnlyList<string> urls, CancellationToken cancellationToken)
    {
        var previews = new Dictionary<string, ChatPreview>(StringComparer.Ordinal);
        if (await actors.MemberAsync(platform, externalUserId, cancellationToken).ConfigureAwait(false) is not { } userId)
        {
            return previews;
        }

        foreach (var url in urls.Take(MaxLinks))
        {
            if (Parse(url) is not { } link || !await MayReadAsync(userId, link.Type, cancellationToken).ConfigureAwait(false))
            {
                continue;
            }

            var found = await subjects.LookupAsync(link.Type, [link.Id], cancellationToken).ConfigureAwait(false);
            if (found.TryGetValue(link.Id, out var facts))
            {
                var amount = facts.Amount is { } value ? (value.ToString("N2", CultureInfo.InvariantCulture) + " " + facts.Currency).TrimEnd() : string.Empty;
                previews[url] = new ChatPreview(facts.Label, amount, url);
            }
        }

        return previews;
    }

    private async Task<bool> MayReadAsync(Guid userId, string type, CancellationToken cancellationToken)
    {
        foreach (var module in WorkflowSubjects.Modules[type])
        {
            if (await gate.AllowsAsync(userId, tenant.TenantId, module, ModuleAccessLevel.Read, cancellationToken).ConfigureAwait(false))
            {
                return true;
            }
        }

        return false;
    }

    private (string Type, Guid Id)? Parse(string url)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var address)
            || !Uri.TryCreate(links.Value.FrontendUrl, UriKind.Absolute, out var application)
            || !string.Equals(address.Host, application.Host, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var parts = address.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries);
        for (var index = 0; index + 1 < parts.Length; index++)
        {
            var type = Segments.FirstOrDefault(s => string.Equals(s.Segment, parts[index], StringComparison.OrdinalIgnoreCase)).Type;
            if (type is not null && Guid.TryParse(parts[index + 1], out var id))
            {
                return (type, id);
            }
        }

        return null;
    }
}
