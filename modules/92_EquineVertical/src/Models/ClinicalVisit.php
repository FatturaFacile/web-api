<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasOne;
use Illuminate\Support\Carbon;
use Modules\EquineVertical\Domain\Enums\HospitalizationStatus;
use Modules\EquineVertical\Domain\Enums\VisitType;

/**
 * Clinical visit of a horse: ambulatory, colic surgery hospitalization, lameness exam (AAEP 0-5 per limb), dentistry or pre-purchase exam.
 *
 * @property string $dossier_id
 * @property VisitType $visit_type
 * @property Carbon $visited_at
 * @property string|null $veterinarian_name
 * @property string|null $clinical_notes
 * @property array<string, int>|null $lameness
 * @property HospitalizationStatus $hospitalization_status
 * @property Carbon|null $admitted_at
 * @property Carbon|null $discharged_at
 * @property string|null $discharge_summary
 * @property string $fee_net
 * @property string $vat_rate
 * @property string|null $created_by
 */
final class ClinicalVisit extends BaseEnterpriseModel
{
    protected $table = 'equine_clinical_visits';

    protected function casts(): array
    {
        return [
            'visit_type' => VisitType::class,
            'visited_at' => 'datetime',
            'lameness' => 'array',
            'hospitalization_status' => HospitalizationStatus::class,
            'admitted_at' => 'datetime',
            'discharged_at' => 'datetime',
            'fee_net' => 'decimal:2',
            'vat_rate' => 'decimal:2',
        ];
    }

    /**
     * @return BelongsTo<PatientDossier, $this>
     */
    public function dossier(): BelongsTo
    {
        return $this->belongsTo(PatientDossier::class, 'dossier_id');
    }

    /**
     * @return HasOne<PpeExam, $this>
     */
    public function ppe(): HasOne
    {
        return $this->hasOne(PpeExam::class, 'visit_id');
    }
}
