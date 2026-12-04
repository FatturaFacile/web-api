<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\OmnichannelMessaging\Domain\Enums\ApprovalStatus;
use Modules\OmnichannelMessaging\Domain\Enums\HeaderMediaType;
use Modules\OmnichannelMessaging\Domain\Enums\MessageCategory;

/**
 * A message template of one account and language. The body keeps {{1}}, {{2}} placeholders (the Meta convention); body_placeholders_schema maps each
 * index to the ERP value that fills it; interactive_buttons lists the quick replies and call to action buttons.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $account_id
 * @property string $template_code
 * @property string|null $external_template_name
 * @property MessageCategory $category
 * @property string $locale_code
 * @property HeaderMediaType $header_media_type
 * @property string $body_text
 * @property list<array{index: int, key: string, label?: string|null, source?: string|null}>|null $body_placeholders_schema
 * @property list<array{id: string, type: string, label: string, url?: string}>|null $interactive_buttons
 * @property ApprovalStatus $approval_status
 * @property bool $is_active
 */
final class ApprovedMessageTemplate extends BaseEnterpriseModel
{
    protected $table = 'omni_message_templates';

    protected function casts(): array
    {
        return [
            'category' => MessageCategory::class,
            'header_media_type' => HeaderMediaType::class,
            'approval_status' => ApprovalStatus::class,
            'body_placeholders_schema' => 'array',
            'interactive_buttons' => 'array',
            'is_active' => 'boolean',
        ];
    }

    /** @return BelongsTo<OmnichannelMessagingAccount, $this> */
    public function account(): BelongsTo
    {
        return $this->belongsTo(OmnichannelMessagingAccount::class, 'account_id');
    }

    public function isUsable(): bool
    {
        return $this->is_active && $this->approval_status === ApprovalStatus::Approved;
    }
}
