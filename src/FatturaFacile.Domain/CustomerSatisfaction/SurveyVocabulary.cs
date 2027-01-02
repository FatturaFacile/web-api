// <copyright file="SurveyVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CustomerSatisfaction;

/// <summary>
/// The codes of the customer satisfaction module; their labels are in the seeded "customerSatisfaction." dictionary.
/// </summary>
public static class SurveyVocabulary
{
    /// <summary>Net Promoter Score, 0 to 10.</summary>
    public const string Nps = "nps";

    /// <summary>Customer satisfaction, 1 to 5.</summary>
    public const string Csat = "csat";

    /// <summary>Customer effort score, 1 to 7.</summary>
    public const string Ces = "ces";

    /// <summary>A helpdesk ticket was closed.</summary>
    public const string TicketClosed = "ticket_closed";

    /// <summary>An order was delivered.</summary>
    public const string OrderDelivered = "order_delivered";

    /// <summary>A field intervention was signed.</summary>
    public const string FieldInterventionSigned = "field_intervention_signed";

    /// <summary>An onboarding was completed.</summary>
    public const string OnboardingCompleted = "onboarding_completed";

    /// <summary>The semi-annual relationship survey of an active client.</summary>
    public const string SemiAnnualActiveClient = "semi_annual_active_client";

    /// <summary>Email channel.</summary>
    public const string Email = "email";

    /// <summary>SMS channel.</summary>
    public const string Sms = "sms";

    /// <summary>WhatsApp channel.</summary>
    public const string Whatsapp = "whatsapp";

    /// <summary>Waiting for its send time.</summary>
    public const string Scheduled = "scheduled";

    /// <summary>Handed to the provider.</summary>
    public const string Sent = "sent";

    /// <summary>Confirmed by the provider.</summary>
    public const string Delivered = "delivered";

    /// <summary>Answered by the customer.</summary>
    public const string Responded = "responded";

    /// <summary>Held back by the fatigue cooldown.</summary>
    public const string Throttled = "throttled";

    /// <summary>Not sent: opt-out or no contact details.</summary>
    public const string Suppressed = "suppressed";

    /// <summary>The provider refused the message.</summary>
    public const string Failed = "failed";

    /// <summary>The link is no longer valid.</summary>
    public const string Expired = "expired";

    /// <summary>The customer was surveyed too recently.</summary>
    public const string CooldownActive = "cooldown_active";

    /// <summary>The customer opted out.</summary>
    public const string OptOut = "opt_out";

    /// <summary>The customer has no address on any channel of the rule.</summary>
    public const string MissingContact = "missing_contact";

    /// <summary>Gets the instruments.</summary>
    public static IReadOnlyList<string> SurveyTypes { get; } = [Nps, Csat, Ces];

    /// <summary>Gets the ERP events that can trigger a survey.</summary>
    public static IReadOnlyList<string> TriggerEvents { get; } = [TicketClosed, OrderDelivered, FieldInterventionSigned, OnboardingCompleted, SemiAnnualActiveClient];

    /// <summary>Gets the channels.</summary>
    public static IReadOnlyList<string> Channels { get; } = [Email, Sms, Whatsapp];

    /// <summary>Gets the dispatch statuses.</summary>
    public static IReadOnlyList<string> DispatchStatuses { get; } = [Scheduled, Sent, Delivered, Responded, Throttled, Suppressed, Failed, Expired];

    /// <summary>Gets the statuses that reached, or are about to reach, the customer: they count for the cooldown.</summary>
    public static IReadOnlyList<string> CountingStatuses { get; } = [Scheduled, Sent, Delivered, Responded];

    /// <summary>Gets the throttle reasons.</summary>
    public static IReadOnlyList<string> ThrottleReasons { get; } = [CooldownActive, OptOut, MissingContact, "invalid_event"];

    /// <summary>Gets the answer bands.</summary>
    public static IReadOnlyList<string> Bands { get; } = ["promoter", "passive", "detractor", "satisfied", "neutral", "dissatisfied"];

    /// <summary>Gets the statuses of a recovery case.</summary>
    public static IReadOnlyList<string> RecoveryStatuses { get; } = ["open", "in_progress", "pending_customer", "resolved", "closed"];

    /// <summary>Gets the priorities of a recovery case.</summary>
    public static IReadOnlyList<string> RecoveryPriorities { get; } = ["high", "urgent"];

    /// <summary>Gets the dimensions of the analytics.</summary>
    public static IReadOnlyList<string> GroupBy { get; } = ["overall", "department", "technician", "product_line", "branch"];

    /// <summary>Gets the ways an answer can arrive.</summary>
    public static IReadOnlyList<string> SubmittedVia { get; } = ["one_click_link", "landing_page", "whatsapp_reply", "portal"];

    /// <summary>Gets the root causes offered when a detractor case is resolved.</summary>
    public static IReadOnlyList<string> RootCauses { get; } =
        ["product_defect", "delivery_delay", "service_quality", "billing_error", "communication", "pricing", "staff_behaviour", "process_complexity", "other"];
}
