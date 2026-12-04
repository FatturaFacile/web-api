<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Current rate translation worksheet of an entity with the Cumulative Translation Adjustment.
 */
final class ConsCurrencyTranslationRun extends BaseEnterpriseModel
{
    protected $table = 'cons_currency_translation_runs';

    /**
     * @return array<string, mixed>
     */
    protected function casts(): array
    {
        return [
            'closing_rate' => 'decimal:8',
            'average_rate' => 'decimal:8',
            'historical_rate' => 'decimal:8',
            'opening_rate' => 'decimal:8',
            'assets_translated' => 'decimal:4',
            'liabilities_translated' => 'decimal:4',
            'equity_translated' => 'decimal:4',
            'net_income_translated' => 'decimal:4',
            'net_assets_closing' => 'decimal:4',
            'cta' => 'decimal:4',
            'lines' => 'array',
            'opening_lines' => 'array',
            'executed_at' => 'datetime',
        ];
    }
}
