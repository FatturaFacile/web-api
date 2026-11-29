<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\StatisticalSurveys\Domain\Enums\ExportFormat;
use Modules\StatisticalSurveys\Domain\Enums\PlausibilityStatus;

/**
 * StatisticalSurveyDeclarationRun aggregate root: one compilation of an obligation, its plausibility report and its generated official file.
 *
 * @property string $obligation_id
 * @property int $run_number
 * @property CarbonInterface $compiled_at
 * @property string|null $compiled_by_user_id
 * @property ExportFormat $export_format
 * @property PlausibilityStatus $plausibility_status
 * @property list<array<string, mixed>>|null $plausibility_results
 * @property string|null $generated_file_path
 * @property string|null $generated_file_checksum
 * @property CarbonInterface|null $submitted_at
 * @property string|null $protocol_receipt_number
 * @property string|null $receipt_attachment_path
 */
final class DeclarationRun extends BaseEnterpriseModel
{
    protected $table = 'stat_survey_declaration_runs';

    protected function casts(): array
    {
        return [
            'run_number' => 'integer',
            'compiled_at' => 'datetime',
            'export_format' => ExportFormat::class,
            'plausibility_status' => PlausibilityStatus::class,
            'plausibility_results' => 'array',
            'submitted_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<Obligation, $this>
     */
    public function obligation(): BelongsTo
    {
        return $this->belongsTo(Obligation::class, 'obligation_id');
    }

    /**
     * @return HasMany<FieldValue, $this>
     */
    public function fields(): HasMany
    {
        return $this->hasMany(FieldValue::class, 'declaration_run_id')->orderBy('sort_order');
    }
}
