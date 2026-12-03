<?php

declare(strict_types=1);

namespace Modules\Platform\Models;

use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;

/**
 * Outbound webhook subscription for notification events with HMAC-SHA256 signing.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string|null $user_id
 * @property string $name
 * @property string $url
 * @property string $secret
 * @property array<int, string>|null $event_keys
 * @property int $timeout_seconds
 * @property bool $is_active
 * @property int|null $last_status_code
 * @property string|null $last_response_body
 */
final class NotificationWebhook extends Model
{
    use HasUuids;

    protected $table = 'notification_webhooks';

    protected $guarded = [];

    protected $hidden = ['secret'];

    protected function casts(): array
    {
        return [
            'event_keys' => 'array',
            'timeout_seconds' => 'integer',
            'is_active' => 'boolean',
            'last_status_code' => 'integer',
            'last_triggered_at' => 'datetime',
        ];
    }
}
