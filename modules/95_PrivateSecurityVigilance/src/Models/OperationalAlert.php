<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Support\Carbon;
use Modules\PrivateSecurityVigilance\Domain\Enums\AlertSeverity;
use Modules\PrivateSecurityVigilance\Domain\Enums\AlertType;

/**
 * Alert of the central operations room.
 *
 * @property AlertType $alert_type
 * @property AlertSeverity $severity
 * @property string $title_key
 * @property string|null $message
 * @property array<string, mixed>|null $context
 * @property string|null $reference_type
 * @property string|null $reference_id
 * @property string|null $dedupe_key
 * @property string|null $acknowledged_by
 * @property Carbon|null $acknowledged_at
 * @property string|null $resolution_notes
 */
final class OperationalAlert extends BaseEnterpriseModel
{
    protected $table = 'psv_operational_alerts';

    protected function casts(): array
    {
        return [
            'alert_type' => AlertType::class,
            'severity' => AlertSeverity::class,
            'context' => 'array',
            'acknowledged_at' => 'datetime',
        ];
    }
}
