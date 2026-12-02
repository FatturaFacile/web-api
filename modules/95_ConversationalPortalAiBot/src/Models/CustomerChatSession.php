<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;

/**
 * A conversation bound to the tenant and, when authenticated, to the customer or supplier account. The binding is set once at creation from the verified session and never changes.
 *
 * @property string|null $channel_config_id
 * @property string $channel
 * @property string $party_role
 * @property string|null $account_id
 * @property string|null $user_id
 * @property string|null $external_identity
 * @property string|null $access_token_hash
 * @property string $locale
 * @property string $status
 * @property float|null $sentiment_score
 * @property int $fallback_count
 * @property int $blocked_input_count
 * @property string|null $context_summary
 * @property array<string, mixed>|null $metadata
 * @property int|null $rating
 * @property string|null $rating_comment
 * @property Carbon|null $started_at
 * @property Carbon|null $last_activity_at
 * @property Carbon|null $closed_at
 */
final class CustomerChatSession extends BaseEnterpriseModel
{
    protected $table = 'chatbot_sessions';

    protected $hidden = ['access_token_hash'];

    protected function casts(): array
    {
        return [
            'sentiment_score' => 'float',
            'fallback_count' => 'integer',
            'blocked_input_count' => 'integer',
            'metadata' => 'array',
            'rating' => 'integer',
            'started_at' => 'datetime',
            'last_activity_at' => 'datetime',
            'closed_at' => 'datetime',
        ];
    }

    /**
     * @return HasMany<ChatbotMessage, $this>
     */
    public function messages(): HasMany
    {
        return $this->hasMany(ChatbotMessage::class, 'session_id');
    }
}
