<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * One message of a session: raw and sanitized text, rich cards, RAG citations, the facts that verified it and the guardrail verdict.
 *
 * @property string $session_id
 * @property int $sequence
 * @property string $sender_type
 * @property string|null $sender_user_id
 * @property string $content
 * @property string $sanitized_content
 * @property string|null $locale
 * @property list<array<string, mixed>>|null $cards
 * @property list<array<string, mixed>>|null $citations
 * @property list<array<string, mixed>>|null $verified_facts
 * @property string $guardrail_status
 * @property list<array<string, mixed>>|null $guardrail_notes
 * @property float|null $sentiment_score
 * @property int $tokens_in
 * @property int $tokens_out
 * @property int $latency_ms
 */
final class ChatbotMessage extends BaseEnterpriseModel
{
    protected $table = 'chatbot_messages';

    protected function casts(): array
    {
        return [
            'sequence' => 'integer',
            'cards' => 'array',
            'citations' => 'array',
            'verified_facts' => 'array',
            'guardrail_notes' => 'array',
            'sentiment_score' => 'float',
            'tokens_in' => 'integer',
            'tokens_out' => 'integer',
            'latency_ms' => 'integer',
        ];
    }
}
