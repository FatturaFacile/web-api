<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\OutpatientSurgeryClinic\Domain\Enums\RoomType;

/**
 * Operating room or recovery bed with its turnover and sanitisation rules.
 *
 * @property string $code
 * @property string $name
 * @property RoomType $room_type
 * @property list<string>|null $capabilities
 * @property int $turnover_minutes
 * @property int $sanitization_minutes
 * @property bool $is_active
 */
final class OperatingRoom extends BaseEnterpriseModel
{
    protected $table = 'operating_rooms';

    protected function casts(): array
    {
        return [
            'room_type' => RoomType::class,
            'capabilities' => 'array',
            'turnover_minutes' => 'integer',
            'sanitization_minutes' => 'integer',
            'is_active' => 'boolean',
        ];
    }
}
