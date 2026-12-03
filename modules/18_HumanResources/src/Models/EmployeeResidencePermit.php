<?php

declare(strict_types=1);

namespace Modules\HumanResources\Models;

use Carbon\CarbonImmutable;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\HumanResources\Enums\ResidencePermitType;

/**
 * The Italian residence / work permit (permesso di soggiorno) of a non-EU employee. The number is stored encrypted.
 *
 * @property string $employee_id
 * @property ResidencePermitType $permit_type
 * @property string|null $permit_number
 * @property Carbon|null $issued_on
 * @property Carbon|null $expires_on
 * @property bool $renewal_requested
 * @property Carbon|null $renewal_requested_on
 * @property string|null $notes
 */
final class EmployeeResidencePermit extends BaseEnterpriseModel
{
    protected $table = 'hr_employee_residence_permits';

    protected function casts(): array
    {
        return [
            'permit_type' => ResidencePermitType::class,
            'permit_number' => 'encrypted',
            'issued_on' => 'date',
            'expires_on' => 'date',
            'renewal_requested' => 'boolean',
            'renewal_requested_on' => 'date',
        ];
    }

    public function isExpiredAt(CarbonImmutable $day): bool
    {
        return $this->expires_on !== null && $this->expires_on->toDateString() < $day->toDateString();
    }

    /**
     * @return BelongsTo<Employee, $this>
     */
    public function employee(): BelongsTo
    {
        return $this->belongsTo(Employee::class, 'employee_id');
    }
}
