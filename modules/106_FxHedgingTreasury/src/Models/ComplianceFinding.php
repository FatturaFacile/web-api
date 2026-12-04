<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Audit trail of a compliance check (ESTV safe harbour): the rates compared, the hidden distribution base, the withholding tax at risk and whether the operation was blocked.
 *
 * @property string $subject_type
 * @property string $subject_id
 * @property string $rule
 * @property string $status
 * @property string|null $applied_rate
 * @property string|null $reference_rate
 * @property string|null $delta
 * @property string $hidden_distribution_base
 * @property string $withholding_tax_amount
 * @property bool $blocked
 * @property array<string,mixed>|null $detail
 */
final class ComplianceFinding extends BaseEnterpriseModel
{
    protected $table = 'fxh_compliance_findings';

    protected function casts(): array
    {
        return [
            'applied_rate' => 'decimal:4',
            'reference_rate' => 'decimal:4',
            'delta' => 'decimal:4',
            'hidden_distribution_base' => 'decimal:2',
            'withholding_tax_amount' => 'decimal:2',
            'blocked' => 'boolean',
            'detail' => 'array',
        ];
    }
}
