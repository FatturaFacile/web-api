<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\OutpatientSurgeryClinic\Domain\Enums\FeeRole;
use Modules\OutpatientSurgeryClinic\Domain\Enums\FeeRuleType;
use Modules\OutpatientSurgeryClinic\Domain\Enums\FeeStatus;

/**
 * Calculated share of a party for a procedure with its payment reconciliation.
 *
 * @property string $surgical_procedure_id
 * @property string|null $clinic_staff_member_id
 * @property FeeRole $role
 * @property FeeRuleType $rule_type
 * @property string $rule_value
 * @property string $gross_amount
 * @property string $room_rental_deduction
 * @property string $materials_deduction
 * @property string $accrued_amount
 * @property string $collected_amount
 * @property string $settled_amount
 * @property FeeStatus $status
 * @property string $currency
 */
final class DoctorFeeSplit extends BaseEnterpriseModel
{
    protected $table = 'doctor_fee_splits';

    protected function casts(): array
    {
        return [
            'role' => FeeRole::class,
            'rule_type' => FeeRuleType::class,
            'status' => FeeStatus::class,
            'rule_value' => 'decimal:2',
            'gross_amount' => 'decimal:2',
            'room_rental_deduction' => 'decimal:2',
            'materials_deduction' => 'decimal:2',
            'accrued_amount' => 'decimal:2',
            'collected_amount' => 'decimal:2',
            'settled_amount' => 'decimal:2',
        ];
    }

    /** @return BelongsTo<SurgicalProcedure, $this> */
    public function procedure(): BelongsTo
    {
        return $this->belongsTo(SurgicalProcedure::class, 'surgical_procedure_id');
    }

    /** @return BelongsTo<ClinicStaffMember, $this> */
    public function staffMember(): BelongsTo
    {
        return $this->belongsTo(ClinicStaffMember::class, 'clinic_staff_member_id');
    }
}
