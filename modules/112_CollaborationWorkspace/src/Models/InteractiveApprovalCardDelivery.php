<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Models;

use App\Models\User;
use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\CollaborationWorkspace\Domain\Enums\CardState;
use Modules\CollaborationWorkspace\Domain\Enums\PlatformType;

/**
 * An approval card sent into a chat: where it went, which message holds it and what became of it.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $approval_instance_id workflow instance of Mod 006
 * @property string|null $approval_step_id workflow step the card decides
 * @property string $recipient_user_id
 * @property PlatformType $platform_type
 * @property string|null $external_channel_or_chat_id
 * @property string|null $external_message_id
 * @property CardState $card_state
 * @property string|null $locale
 * @property string|null $action_comment
 * @property string|null $actioned_by_external_user_id
 * @property CarbonInterface|null $actioned_at
 * @property CarbonInterface|null $expires_at
 */
final class InteractiveApprovalCardDelivery extends BaseEnterpriseModel
{
    protected $table = 'interactive_approval_card_deliveries';

    protected function casts(): array
    {
        return [
            'platform_type' => PlatformType::class,
            'card_state' => CardState::class,
            'actioned_at' => 'datetime',
            'expires_at' => 'datetime',
        ];
    }

    /** @return BelongsTo<User, $this> */
    public function recipient(): BelongsTo
    {
        return $this->belongsTo(User::class, 'recipient_user_id');
    }
}
