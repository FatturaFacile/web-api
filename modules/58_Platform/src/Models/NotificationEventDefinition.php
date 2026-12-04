<?php

declare(strict_types=1);

namespace Modules\Platform\Models;

use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;

/**
 * Catalog definition of a domain/application notification event.
 *
 * @property string $id
 * @property string $event_key
 * @property string $category
 * @property string $priority
 * @property bool $is_mandatory
 * @property array<int, string>|null $default_channels
 * @property bool $is_active
 */
final class NotificationEventDefinition extends Model
{
    use HasUuids;

    public const PRIORITY_LOW = 'low';

    public const PRIORITY_NORMAL = 'normal';

    public const PRIORITY_HIGH = 'high';

    public const PRIORITY_CRITICAL = 'critical';

    protected $table = 'notification_event_definitions';

    protected $guarded = [];

    protected function casts(): array
    {
        return [
            'is_mandatory' => 'boolean',
            'is_active' => 'boolean',
            'default_channels' => 'array',
        ];
    }
}
