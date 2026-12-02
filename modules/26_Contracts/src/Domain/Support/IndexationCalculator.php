<?php

declare(strict_types=1);

namespace Modules\Contracts\Domain\Support;

use App\Models\RecurringContracts\PriceIndexRate;
use Modules\Contracts\Domain\Enums\IndexationRule;
use Modules\SubscriptionBilling\Models\InflationIndex;

/**
 * Computes price indexation adjustments for CH_LIK (Swiss Landesindex) and IT_ISTAT_FOI (Italian ISTAT FOI).
 */
final class IndexationCalculator
{
    /**
     * @return array{old_value: string, new_value: string, applied_percentage: string}
     */
    public static function apply(string $currentValue, IndexationRule $rule, ?string $explicitPercentage): array
    {
        $base = number_format((float) $currentValue, 4, '.', '');

        if ($rule === IndexationRule::None || $explicitPercentage === null || (float) $explicitPercentage === 0.0) {
            return [
                'old_value' => $base,
                'new_value' => $base,
                'applied_percentage' => '0.0000',
            ];
        }

        $pct = (float) $explicitPercentage;
        $appliedPct = number_format($pct, 4, '.', '');

        if (function_exists('bcmul') && function_exists('bcdiv') && function_exists('bcadd')) {
            $factor = bcadd('1', bcdiv($appliedPct, '100', 8), 8);
            $newValue = bcmul($base, $factor, 4);
        } else {
            $newValue = number_format((float) $base * (1.0 + ($pct / 100.0)), 4, '.', '');
        }

        return [
            'old_value' => $base,
            'new_value' => $newValue,
            'applied_percentage' => $appliedPct,
        ];
    }

    /**
     * Resolves the latest delta percentage from published inflation indices when no explicit percentage is provided.
     */
    public static function resolveLatestPublishedPercentage(string $tenantId, IndexationRule $rule): ?string
    {
        if ($rule === IndexationRule::None) {
            return null;
        }

        $subType = $rule === IndexationRule::CH_LIK ? 'BFS_LIK' : 'ISTAT_FOI';
        $indices = InflationIndex::withoutGlobalScopes()
            ->where('index_type', $subType)
            ->orderByDesc('reference_month')
            ->limit(2)
            ->get();

        if ($indices->count() >= 2) {
            $latest = (float) $indices[0]->index_value;
            $previous = (float) $indices[1]->index_value;
            if ($previous > 0.0) {
                return number_format((($latest - $previous) / $previous) * 100.0, 4, '.', '');
            }
        }

        $rcType = $rule === IndexationRule::CH_LIK ? 'swiss_ipc' : 'istat_foi';
        $rates = PriceIndexRate::withoutGlobalScopes()
            ->where('tenant_id', $tenantId)
            ->where('index_type', $rcType)
            ->orderByDesc('period')
            ->limit(2)
            ->get();

        if ($rates->count() >= 2) {
            $latest = (float) $rates[0]->index_value;
            $previous = (float) $rates[1]->index_value;
            if ($previous > 0.0) {
                return number_format((($latest - $previous) / $previous) * 100.0, 4, '.', '');
            }
        }

        return null;
    }
}
