<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Domain\Services;

use Modules\ConversationalPortalAiBot\Domain\Enums\FactKind;
use Modules\ConversationalPortalAiBot\Domain\Enums\HandoffPriority;
use Modules\ConversationalPortalAiBot\Domain\Enums\HandoffTrigger;

/**
 * Builds the structured executive summary an operator reads before taking over: category and intent of the request, the verified references the bot
 * already confirmed, the sentiment trajectory and the actions already taken. It works on plain arrays so the rules are testable without a database.
 */
final class HandoffSummaryBuilder
{
    /** Category of the issue by the tool the bot used last. */
    private const array CATEGORIES = [
        'get_order_and_shipment_status' => 'orders',
        'get_account_statement_and_invoices' => 'invoices',
        'check_item_stock_and_pricing' => 'stock_pricing',
        'create_support_or_rma_ticket' => 'support',
        'book_service_or_sales_appointment' => 'appointments',
        'search_technical_docs_and_faqs' => 'documentation',
    ];

    /**
     * @param  list<array{sender: string, content: string, sentiment: float|null}>  $transcript  Oldest first.
     * @param  list<string>  $toolsExecuted  Names of the tools that ran, in order.
     * @param  list<array{kind: string, value: float|string, label: string, family: string|null}>  $verifiedFacts
     * @return array{category: string, intent: string, trigger: string, verified_entities: list<string>, sentiment_trajectory: list<float>, sentiment_latest: float|null, actions_taken: list<string>, turns: int}
     */
    public function build(HandoffTrigger $trigger, array $transcript, array $toolsExecuted, array $verifiedFacts): array
    {
        $userTurns = array_values(array_filter($transcript, static fn (array $entry): bool => $entry['sender'] === 'user'));
        $trajectory = array_values(array_map(
            static fn (array $entry): float => (float) $entry['sentiment'],
            array_filter($userTurns, static fn (array $entry): bool => $entry['sentiment'] !== null),
        ));
        $last = $toolsExecuted === [] ? null : $toolsExecuted[array_key_last($toolsExecuted)];
        $entities = [];

        foreach ($verifiedFacts as $fact) {
            if ($fact['kind'] === FactKind::Reference->value) {
                $entities[] = (string) $fact['value'];
            }
        }

        return [
            'category' => $last === null ? 'general' : (self::CATEGORIES[$last] ?? 'general'),
            'intent' => $userTurns === [] ? '' : mb_substr(trim($userTurns[array_key_last($userTurns)]['content']), 0, 300),
            'trigger' => $trigger->value,
            'verified_entities' => array_values(array_unique($entities)),
            'sentiment_trajectory' => $trajectory,
            'sentiment_latest' => $trajectory === [] ? null : $trajectory[array_key_last($trajectory)],
            'actions_taken' => array_values(array_unique($toolsExecuted)),
            'turns' => count($userTurns),
        ];
    }

    /**
     * Priority of the handoff: guardrail escalations and very unhappy customers are urgent, other negative or failing conversations are high.
     */
    public function priority(HandoffTrigger $trigger, ?float $sentiment): HandoffPriority
    {
        return match (true) {
            $trigger === HandoffTrigger::GuardrailEscalation, $sentiment !== null && $sentiment <= -0.75 => HandoffPriority::Urgent,
            $trigger === HandoffTrigger::NegativeSentiment, $trigger === HandoffTrigger::ToolFailure => HandoffPriority::High,
            $trigger === HandoffTrigger::ExplicitRequest => HandoffPriority::Normal,
            default => HandoffPriority::Normal,
        };
    }
}
