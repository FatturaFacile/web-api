<?php

declare(strict_types=1);

namespace Modules\Hse\Infrastructure\Models;

use Carbon\CarbonImmutable;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Support\Carbon;
use Modules\Hse\Domain\Enums\SafetyAppointmentRole;

/**
 * A formal safety appointment of an employee, valid from a day until an optional end day.
 *
 * @property string $employee_id
 * @property SafetyAppointmentRole $role
 * @property Carbon $valid_from
 * @property Carbon|null $valid_to
 * @property string|null $appointing_document_reference
 * @property string|null $document_id
 * @property string|null $notes
 * @property Carbon|null $revoked_at
 */
final class SafetyAppointment extends BaseEnterpriseModel
{
    protected $table = 'hse_safety_appointments';

    protected function casts(): array
    {
        return ['role' => SafetyAppointmentRole::class, 'valid_from' => 'date', 'valid_to' => 'date', 'revoked_at' => 'datetime'];
    }

    public function isActiveAt(CarbonImmutable $day): bool
    {
        $date = $day->toDateString();

        return $this->revoked_at === null
            && $this->valid_from->toDateString() <= $date
            && ($this->valid_to === null || $this->valid_to->toDateString() >= $date);
    }
}
