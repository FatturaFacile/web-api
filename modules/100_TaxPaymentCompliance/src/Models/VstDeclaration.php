<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Declaration of a taxable benefit subject to the Swiss Verrechnungssteuer (ESTV form 103 or 102), with the tax due and its payment deadline.
 *
 * @property string $form_code
 * @property int $tax_year
 * @property string $benefit_type
 * @property CarbonInterface $due_date
 * @property string $gross_amount
 * @property string $rate_percent
 * @property string $tax_amount
 * @property string $net_amount
 * @property CarbonInterface $payment_deadline
 * @property string $status
 * @property CarbonInterface|null $paid_on
 * @property string|null $paid_amount
 */
final class VstDeclaration extends BaseEnterpriseModel
{
    public const string Draft = 'draft';

    public const string Declared = 'declared';

    public const string Paid = 'paid';

    public const array Forms = ['103', '102'];

    protected $table = 'tpc_vst_declarations';

    protected function casts(): array
    {
        return [
            'tax_year' => 'integer',
            'resolution_date' => 'date',
            'due_date' => 'date',
            'gross_amount' => 'decimal:2',
            'rate_percent' => 'decimal:2',
            'tax_amount' => 'decimal:2',
            'net_amount' => 'decimal:2',
            'payment_deadline' => 'date',
            'declared_at' => 'datetime',
            'paid_on' => 'date',
            'paid_amount' => 'decimal:2',
            'form_data' => 'array',
        ];
    }

    public function isOpen(): bool
    {
        return $this->status !== self::Paid;
    }
}
