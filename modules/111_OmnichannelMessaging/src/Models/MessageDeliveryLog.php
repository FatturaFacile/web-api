<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\OmnichannelMessaging\Domain\Enums\ChannelType;
use Modules\OmnichannelMessaging\Domain\Enums\DeliveryStatus;
use Modules\OmnichannelMessaging\Domain\Enums\MessageCategory;
use Modules\OmnichannelMessaging\Domain\Enums\MessageDirection;

/**
 * One message of a thread, in either direction, with its delivery receipts. A fallback SMS points to the message it replaces through parent_message_id.
 * System rows (is_system) are internal audit lines such as "the customer confirmed the appointment".
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $thread_id
 * @property string|null $account_id
 * @property string|null $template_id
 * @property ChannelType $channel_type
 * @property MessageDirection $direction
 * @property string|null $external_message_id
 * @property string|null $sender_identifier
 * @property string|null $recipient_identifier
 * @property string $message_body
 * @property string|null $attachment_document_type
 * @property string|null $attachment_storage_path
 * @property string|null $payment_link_url
 * @property MessageCategory|null $category
 * @property array<string, mixed>|null $interactive_payload
 * @property DeliveryStatus $delivery_status
 * @property string|null $failure_reason
 * @property bool $is_fallback_attempt
 * @property bool $is_system
 * @property string|null $parent_message_id
 * @property string $cost_credits_used
 * @property CarbonInterface|null $queued_at
 * @property CarbonInterface|null $sent_at
 * @property CarbonInterface|null $delivered_at
 * @property CarbonInterface|null $read_at
 * @property CarbonInterface|null $replied_at
 * @property CarbonInterface|null $created_at
 */
final class MessageDeliveryLog extends BaseEnterpriseModel
{
    protected $table = 'omni_message_delivery_logs';

    protected function casts(): array
    {
        return [
            'channel_type' => ChannelType::class,
            'direction' => MessageDirection::class,
            'category' => MessageCategory::class,
            'delivery_status' => DeliveryStatus::class,
            'interactive_payload' => 'array',
            'is_fallback_attempt' => 'boolean',
            'is_system' => 'boolean',
            'cost_credits_used' => 'decimal:4',
            'queued_at' => 'datetime',
            'sent_at' => 'datetime',
            'delivered_at' => 'datetime',
            'read_at' => 'datetime',
            'replied_at' => 'datetime',
        ];
    }

    /** @return BelongsTo<ConversationThread, $this> */
    public function thread(): BelongsTo
    {
        return $this->belongsTo(ConversationThread::class, 'thread_id');
    }

    /** @return BelongsTo<OmnichannelMessagingAccount, $this> */
    public function account(): BelongsTo
    {
        return $this->belongsTo(OmnichannelMessagingAccount::class, 'account_id');
    }

    /** @return BelongsTo<ApprovedMessageTemplate, $this> */
    public function template(): BelongsTo
    {
        return $this->belongsTo(ApprovedMessageTemplate::class, 'template_id');
    }

    /** @return BelongsTo<self, $this> */
    public function parent(): BelongsTo
    {
        return $this->belongsTo(self::class, 'parent_message_id');
    }

    /** @return HasMany<self, $this> */
    public function fallbacks(): HasMany
    {
        return $this->hasMany(self::class, 'parent_message_id');
    }
}
