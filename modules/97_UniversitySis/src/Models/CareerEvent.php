<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\UniversitySis\Domain\Enums\CareerEventType;

/**
 * Audit trail entry of the career life cycle.
 *
 * @property string $student_career_id
 * @property CareerEventType $event_type
 * @property CarbonInterface $event_date
 * @property ?string $from_status
 * @property ?string $to_status
 * @property ?int $validated_credits
 * @property ?string $counterpart_institution
 * @property ?array $payload
 * @property ?string $notes
 */
final class CareerEvent extends BaseEnterpriseModel
{
    protected $table = 'uni_career_events';

    protected function casts(): array
    {
        return [
            'event_type' => CareerEventType::class,
            'event_date' => 'date',
            'validated_credits' => 'integer',
            'payload' => 'array',
        ];
    }
}
