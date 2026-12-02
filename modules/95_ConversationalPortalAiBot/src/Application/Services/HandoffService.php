<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Application\Services;

use Carbon\CarbonImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Facades\DB;
use Illuminate\Validation\ValidationException;
use Modules\ConversationalPortalAiBot\Domain\Enums\HandoffStatus;
use Modules\ConversationalPortalAiBot\Domain\Enums\HandoffTrigger;
use Modules\ConversationalPortalAiBot\Domain\Enums\PartyRole;
use Modules\ConversationalPortalAiBot\Domain\Enums\SenderType;
use Modules\ConversationalPortalAiBot\Domain\Enums\SessionStatus;
use Modules\ConversationalPortalAiBot\Domain\Services\ChatLocales;
use Modules\ConversationalPortalAiBot\Domain\Services\HandoffSummaryBuilder;
use Modules\ConversationalPortalAiBot\Models\AuthenticatedBotToolCall;
use Modules\ConversationalPortalAiBot\Models\ChatbotChannelConfig;
use Modules\ConversationalPortalAiBot\Models\ChatbotMessage;
use Modules\ConversationalPortalAiBot\Models\CustomerChatSession;
use Modules\ConversationalPortalAiBot\Models\HumanAgentHandoff;
use Modules\ServiceManagement\DTOs\CreateTicketDTO;
use Modules\ServiceManagement\Services\TicketService;
use Throwable;

/**
 * Escalation of a conversation to the customer care and the operator side of it: the structured dossier, the queue with its SLA, claiming, replying into the
 * live chat and resolving. One open handoff exists per session; the dossier is built from the transcript, the audited tool calls and the verified facts.
 */
final class HandoffService
{
    public function __construct(
        private readonly HandoffSummaryBuilder $summaries,
        private readonly ChatSessionService $sessions,
        private readonly TicketService $tickets,
        private readonly ChannelDispatcher $dispatcher,
    ) {}

    /**
     * Opens the handoff of a session (or returns the open one) and tells the user that an operator joins.
     */
    public function open(CustomerChatSession $session, HandoffTrigger $trigger): HumanAgentHandoff
    {
        $existing = HumanAgentHandoff::query()->where('session_id', $session->id)->where('status', '!=', HandoffStatus::Resolved->value)->first();

        if ($existing !== null) {
            return $existing;
        }

        $messages = ChatbotMessage::query()->where('session_id', $session->id)->orderBy('sequence')->get();
        $transcript = $messages->map(static fn (ChatbotMessage $message): array => ['sender' => $message->sender_type, 'content' => $message->sanitized_content, 'sentiment' => $message->sentiment_score])->all();
        $facts = $messages->flatMap(static fn (ChatbotMessage $message): array => (array) $message->verified_facts)->all();
        $tools = AuthenticatedBotToolCall::query()->where('session_id', $session->id)->where('outcome', 'executed')->orderBy('created_at')->pluck('tool_name')->all();

        $summary = $this->summaries->build($trigger, $transcript, array_values($tools), array_values($facts));
        $summary['party_role'] = $session->party_role;
        $summary['account_id'] = $session->account_id;
        $summary['locale'] = $session->locale;
        $summary['channel'] = $session->channel;
        $priority = $this->summaries->priority($trigger, $session->sentiment_score);
        $sla = (int) config('portal_chatbot.handoff.sla_minutes.'.$priority->value, 240);

        $handoff = DB::transaction(function () use ($session, $trigger, $priority, $summary, $sla): HumanAgentHandoff {
            $handoff = HumanAgentHandoff::query()->create([
                'tenant_id' => $session->tenant_id,
                'session_id' => $session->id,
                'trigger_reason' => $trigger->value,
                'status' => HandoffStatus::Queued->value,
                'priority' => $priority->value,
                'queue' => (string) config('portal_chatbot.handoff.queue', 'customer_care'),
                'sentiment_score' => $session->sentiment_score,
                'summary' => $summary,
                'sla_due_at' => now()->addMinutes($sla),
            ]);

            $session->forceFill(['status' => SessionStatus::HandedOff->value])->save();

            return $handoff;
        });

        $this->sessions->appendMessage($session, SenderType::System, $this->notice($session), ['guardrail_notes' => [['type' => 'handoff', 'found' => $trigger->value, 'expected' => null]]]);
        $this->linkHelpdeskTicket($session, $handoff, $summary);

        return $handoff;
    }

    /**
     * @param  array{status?: string|null, mine?: bool|null, priority?: string|null}  $filters
     * @return LengthAwarePaginator<int, HumanAgentHandoff>
     */
    public function list(array $filters, ?string $userId, int $perPage = 25): LengthAwarePaginator
    {
        return HumanAgentHandoff::query()
            ->when(($filters['status'] ?? null) !== null, fn ($query) => $query->where('status', $filters['status']), fn ($query) => $query->where('status', '!=', HandoffStatus::Resolved->value))
            ->when(($filters['priority'] ?? null) !== null, fn ($query) => $query->where('priority', $filters['priority']))
            ->when(($filters['mine'] ?? false) === true && $userId !== null, fn ($query) => $query->where('assigned_user_id', $userId))
            ->orderByRaw("CASE priority WHEN 'urgent' THEN 0 WHEN 'high' THEN 1 WHEN 'normal' THEN 2 ELSE 3 END")
            ->orderBy('sla_due_at')
            ->paginate($perPage);
    }

    public function find(string $id): HumanAgentHandoff
    {
        return HumanAgentHandoff::query()->findOrFail($id);
    }

    public function claim(string $id, string $userId): HumanAgentHandoff
    {
        $handoff = $this->find($id);

        if ($handoff->status === HandoffStatus::Resolved->value) {
            throw ValidationException::withMessages(['status' => __('portal_chatbot.errors.handoff_resolved')]);
        }

        if ($handoff->assigned_user_id !== null && $handoff->assigned_user_id !== $userId) {
            throw ValidationException::withMessages(['status' => __('portal_chatbot.errors.handoff_claimed')]);
        }

        $handoff->forceFill([
            'assigned_user_id' => $userId,
            'status' => HandoffStatus::Assigned->value,
            'claimed_at' => $handoff->claimed_at ?? now(),
        ])->save();

        $session = $this->session($handoff);
        $this->sessions->appendMessage($session, SenderType::System, (string) __('portal_chatbot.handoff.operator_joined', [], ChatLocales::base($session->locale)));

        return $handoff;
    }

    /**
     * An operator message into the live chat; relayed to WhatsApp or Telegram when that is the channel of the conversation.
     */
    public function reply(string $id, string $userId, string $text): ChatbotMessage
    {
        $handoff = $this->find($id);

        if ($handoff->status === HandoffStatus::Resolved->value) {
            throw ValidationException::withMessages(['status' => __('portal_chatbot.errors.handoff_resolved')]);
        }

        if ($handoff->assigned_user_id !== null && $handoff->assigned_user_id !== $userId) {
            throw ValidationException::withMessages(['status' => __('portal_chatbot.errors.handoff_claimed')]);
        }

        if ($handoff->assigned_user_id === null) {
            $this->claim($id, $userId);
            $handoff->refresh();
        }

        $session = $this->session($handoff);
        $message = $this->sessions->appendMessage($session, SenderType::HumanAgent, $text, ['sender_user_id' => $userId]);
        $handoff->forceFill(['status' => HandoffStatus::InProgress->value])->save();

        $this->dispatcher->deliver($session, $text);

        return $message;
    }

    public function resolve(string $id, string $userId, ?string $note): HumanAgentHandoff
    {
        $handoff = $this->find($id);
        $handoff->forceFill([
            'status' => HandoffStatus::Resolved->value,
            'assigned_user_id' => $handoff->assigned_user_id ?? $userId,
            'resolved_at' => now(),
            'resolution_note' => $note,
        ])->save();

        $session = $this->session($handoff);
        $session->forceFill(['status' => SessionStatus::Resolved->value])->save();
        $this->sessions->appendMessage($session, SenderType::System, (string) __('portal_chatbot.handoff.resolved', [], ChatLocales::base($session->locale)));

        return $handoff;
    }

    /**
     * The handoff of a session, as the user's own client asks for it (status of the live takeover).
     */
    public function forSession(CustomerChatSession $session): ?HumanAgentHandoff
    {
        return HumanAgentHandoff::query()->where('session_id', $session->id)->latest('created_at')->first();
    }

    public function session(HumanAgentHandoff $handoff): CustomerChatSession
    {
        return CustomerChatSession::query()->where('tenant_id', $handoff->tenant_id)->findOrFail($handoff->session_id);
    }

    private function notice(CustomerChatSession $session): string
    {
        $key = $this->withinBusinessHours($session) ? 'portal_chatbot.handoff.queued' : 'portal_chatbot.handoff.offline';

        return (string) __($key, [], ChatLocales::base($session->locale));
    }

    /**
     * Business hours of the channel: `{timezone, windows: [{days: [1..7], from: "HH:MM", to: "HH:MM"}]}`; without hours the desk is considered always staffed.
     */
    private function withinBusinessHours(CustomerChatSession $session): bool
    {
        $config = $session->channel_config_id === null ? null : ChatbotChannelConfig::query()->find($session->channel_config_id);
        $hours = (array) ($config?->business_hours ?? []);
        $windows = (array) ($hours['windows'] ?? []);

        if ($windows === []) {
            return true;
        }

        $now = CarbonImmutable::now((string) ($hours['timezone'] ?? config('app.timezone', 'UTC')));

        foreach ($windows as $window) {
            if (! in_array($now->dayOfWeekIso, (array) ($window['days'] ?? []), true)) {
                continue;
            }

            $from = CarbonImmutable::parse($now->toDateString().' '.($window['from'] ?? '00:00'), $now->timezone);
            $to = CarbonImmutable::parse($now->toDateString().' '.($window['to'] ?? '23:59'), $now->timezone);

            if ($now >= $from && $now <= $to) {
                return true;
            }
        }

        return false;
    }

    /**
     * Mirrors the handoff in the helpdesk of a customer (Mod 083 / 301) so the operator also finds it in the ticket queue. Best effort: the handoff stands without it.
     *
     * @param  array<string, mixed>  $summary
     */
    private function linkHelpdeskTicket(CustomerChatSession $session, HumanAgentHandoff $handoff, array $summary): void
    {
        if ($session->party_role !== PartyRole::Customer->value || $session->account_id === null) {
            return;
        }

        try {
            $ticket = $this->tickets->createTicket(new CreateTicketDTO(
                tenantId: (string) $session->tenant_id,
                companyId: (string) $session->tenant_id,
                title: (string) __('portal_chatbot.handoff.ticket_title', ['reason' => $handoff->trigger_reason], 'en'),
                description: (string) ($summary['intent'] ?? ''),
                customerId: $session->account_id,
                priority: in_array($handoff->priority, ['urgent', 'high'], true) ? 'high' : 'medium',
                channel: 'chatbot',
                metadata: ['chatbot_handoff_id' => $handoff->id, 'chatbot_session_id' => $session->id, 'summary' => $summary],
                tags: ['chatbot', 'handoff'],
            ));

            $handoff->forceFill(['helpdesk_ticket_id' => $ticket->id])->save();
        } catch (Throwable $exception) {
            report($exception);
        }
    }
}
