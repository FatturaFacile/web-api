<?php

declare(strict_types=1);

namespace Modules\FiscalEngine\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;

/**
 * One effective-dated fiscal rule: the value a rule type and code has in a country between two dates (VAT rates, VAT form boxes,
 * stamp duty, withholding taxes, deadlines). Rows without a company are the global statutory values.
 *
 * @property string $country
 * @property string $rule_type
 * @property string $code
 * @property string|null $value_decimal
 * @property array<string, mixed>|null $value
 * @property CarbonInterface $valid_from
 * @property CarbonInterface|null $valid_to
 * @property bool $is_active
 * @property string|null $legal_reference
 * @property string|null $notes
 */
final class FiscalRule extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    public const string TypeVatRate = 'vat_rate';

    public const string TypeVatBox = 'vat_box';

    public const string TypeStampDuty = 'stamp_duty';

    public const string TypeWithholdingTax = 'withholding_tax';

    public const string TypeDeadline = 'deadline';

    /**
     * @var list<string>
     */
    public const array Types = [self::TypeVatRate, self::TypeVatBox, self::TypeStampDuty, self::TypeWithholdingTax, self::TypeDeadline];

    protected $table = 'fiscal_rules';

    protected function casts(): array
    {
        return [
            'value_decimal' => 'decimal:6',
            'value' => 'array',
            'valid_from' => 'date',
            'valid_to' => 'date',
            'is_active' => 'boolean',
        ];
    }

    public function isValidOn(string $date): bool
    {
        return $this->is_active
            && $this->valid_from->toDateString() <= $date
            && ($this->valid_to === null || $this->valid_to->toDateString() >= $date);
    }

    /**
     * The decimal value cut to a scale ("8.100000" becomes "8.10"), null when the rule carries no decimal.
     */
    public function decimal(int $scale = 2): ?string
    {
        return $this->value_decimal === null ? null : number_format((float) $this->value_decimal, $scale, '.', '');
    }
}
