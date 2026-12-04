<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\OutpatientSurgeryClinic\Domain\Enums\DrugRoute;

/**
 * Drug given during the procedure; narcotics carry a gapless register number and a witness.
 *
 * @property string $surgical_procedure_id
 * @property string $drug_name
 * @property string|null $atc_code
 * @property string|null $lot_number
 * @property string $quantity
 * @property string $wasted_quantity
 * @property string $unit
 * @property DrugRoute $route
 * @property bool $is_narcotic
 * @property int|null $register_number
 * @property string $administered_by_id
 * @property string|null $witness_id
 * @property CarbonInterface $administered_at
 */
final class SurgicalDrugAdministration extends BaseEnterpriseModel
{
    protected $table = 'surgical_drug_administrations';

    protected function casts(): array
    {
        return [
            'route' => DrugRoute::class,
            'quantity' => 'decimal:3',
            'wasted_quantity' => 'decimal:3',
            'is_narcotic' => 'boolean',
            'register_number' => 'integer',
            'administered_at' => 'datetime',
        ];
    }

    /** @return BelongsTo<SurgicalProcedure, $this> */
    public function procedure(): BelongsTo
    {
        return $this->belongsTo(SurgicalProcedure::class, 'surgical_procedure_id');
    }

    /** @return BelongsTo<ClinicStaffMember, $this> */
    public function administeredBy(): BelongsTo
    {
        return $this->belongsTo(ClinicStaffMember::class, 'administered_by_id');
    }

    /** @return BelongsTo<ClinicStaffMember, $this> */
    public function witness(): BelongsTo
    {
        return $this->belongsTo(ClinicStaffMember::class, 'witness_id');
    }
}
