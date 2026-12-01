<?php

declare(strict_types=1);

namespace Modules\Treasury\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * The tax credit the company holds under one tributo code and reference year, available for compensation in an F24.
 *
 * @property string $tax_code
 * @property string $reference_year
 * @property string $available_amount
 * @property string $used_amount
 * @property string|null $origin
 */
final class F24TaxCredit extends BaseEnterpriseModel
{
    protected $table = 'f24_tax_credits';

    protected function casts(): array
    {
        return ['available_amount' => 'decimal:2', 'used_amount' => 'decimal:2'];
    }

    public function remaining(): string
    {
        return bcsub((string) $this->available_amount, (string) $this->used_amount, 2);
    }
}
