<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Models;

use App\Casts\EncryptedField;
use App\Models\Concerns\HasEncryptedFields;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\OutpatientSurgeryClinic\Domain\Enums\ClaimStatus;
use Modules\OutpatientSurgeryClinic\Domain\Enums\FlowType;
use Modules\OutpatientSurgeryClinic\Domain\Enums\PayerType;

/**
 * Claim of one payer of the episode, with the regulatory payload. The payload carries the patient identity: it is AES-256-GCM encrypted at rest.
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
    use HasEncryptedFields;

    protected $table = 'clinic_insurance_claims';

    /** @var array<string, string|null> AES-256-GCM encrypted fields (no blind index) */
    protected array $encryptedFields = ['xml_payload' => null];

    /** @var list<string> kept out of the audit payload: the clear value never enters the trail */
    protected array $auditExclude = ['xml_payload'];

    /**
     * @param  array<string, mixed>  $attributes
     * @return array<string, mixed>
     */
    public function auditPayload(array $attributes): array
    {
        return array_diff_key($attributes, array_flip($this->auditExclude));
    }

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
            'xml_payload' => EncryptedField::class,
        ];
    }

    /** @return BelongsTo<SurgicalProcedure, $this> */
    public function procedure(): BelongsTo
    {
        return $this->belongsTo(SurgicalProcedure::class, 'surgical_procedure_id');
    }
}
