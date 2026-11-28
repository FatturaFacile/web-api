<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\EquineVertical\Domain\Enums\AiType;

/**
 * Gynecological ultrasound of a mare: follicle diameters, uterine edema grade, ovulation induction and insemination.
 *
 * @property string $cycle_id
 * @property Carbon $examined_on
 * @property string|null $left_ovary_follicle_mm
 * @property string|null $right_ovary_follicle_mm
 * @property int $uterine_edema_grade
 * @property string|null $ovulation_induction_drug
 * @property Carbon|null $ovulation_induction_at
 * @property bool $inseminated
 * @property AiType|null $ai_type
 * @property string|null $straw_id
 * @property string|null $notes
 */
final class FollicularExam extends BaseEnterpriseModel
{
    protected $table = 'equine_follicular_exams';

    protected function casts(): array
    {
        return [
            'examined_on' => 'date:Y-m-d',
            'left_ovary_follicle_mm' => 'decimal:1',
            'right_ovary_follicle_mm' => 'decimal:1',
            'uterine_edema_grade' => 'integer',
            'ovulation_induction_at' => 'datetime',
            'inseminated' => 'boolean',
            'ai_type' => AiType::class,
        ];
    }

    /**
     * @return BelongsTo<ReproductionCycle, $this>
     */
    public function cycle(): BelongsTo
    {
        return $this->belongsTo(ReproductionCycle::class, 'cycle_id');
    }
}
