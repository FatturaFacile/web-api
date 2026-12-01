<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Breakdown line of a periodic declaration by material / tariff code.
 *
 * @property string $declaration_id
 * @property string $tariff_code
 * @property string|null $material
 * @property string $total_weight_kg
 * @property string $total_weight_tons
 * @property string $total_units
 * @property string $exempt_weight_kg
 * @property string $exempt_amount
 * @property string $net_weight_kg
 * @property string $net_units
 * @property string $contribution_amount
 */
final class EnvironmentalDeclarationLine extends BaseEnterpriseModel
{
    protected $table = 'environmental_declaration_lines';

    protected function casts(): array
    {
        return [
            'total_weight_kg' => 'decimal:6',
            'total_weight_tons' => 'decimal:6',
            'total_units' => 'decimal:4',
            'exempt_weight_kg' => 'decimal:6',
            'exempt_amount' => 'decimal:4',
            'net_weight_kg' => 'decimal:6',
            'net_units' => 'decimal:4',
            'contribution_amount' => 'decimal:4',
        ];
    }
}
