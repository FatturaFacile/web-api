<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\GroupConsolidation\Domain\Enums\AccountNature;
use Modules\GroupConsolidation\Domain\Enums\IcTag;

/**
 * Line of a reporting package: debit, credit and balance in the functional currency, group account and intercompany tag.
 */
final class ConsReportingPackageLine extends BaseEnterpriseModel
{
    protected $table = 'cons_reporting_package_lines';

    /**
     * @return array<string, mixed>
     */
    protected function casts(): array
    {
        return [
            'nature' => AccountNature::class,
            'ic_tag' => IcTag::class,
            'line_no' => 'integer',
            'debit' => 'decimal:4',
            'credit' => 'decimal:4',
            'balance' => 'decimal:4',
            'opening_balance' => 'decimal:4',
        ];
    }
}
