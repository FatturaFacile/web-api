<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Application\Services;

use Modules\PoolWellness\Domain\ValueObjects\DosingRuleSpec;
use Modules\PoolWellness\Models\ChemicalDosingRule;

/**
 * Active dosing rules of the company as the dosing engine reads them: the global reference rows and the rows of the company. A company row always
 * wins over the global rows of the same target (its priority is moved ahead of every global one).
 */
final class DosingRuleResolver
{
    private const int COMPANY_PRIORITY_SHIFT = 100000;

    /**
     * @return list<DosingRuleSpec>
     */
    public function specs(): array
    {
        return ChemicalDosingRule::query()
            ->where('is_active', true)
            ->get()
            ->map(static fn (ChemicalDosingRule $rule): DosingRuleSpec => new DosingRuleSpec(
                (string) $rule->id,
                $rule->chemical_code->value,
                $rule->product_id,
                $rule->product_name,
                $rule->target,
                $rule->calculation_mode,
                (float) $rule->amount_per_m3,
                (float) $rule->per_delta,
                $rule->unit,
                (float) $rule->concentration_percent,
                $rule->priority - ($rule->tenant_id === null ? 0 : self::COMPANY_PRIORITY_SHIFT),
            ))
            ->values()
            ->all();
    }
}
