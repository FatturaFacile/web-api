<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\OutpatientSurgeryClinic\Domain\Enums\ClaimStatus;
use Modules\OutpatientSurgeryClinic\Domain\Enums\FlowType;
use Modules\OutpatientSurgeryClinic\Domain\Enums\PayerType;

/**
 * Claim of one payer of the episode, with the regulatory payload.
 *
 * @property string $surgical_procedure_id
 * @property string|null $clinic_payer_convention_id
 * @property int $sequence
 * @property PayerType $payer_type
 * @property string $payer_name
 * @property string $gross_amount
 * @property string $covered_amount
 * @property string $deductible_amount
 * @property string $copay_amount
 * @property string $excess_amount
 * @property string $patient_amount
 * @property array<string, mixed>|null $coverage_rules
 * @property string $currency
 * @property ClaimStatus $status
 * @property FlowType|null $flow_type
 * @property string|null $xml_payload
 * @property string|null $xml_checksum
 * @property string|null $protocol
 * @property string|null $invoice_id
 */
final class ClinicInsuranceClaim extends BaseEnterpriseModel
{
    protected $table = 'clinic_insurance_claims';

    protected function casts(): array
    {
        return [
            'payer_type' => PayerType::class,
            'status' => ClaimStatus::class,
            'flow_type' => FlowType::class,
            'gross_amount' => 'decimal:2',
            'covered_amount' => 'decimal:2',
            'deductible_amount' => 'decimal:2',
            'copay_amount' => 'decimal:2',
            'excess_amount' => 'decimal:2',
            'patient_amount' => 'decimal:2',
            'coverage_rules' => 'array',
            'sequence' => 'integer',
        ];
    }

    /** @return BelongsTo<SurgicalProcedure, $this> */
    public function procedure(): BelongsTo
    {
        return $this->belongsTo(SurgicalProcedure::class, 'surgical_procedure_id');
    }
}
