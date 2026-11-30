<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;
use Modules\OutpatientSurgeryClinic\Domain\Enums\Jurisdiction;
use Modules\OutpatientSurgeryClinic\Domain\Enums\PayerType;

/**
 * Insurance convention with its coverage rules (quota, deductible, co-pay, ceiling).
 *
 * @property string $code
 * @property string $name
 * @property PayerType $payer_type
 * @property Jurisdiction $jurisdiction
 * @property string $coverage_percent
 * @property string $deductible_amount
 * @property string $copay_percent
 * @property string|null $ceiling_amount
 * @property bool $is_active
 */
final class ClinicPayerConvention extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'clinic_payer_conventions';

    protected function casts(): array
    {
        return [
            'payer_type' => PayerType::class,
            'jurisdiction' => Jurisdiction::class,
            'coverage_percent' => 'decimal:2',
            'deductible_amount' => 'decimal:2',
            'copay_percent' => 'decimal:2',
            'ceiling_amount' => 'decimal:2',
            'is_active' => 'boolean',
        ];
    }
}
