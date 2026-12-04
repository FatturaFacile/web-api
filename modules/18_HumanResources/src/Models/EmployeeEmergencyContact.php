<?php

declare(strict_types=1);

namespace Modules\HumanResources\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * An emergency contact of an employee; priority 1 is called first. Phone numbers are stored encrypted.
 *
 * @property string $employee_id
 * @property string $name
 * @property string|null $relationship
 * @property string|null $phone
 * @property string|null $alternate_phone
 * @property string|null $email
 * @property int $priority
 * @property string|null $notes
 */
final class EmployeeEmergencyContact extends BaseEnterpriseModel
{
    protected $table = 'hr_employee_emergency_contacts';

    protected function casts(): array
    {
        return ['phone' => 'encrypted', 'alternate_phone' => 'encrypted', 'priority' => 'integer'];
    }

    /**
     * @return BelongsTo<Employee, $this>
     */
    public function employee(): BelongsTo
    {
        return $this->belongsTo(Employee::class, 'employee_id');
    }
}
