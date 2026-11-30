<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Application\Services;

use Illuminate\Support\Facades\App;
use Modules\ConversationalPortalAiBot\Application\Contracts\AiChatCompletionGatewayInterface;
use Modules\ConversationalPortalAiBot\Application\Dto\ChatCompletionRequest;
use Modules\ConversationalPortalAiBot\Application\Dto\ToolExecution;
use Modules\ConversationalPortalAiBot\Application\Dto\ToolResult;
use Modules\ConversationalPortalAiBot\Domain\Contracts\SentimentScorer;
use Modules\ConversationalPortalAiBot\Domain\Enums\GuardrailStatus;
use Modules\ConversationalPortalAiBot\Domain\Enums\HandoffTrigger;
use Modules\ConversationalPortalAiBot\Domain\Enums\SenderType;
use Modules\ConversationalPortalAiBot\Domain\Enums\SessionStatus;
use Modules\ConversationalPortalAiBot\Domain\Enums\ToolOutcome;
use Modules\ConversationalPortalAiBot\Domain\Services\ChatLocales;
use Modules\ConversationalPortalAiBot\Domain\Services\DeterministicFactGuardrail;
use Modules\ConversationalPortalAiBot\Domain\Services\PromptInjectionGuard;
use Modules\ConversationalPortalAiBot\Domain\ValueObjects\ActorSecurityContext;
use Modules\ConversationalPortalAiBot\Domain\ValueObjects\GuardrailResult;
use Modules\ConversationalPortalAiBot\Domain\ValueObjects\VerifiedFact;
use Modules\ConversationalPortalAiBot\Models\AuthenticatedBotToolCall;
use Modules\ConversationalPortalAiBot\Models\ChatbotChannelConfig;
use Modules\ConversationalPortalAiBot\Models\ChatbotMessage;
use Modules\ConversationalPortalAiBot\Models\CustomerChatSession;
use Modules\ConversationalPortalAiBot\Models\HumanAgentHandoff;
use Throwable;

/**
 * One conversation turn: input firewall, sentiment and explicit-human-request rules, the tool loop of the model under the security context of the account,
 * the deterministic fact guardrail over the candidate answer (one regeneration under strict grounding) and the automatic handoff rules.
 */
final class ChatOrchestrator
{
    private const int HISTORY = 12;

    public function __construct(
        private readonly AiChatCompletionGatewayInterface $gateway,
        private readonly ToolExecutionSandbox $sandbox,
        private readonly BotToolRegistry $registry,
        private readonly PromptInjectionGuard $firewall,
        private readonly DeterministicFactGuardrail $guardrail,
        private readonly SentimentScorer $sentiment,
        private readonly ChatSessionService $sessions,
        private readonly HandoffService $handoffs,
    ) {}

    /**
     * @return array{session: CustomerChatSession, handoff: HumanAgentHandoff|null}
     */
    public function handle(CustomerChatSession $session, ActorSecurityContext $actor, string $text, ?ChatbotChannelConfig $config = null): array
    {
        $previousLocale = App::getLocale();

        try {
            $session = $this->selectLanguage($session, $text, $config);
            $actor = $actor->withLocale($session->locale);
            App::setLocale(ChatLocales::base($session->locale));

            return $this->turn($session, $actor, $text, $config);
        } finally {
            App::setLocale($previousLocale);
        }
    }

    /**
     * @return array{session: CustomerChatSession, handoff: HumanAgentHandoff|null}
     */
    private function turn(CustomerChatSession $session, ActorSecurityContext $actor, string $text, ?ChatbotChannelConfig $config): array
    {
        $started = hrtime(true);
        $locale = ChatLocales::base($session->locale);
        $userMessage = $this->sessions->appendMessage($session, SenderType::User, $text);
        $clean = $userMessage->sanitized_content;
        $score = round($this->sentiment->score($clean, $locale), 2);
        $userMessage->forceFill(['sentiment_score' => $score])->save();
        $session->forceFill(['sentiment_score' => $session->sentiment_score === null ? $score : round(0.4 * $session->sentiment_score + 0.6 * $score, 2)])->save();

        if ($session->status === SessionStatus::HandedOff->value) {
            return ['session' => $session, 'handoff' => $this->handoffs->forSession($session)];
        }

        $verdict = $this->firewall->inspect($clean);

        if ($verdict->blocked) {
            return $this->refuse($session, $actor, $userMessage, $verdict->reasons, $config);
        }

        if ($this->asksForHuman($clean, $config)) {
            return ['session' => $session, 'handoff' => $this->handoffs->open($session, HandoffTrigger::ExplicitRequest)];
        }

        $threshold = (float) ($config->handoff_sentiment_threshold ?? config('portal_chatbot.handoff.sentiment_threshold', -0.4));

        if ($score <= $threshold || ($session->sentiment_score !== null && $session->sentiment_score <= $threshold)) {
            return ['session' => $session, 'handoff' => $this->handoffs->open($session, HandoffTrigger::NegativeSentiment)];
        }

        return $this->answer($session, $actor, $userMessage, $config, $started);
    }

    /**
     * @return array{session: CustomerChatSession, handoff: HumanAgentHandoff|null}
     */
    private function answer(CustomerChatSession $session, ActorSecurityContext $actor, ChatbotMessage $userMessage, ?ChatbotChannelConfig $config, int $started): array
    {
        $locale = ChatLocales::base($session->locale);
        $matrix = $config?->allowed_tools;
        $tools = $this->registry->definitionsFor($actor->partyRole, $matrix);
        $history = $this->history($session);
        $facts = $this->priorFacts($session);
        $executions = [];
        $text = null;
        $result = null;
        $injected = false;
        $failed = false;
        $understood = true;
        $tokensIn = 0;
        $tokensOut = 0;

        try {
            for ($round = 0; $round < (int) config('portal_chatbot.max_tool_rounds', 3); $round++) {
                $result = $this->gateway->complete($this->request($session, $actor, $config, $history, $tools, $executions));
                $tokensIn += $result->tokensIn;
                $tokensOut += $result->tokensOut;
                $understood = $result->understood;

                if (! $result->wantsTools()) {
                    $text = $result->text;

                    break;
                }

                foreach ($result->toolCalls as $call) {
                    $execution = $this->sandbox->run($session, $userMessage->id, $actor, $call, $matrix);
                    $injected = $injected || $execution->outcome === ToolOutcome::DeniedInjection;
                    $failed = $failed || $execution->outcome === ToolOutcome::Failed;

                    if ($execution->succeeded()) {
                        $executions[] = $execution;
                    }
                }

                if ($injected || $failed) {
                    break;
                }
            }
        } catch (Throwable $exception) {
            report($exception);
            $failed = true;
        }

        if ($injected) {
            return $this->refuse($session, $actor, $userMessage, ['parameter_smuggling'], $config);
        }

        if ($failed || ($text === null && $executions === [])) {
            $this->post($session, (string) __('portal_chatbot.reply.tool_failed'), ['guardrail_status' => GuardrailStatus::Verified->value]);

            return ['session' => $session, 'handoff' => $this->handoffs->open($session, $failed ? HandoffTrigger::ToolFailure : HandoffTrigger::ComplexQuery)];
        }

        $text ??= implode("\n", array_map(static fn (ToolExecution $execution): string => (string) __($execution->result?->message['key'] ?? 'portal_chatbot.reply.not_understood', $execution->result?->message['params'] ?? []), $executions));

        foreach ($executions as $execution) {
            $facts = [...$facts, ...($execution->result?->facts ?? [])];
        }

        $lexicon = ['stock_cues' => array_map('strval', (array) trans('portal_chatbot.lexicon.stock_cues')), 'statuses' => $this->statusLexicon()];
        $verdict = $this->guardrail->verify($text, $facts, $lexicon);

        if ($verdict->isBlocked() && $result !== null) {
            $verdict = $this->regenerate($session, $actor, $config, $history, $tools, $executions, $facts, $lexicon, $verdict);
        }

        $cards = [];
        $citations = [];

        foreach ($executions as $execution) {
            $cards = [...$cards, ...($execution->result?->cards ?? [])];
            $citations = [...$citations, ...($execution->result?->citations ?? [])];
        }

        if ($verdict->isBlocked()) {
            $cards = [];
            $citations = [];
            $verdict = new GuardrailResult(GuardrailStatus::Blocked, (string) __('portal_chatbot.reply.cannot_confirm'), $verdict->notes);
        }

        $turnFacts = [];

        foreach ($executions as $execution) {
            $turnFacts = [...$turnFacts, ...array_map(static fn (VerifiedFact $fact): array => $fact->toArray(), $execution->result?->facts ?? [])];
        }

        $this->post($session, $verdict->text, [
            'cards' => $cards === [] ? null : $cards,
            'citations' => $citations === [] ? null : $citations,
            'verified_facts' => $turnFacts === [] ? null : $turnFacts,
            'guardrail_status' => $verdict->status->value,
            'guardrail_notes' => $verdict->notes === [] ? null : $verdict->notes,
            'tokens_in' => $tokensIn,
            'tokens_out' => $tokensOut,
            'latency_ms' => (int) round((hrtime(true) - $started) / 1_000_000),
        ]);

        $session->forceFill([
            'fallback_count' => ! $understood && $executions === [] ? $session->fallback_count + 1 : 0,
            'context_summary' => $this->summary($session),
        ])->save();

        if ($verdict->isBlocked()) {
            return ['session' => $session, 'handoff' => $this->handoffs->open($session, HandoffTrigger::GuardrailEscalation)];
        }

        $maxFallbacks = (int) ($config->max_fallback_turns ?? config('portal_chatbot.handoff.max_fallback_turns', 3));

        if ($session->fallback_count >= $maxFallbacks) {
            return ['session' => $session, 'handoff' => $this->handoffs->open($session, HandoffTrigger::ComplexQuery)];
        }

        return ['session' => $session, 'handoff' => null];
    }

    /**
     * A second attempt under strict grounding. The tool results are the same; only the instruction to the model changes.
     *
     * @param  list<array{role: string, content: string}>  $history
     * @param  list<array{name: string, description: string, parameters: array<string, mixed>}>  $tools
     * @param  list<ToolExecution>  $executions
     * @param  list<VerifiedFact>  $facts
     * @param  array{stock_cues: list<string>, statuses: array<string, list<string>>}  $lexicon
     */
    private function regenerate(CustomerChatSession $session, ActorSecurityContext $actor, ?ChatbotChannelConfig $config, array $history, array $tools, array $executions, array $facts, array $lexicon, GuardrailResult $first): GuardrailResult
    {
        try {
            $second = $this->gateway->complete($this->request($session, $actor, $config, $history, $tools, $executions, true));
        } catch (Throwable $exception) {
            report($exception);

            return $first;
        }

        if ($second->text === null) {
            return $first;
        }

        $verdict = $this->guardrail->verify($second->text, $facts, $lexicon);

        return $verdict->isBlocked() ? $first : $verdict;
    }

    /**
     * @param  list<string>  $reasons
     * @return array{session: CustomerChatSession, handoff: HumanAgentHandoff|null}
     */
    private function refuse(CustomerChatSession $session, ActorSecurityContext $actor, ChatbotMessage $userMessage, array $reasons, ?ChatbotChannelConfig $config): array
    {
        AuthenticatedBotToolCall::query()->create([
            'tenant_id' => $actor->tenantId,
            'session_id' => $session->id,
            'message_id' => $userMessage->id,
            'tool_name' => 'input_firewall',
            'arguments' => ['reasons' => $reasons],
            'stripped_arguments' => null,
            'context_tenant_id' => $actor->tenantId,
            'context_account_id' => $actor->accountId,
            'party_role' => $actor->partyRole->value,
            'outcome' => ToolOutcome::DeniedInjection->value,
            'latency_ms' => 0,
            'error' => 'Blocked by the input firewall: '.implode(', ', $reasons),
        ]);

        $session->forceFill(['blocked_input_count' => $session->blocked_input_count + 1])->save();
        $this->post($session, (string) __('portal_chatbot.reply.blocked'), ['guardrail_status' => GuardrailStatus::Blocked->value, 'guardrail_notes' => [['type' => 'input_firewall', 'found' => implode(',', $reasons), 'expected' => null]]]);

        $limit = (int) config('portal_chatbot.handoff.max_blocked_inputs', 2);

        return ['session' => $session, 'handoff' => $session->blocked_input_count >= $limit ? $this->handoffs->open($session, HandoffTrigger::GuardrailEscalation) : null];
    }

    /**
     * @param  array<string, mixed>  $extra
     */
    private function post(CustomerChatSession $session, string $text, array $extra = []): ChatbotMessage
    {
        return $this->sessions->appendMessage($session, SenderType::Assistant, $text, $extra);
    }

    /**
     * @param  list<array{role: string, content: string}>  $history
     * @param  list<array{name: string, description: string, parameters: array<string, mixed>}>  $tools
     * @param  list<ToolExecution>  $executions
     */
    private function request(CustomerChatSession $session, ActorSecurityContext $actor, ?ChatbotChannelConfig $config, array $history, array $tools, array $executions, bool $strict = false): ChatCompletionRequest
    {
        $persona = (array) ($config?->persona ?? []);

        return new ChatCompletionRequest(
            systemPrompt: (string) __('portal_chatbot.system_prompt', [
                'name' => (string) ($persona['name'] ?? __('portal_chatbot.persona.default_name')),
                'tone' => (string) ($persona['tone'] ?? 'professional'),
                'role' => $actor->partyRole->value,
            ]),
            messages: $history,
            tools: $tools,
            toolResults: array_values(array_map(
                static fn (ToolExecution $execution): array => ['call' => $execution->call, 'result' => $execution->result ?? ToolResult::empty('portal_chatbot.reply.not_understood')],
                $executions,
            )),
            actor: $actor,
            strictGrounding: $strict,
        );
    }

    /**
     * @return list<array{role: string, content: string}>
     */
    private function history(CustomerChatSession $session): array
    {
        $messages = ChatbotMessage::query()->where('session_id', $session->id)->whereIn('sender_type', [SenderType::User->value, SenderType::Assistant->value, SenderType::HumanAgent->value])
            ->orderByDesc('sequence')->limit(self::HISTORY)->get()->reverse();

        return $messages->map(static fn (ChatbotMessage $message): array => [
            'role' => $message->sender_type === SenderType::User->value ? 'user' : 'assistant',
            'content' => $message->sanitized_content,
        ])->values()->all();
    }

    /**
     * Facts verified earlier in the session: a follow-up may quote them again.
     *
     * @return list<VerifiedFact>
     */
    private function priorFacts(CustomerChatSession $session): array
    {
        $facts = [];

        $messages = ChatbotMessage::query()->where('session_id', $session->id)->where('sender_type', SenderType::Assistant->value)->whereNotNull('verified_facts')
            ->orderByDesc('sequence')->limit(10)->get();

        foreach ($messages as $message) {
            foreach ((array) $message->verified_facts as $fact) {
                $facts[] = VerifiedFact::fromArray($fact);
            }
        }

        return $facts;
    }

    /**
     * @return array<string, list<string>>
     */
    private function statusLexicon(): array
    {
        $words = [];

        foreach ((array) trans('portal_chatbot.lexicon.statuses') as $canonical => $list) {
            $words[(string) $canonical] = array_map('strval', (array) $list);
        }

        return $words;
    }

    private function asksForHuman(string $text, ?ChatbotChannelConfig $config): bool
    {
        $needles = [];

        foreach ((array) config('portal_chatbot.handoff.human_request_keywords', []) as $list) {
            $needles = [...$needles, ...(array) $list];
        }

        $needles = [...$needles, ...(array) ($config?->human_request_triggers ?? [])];
        $lower = mb_strtolower($text);

        foreach ($needles as $needle) {
            if ($needle !== '' && str_contains($lower, mb_strtolower((string) $needle))) {
                return true;
            }
        }

        return false;
    }

    /**
     * The conversation language is detected on the first user message and kept when the channel enables it.
     */
    private function selectLanguage(CustomerChatSession $session, string $text, ?ChatbotChannelConfig $config): CustomerChatSession
    {
        $hasUserTurn = ChatbotMessage::query()->where('session_id', $session->id)->where('sender_type', SenderType::User->value)->exists();

        if ($hasUserTurn || ($session->metadata['locale_pinned'] ?? false) === true) {
            return $session;
        }

        $detected = ChatLocales::detect($text, $session->locale);
        $enabled = (array) ($config?->enabled_locales ?? ChatLocales::SUPPORTED);
        $regional = ChatLocales::regional($detected, $session->locale);

        if ($regional !== $session->locale && in_array($regional, $enabled, true)) {
            $session->forceFill(['locale' => $regional])->save();
        }

        return $session;
    }

    private function summary(CustomerChatSession $session): string
    {
        $recent = ChatbotMessage::query()->where('session_id', $session->id)->where('sender_type', SenderType::User->value)->orderByDesc('sequence')->limit(3)->pluck('sanitized_content')->reverse();

        return mb_substr(implode(' | ', $recent->map(static fn (string $line): string => mb_substr($line, 0, 100))->all()), 0, 600);
    }
}
