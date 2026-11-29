<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * StatisticalSurveyFieldValue: one cell of the simulated questionnaire with its raw, official rounded and manually overridden value and the lineage
 * (reproducible source query plus summary) used by the drill-down.
 *
 * @property string $declaration_run_id
 * @property string $section_code
 * @property string $field_code
 * @property string $field_label_key
 * @property string $unit
 * @property int $sort_order
 * @property numeric-string|float $computed_raw_value
 * @property numeric-string|float $rounded_official_value
 * @property numeric-string|float|null $manual_override_value
 * @property string|null $override_reason
 * @property string|null $overridden_by
 * @property CarbonInterface|null $overridden_at
 * @property bool $is_overridden
 * @property bool $has_plausibility_flag
 * @property array<string, mixed>|null $drilldown_lineage
 */
final class FieldValue extends BaseEnterpriseModel
{
    protected $table = 'stat_survey_field_values';

    protected function casts(): array
    {
        return [
            'sort_order' => 'integer',
            'computed_raw_value' => 'decimal:4',
            'rounded_official_value' => 'decimal:4',
            'manual_override_value' => 'decimal:4',
            'overridden_at' => 'datetime',
            'is_overridden' => 'boolean',
            'has_plausibility_flag' => 'boolean',
            'drilldown_lineage' => 'array',
        ];
    }

    /**
     * @return BelongsTo<DeclarationRun, $this>
     */
    public function run(): BelongsTo
    {
        return $this->belongsTo(DeclarationRun::class, 'declaration_run_id');
    }

    /**
     * The value that is declared: the manual override when present, else the rounded official value.
     */
    public function effectiveValue(): float
    {
        return (float) ($this->is_overridden && $this->manual_override_value !== null ? $this->manual_override_value : $this->rounded_official_value);
    }
}
