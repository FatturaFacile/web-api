<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierMaster\Domain\Enums\OnboardingStatus;

/**
 * The onboarding of a supplier: document collection, ESG questionnaire and the compliance officer decision with the
 * digital sign-off metadata.
 *
 * @property string $supplier_id
 * @property string $questionnaire_id
 * @property OnboardingStatus $status
 * @property array<string, mixed>|null $checklist
 * @property array<string, string>|null $pillar_scores
 * @property string|null $overall_score
 * @property array<string, mixed>|null $signoff
 * @property Carbon|null $submitted_at
 * @property Carbon|null $decided_at
 */
final class Onboarding extends BaseEnterpriseModel
{
    protected $table = 'supplier_onboardings';

    protected function casts(): array
    {
        return [
            'status' => OnboardingStatus::class,
            'checklist' => 'array',
            'pillar_scores' => 'array',
            'overall_score' => 'decimal:2',
            'submitted_at' => 'datetime',
            'decided_at' => 'datetime',
            'signoff' => 'array',
        ];
    }

    /**
     * @return BelongsTo<Supplier, $this>
     */
    public function supplier(): BelongsTo
    {
        return $this->belongsTo(Supplier::class, 'supplier_id');
    }

    /**
     * @return BelongsTo<EsgQuestionnaire, $this>
     */
    public function questionnaire(): BelongsTo
    {
        return $this->belongsTo(EsgQuestionnaire::class, 'questionnaire_id');
    }

    /**
     * @return HasMany<OnboardingAnswer, $this>
     */
    public function answers(): HasMany
    {
        return $this->hasMany(OnboardingAnswer::class, 'onboarding_id');
    }
}
