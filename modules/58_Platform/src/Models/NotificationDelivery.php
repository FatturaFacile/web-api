<?php

declare(strict_types=1);

namespace Modules\Platform\Models;

use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;

/**
 * One attempt to deliver a notification on one channel: queued, sent, delivered, failed, retrying,
 * skipped_by_preference or opened.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $user_id
 * @property string|null $notification_id
 * @property string|null $event_key
 * @property string $category
 * @property string $channel
 * @property string $priority
 * @property string|null $title
 * @property string|null $deep_link
 * @property string $status
 * @property string|null $provider_id
 * @property int $attempt_count
 * @property string|null $error
 */
final class NotificationDelivery extends Model
{
    use HasUuids;

    public const QUEUED = 'queued';

    public const SENT = 'sent';

    public const DELIVERED = 'delivered';

    public const OPENED = 'opened';

    public const FAILED = 'failed';

    public const RETRYING = 'retrying';

    public const SKIPPED_BY_PREFERENCE = 'skipped_by_preference';

    protected $table = 'notification_deliveries';

    protected $guarded = [];

    protected function casts(): array
    {
        return [
            'attempt_count' => 'integer',
            'sent_at' => 'datetime',
            'delivered_at' => 'datetime',
            'opened_at' => 'datetime',
            'failed_at' => 'datetime',
        ];
    }
}
