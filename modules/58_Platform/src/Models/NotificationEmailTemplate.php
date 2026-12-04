<?php

declare(strict_types=1);

namespace Modules\Platform\Models;

use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;

/**
 * Localized, tenant-overridable transactional email template.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $event_key
 * @property string $locale
 * @property string $subject
 * @property string $body_html
 * @property string|null $body_text
 * @property bool $is_active
 */
final class NotificationEmailTemplate extends Model
{
    use HasUuids;

    protected $table = 'notification_email_templates';

    protected $guarded = [];

    protected function casts(): array
    {
        return [
            'is_active' => 'boolean',
        ];
    }
}
