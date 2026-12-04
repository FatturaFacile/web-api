<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Models;

use App\Models\Contact;
use App\Models\User;
use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Database\Eloquent\Relations\HasOne;
use Modules\OmnichannelMessaging\Domain\Enums\ChannelType;
use Modules\OmnichannelMessaging\Domain\Enums\LinkedEntityType;
use Modules\OmnichannelMessaging\Domain\Enums\ThreadStatus;

/**
 * One conversation with a customer on one phone number or Telegram chat, optionally tied to the invoice, quote, appointment, ticket, order or contact
 * it started from. Several operators share the thread through the assignment.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string|null $contact_id
 * @property string|null $account_id
 * @property string|null $recipient_phone_e164
 * @property string|null $recipient_telegram_chat_id
 * @property LinkedEntityType|null $linked_entity_type
 * @property string|null $linked_entity_id
 * @property ChannelType $preferred_channel
 * @property string|null $assigned_user_id
 * @property ThreadStatus $status
 * @property int $unread_count
 * @property CarbonInterface|null $last_message_at
 * @property CarbonInterface|null $last_inbound_at
 * @property CarbonInterface|null $created_at
 */
final class ConversationThread extends BaseEnterpriseModel
{
    protected $table = 'omni_conversation_threads';

    protected function casts(): array
    {
        return [
            'linked_entity_type' => LinkedEntityType::class,
            'preferred_channel' => ChannelType::class,
            'status' => ThreadStatus::class,
            'unread_count' => 'integer',
            'last_message_at' => 'datetime',
            'last_inbound_at' => 'datetime',
        ];
    }

    /** @return BelongsTo<Contact, $this> */
    public function contact(): BelongsTo
    {
        return $this->belongsTo(Contact::class, 'contact_id');
    }

    /** @return BelongsTo<OmnichannelMessagingAccount, $this> */
    public function account(): BelongsTo
    {
        return $this->belongsTo(OmnichannelMessagingAccount::class, 'account_id');
    }

    /** @return BelongsTo<User, $this> */
    public function assignedUser(): BelongsTo
    {
        return $this->belongsTo(User::class, 'assigned_user_id');
    }

    /** @return HasMany<MessageDeliveryLog, $this> */
    public function messages(): HasMany
    {
        return $this->hasMany(MessageDeliveryLog::class, 'thread_id');
    }

    /** @return HasOne<MessageDeliveryLog, $this> */
    public function latestMessage(): HasOne
    {
        return $this->hasOne(MessageDeliveryLog::class, 'thread_id')->latestOfMany('created_at');
    }
}
