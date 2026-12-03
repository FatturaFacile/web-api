<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Builder;
use Modules\AiGovernance\Domain\Enums\OptOutSubjectType;

/**
 * Objection to the AI processing of a user or of a person of the registry (customer, supplier, employee). Active until it is revoked.
 *
 * @property OptOutSubjectType $subject_type
 * @property string $subject_id
 * @property string|null $reason
 * @property string|null $opted_out_by
 * @property CarbonInterface $opted_out_at
 * @property CarbonInterface|null $revoked_at
 * @property string|null $revoked_by
 */
final class AiOptOut extends BaseEnterpriseModel
{
    protected $table = 'ai_opt_outs';

    protected function casts(): array
    {
        return [
            'subject_type' => OptOutSubjectType::class,
            'opted_out_at' => 'datetime',
            'revoked_at' => 'datetime',
        ];
    }

    /**
     * @param  Builder<AiOptOut>  $query
     * @return Builder<AiOptOut>
     */
    public function scopeActive(Builder $query): Builder
    {
        return $query->whereNull('revoked_at');
    }
}
