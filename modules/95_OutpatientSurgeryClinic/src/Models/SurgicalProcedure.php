<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Models;

use App\Casts\EncryptedField;
use App\Models\Concerns\HasEncryptedFields;
use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\OutpatientSurgeryClinic\Domain\Enums\CareSetting;
use Modules\OutpatientSurgeryClinic\Domain\Enums\Jurisdiction;
use Modules\OutpatientSurgeryClinic\Domain\Enums\ProcedureStatus;

/**
 * Surgical procedure: integrated booking of room, bed, team and kit, anaesthesia record and counts. Patient identity and clinical data are AES-256-GCM encrypted.
 *
 * @property string $procedure_code
 * @property string $patient_name
 * @property string|null $patient_birth_date
 * @property string|null $patient_insurance_number
 * @property string|null $clinical_notes
 * @property string|null $anesthesia_record
 * @property string $patient_reference
 * @property Jurisdiction $jurisdiction
 * @property string|null $tariff_system
 * @property string|null $tariff_code
 * @property string $procedure_name
 * @property CareSetting $care_setting
 * @property string $operating_room_id
 * @property string|null $recovery_room_id
 * @property string $lead_surgeon_id
 * @property string|null $assistant_surgeon_id
 * @property string $anesthesiologist_id
 * @property string $scrub_nurse_id
 * @property string|null $sterile_instrument_kit_id
 * @property CarbonInterface $prep_start_at
 * @property CarbonInterface $surgery_start_at
 * @property CarbonInterface $surgery_end_at
 * @property CarbonInterface $blocked_until_at
 * @property CarbonInterface|null $recovery_start_at
 * @property CarbonInterface|null $recovery_end_at
 * @property int $prep_minutes
 * @property int $duration_minutes
 * @property int $turnover_minutes
 * @property int $sanitization_minutes
 * @property int $recovery_minutes
 * @property ProcedureStatus $status
 * @property int|null $gauze_count_initial
 * @property int|null $gauze_count_final
 * @property int|null $instrument_count_initial
 * @property int|null $instrument_count_final
 * @property bool $counts_reconciled
 * @property CarbonInterface|null $incision_at
 * @property CarbonInterface|null $closed_at
 * @property string $billable_amount
 * @property string $room_rental_amount
 * @property string $materials_amount
 * @property string $currency
 * @property string|null $invoice_id
 * @property string|null $customer_id
 */
final class SurgicalProcedure extends BaseEnterpriseModel
{
    use HasEncryptedFields;

    protected $table = 'surgical_procedures';

    /** @var array<string, string|null> AES-256-GCM encrypted fields (no blind index) */
    protected array $encryptedFields = ['patient_name' => null, 'patient_birth_date' => null, 'patient_insurance_number' => null, 'clinical_notes' => null, 'anesthesia_record' => null];

    /** @var list<string> kept out of the audit payload: the clear value never enters the trail */
    protected array $auditExclude = ['patient_name', 'patient_birth_date', 'patient_insurance_number', 'clinical_notes', 'anesthesia_record'];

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
            'status' => ProcedureStatus::class,
            'jurisdiction' => Jurisdiction::class,
            'care_setting' => CareSetting::class,
            'prep_start_at' => 'datetime',
            'surgery_start_at' => 'datetime',
            'surgery_end_at' => 'datetime',
            'blocked_until_at' => 'datetime',
            'recovery_start_at' => 'datetime',
            'recovery_end_at' => 'datetime',
            'incision_at' => 'datetime',
            'closed_at' => 'datetime',
            'counts_reconciled' => 'boolean',
            'billable_amount' => 'decimal:2',
            'room_rental_amount' => 'decimal:2',
            'materials_amount' => 'decimal:2',
            'patient_name' => EncryptedField::class,
            'patient_birth_date' => EncryptedField::class,
            'patient_insurance_number' => EncryptedField::class,
            'clinical_notes' => EncryptedField::class,
            'anesthesia_record' => EncryptedField::class,
        ];
    }

    /** @return BelongsTo<OperatingRoom, $this> */
    public function operatingRoom(): BelongsTo
    {
        return $this->belongsTo(OperatingRoom::class, 'operating_room_id');
    }

    /** @return BelongsTo<OperatingRoom, $this> */
    public function recoveryRoom(): BelongsTo
    {
        return $this->belongsTo(OperatingRoom::class, 'recovery_room_id');
    }

    /** @return BelongsTo<ClinicStaffMember, $this> */
    public function leadSurgeon(): BelongsTo
    {
        return $this->belongsTo(ClinicStaffMember::class, 'lead_surgeon_id');
    }

    /** @return BelongsTo<ClinicStaffMember, $this> */
    public function assistantSurgeon(): BelongsTo
    {
        return $this->belongsTo(ClinicStaffMember::class, 'assistant_surgeon_id');
    }

    /** @return BelongsTo<ClinicStaffMember, $this> */
    public function anesthesiologist(): BelongsTo
    {
        return $this->belongsTo(ClinicStaffMember::class, 'anesthesiologist_id');
    }

    /** @return BelongsTo<ClinicStaffMember, $this> */
    public function scrubNurse(): BelongsTo
    {
        return $this->belongsTo(ClinicStaffMember::class, 'scrub_nurse_id');
    }

    /** @return BelongsTo<SterileInstrumentKit, $this> */
    public function kit(): BelongsTo
    {
        return $this->belongsTo(SterileInstrumentKit::class, 'sterile_instrument_kit_id');
    }

    /** @return HasMany<WhoSafetyChecklist, $this> */
    public function checklists(): HasMany
    {
        return $this->hasMany(WhoSafetyChecklist::class, 'surgical_procedure_id');
    }

    /** @return HasMany<ImplantableProsthesisLog, $this> */
    public function implants(): HasMany
    {
        return $this->hasMany(ImplantableProsthesisLog::class, 'surgical_procedure_id');
    }

    /** @return HasMany<SurgicalDrugAdministration, $this> */
    public function drugs(): HasMany
    {
        return $this->hasMany(SurgicalDrugAdministration::class, 'surgical_procedure_id');
    }

    /** @return HasMany<ClinicInsuranceClaim, $this> */
    public function claims(): HasMany
    {
        return $this->hasMany(ClinicInsuranceClaim::class, 'surgical_procedure_id');
    }

    /** @return HasMany<DoctorFeeSplit, $this> */
    public function feeSplits(): HasMany
    {
        return $this->hasMany(DoctorFeeSplit::class, 'surgical_procedure_id');
    }
}
