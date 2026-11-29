<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\EquineVertical\Domain\Enums\PpeStatus;
use Modules\EquineVertical\Domain\Enums\PpeSuitability;

/**
 * Pre-purchase examination (5 stage standardized protocol) with the signed legal report.
 *
 * @property string $visit_id
 * @property string $dossier_id
 * @property PpeStatus $status
 * @property string|null $buyer_name
 * @property string|null $buyer_contact_id
 * @property string|null $insurance_notes
 * @property array<string, mixed>|null $stage_1_rest
 * @property array<string, mixed>|null $stage_2_movement
 * @property array<string, mixed>|null $stage_3_flexion
 * @property array<string, mixed>|null $stage_4_exercise
 * @property array<string, mixed>|null $stage_5_radiography
 * @property PpeSuitability|null $suitability
 * @property string|null $final_assessment
 * @property string|null $signed_by
 * @property Carbon|null $signed_at
 * @property string|null $report_hash
 * @property array<string, mixed>|null $report_payload
 */
final class PpeExam extends BaseEnterpriseModel
{
    protected $table = 'equine_ppe_exams';

    protected function casts(): array
    {
        return [
            'status' => PpeStatus::class,
            'stage_1_rest' => 'array',
            'stage_2_movement' => 'array',
            'stage_3_flexion' => 'array',
            'stage_4_exercise' => 'array',
            'stage_5_radiography' => 'array',
            'suitability' => PpeSuitability::class,
            'signed_at' => 'datetime',
            'report_payload' => 'array',
        ];
    }

    /**
     * @return BelongsTo<ClinicalVisit, $this>
     */
    public function visit(): BelongsTo
    {
        return $this->belongsTo(ClinicalVisit::class, 'visit_id');
    }

    /**
     * @return BelongsTo<PatientDossier, $this>
     */
    public function dossier(): BelongsTo
    {
        return $this->belongsTo(PatientDossier::class, 'dossier_id');
    }
}
