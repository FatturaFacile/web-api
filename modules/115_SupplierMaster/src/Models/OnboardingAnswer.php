<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * @property string $onboarding_id
 * @property string $question_id
 * @property mixed $value
 * @property string|null $evidence_attachment_id
 * @property string|null $score 0-100 score of the answer
 */
final class OnboardingAnswer extends BaseEnterpriseModel
{
    protected $table = 'supplier_onboarding_answers';

    protected function casts(): array
    {
        return ['value' => 'array', 'score' => 'decimal:2'];
    }

    /**
     * @return BelongsTo<EsgQuestion, $this>
     */
    public function question(): BelongsTo
    {
        return $this->belongsTo(EsgQuestion::class, 'question_id');
    }
}
