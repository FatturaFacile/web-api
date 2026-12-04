<?php

declare(strict_types=1);

namespace Modules\Treasury\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * @property string $f24_delegation_id
 * @property string $section
 * @property string $tax_code
 * @property string|null $institution_code
 * @property string|null $reference_number
 * @property string|null $installment
 * @property string|null $reference_period
 * @property string|null $reference_year
 * @property string $debit_amount
 * @property string $credit_amount
 * @property int $position
 * @property string $line_kind
 * @property string|null $source_type
 * @property string|null $source_id
 * @property string|null $reference_period_to
 * @property array<string, mixed>|null $imu_flags
 * @property string|null $description
 */
final class F24DelegationLine extends BaseEnterpriseModel
{
    public const SECTION_ERARIO = 'erario';

    public const SECTION_INPS = 'inps';

    public const SECTION_REGIONI = 'regioni';

    public const SECTION_IMU = 'imu';

    public const SECTION_INAIL = 'inail';

    /**
     * @var list<string>
     */
    public const SECTIONS = [self::SECTION_ERARIO, self::SECTION_INPS, self::SECTION_REGIONI, self::SECTION_IMU, self::SECTION_INAIL];

    public const KIND_TAX = 'tax';

    public const KIND_COMPENSATION = 'compensation';

    public const KIND_RAV_INTEREST = 'ravvedimento_interest';

    public const KIND_RAV_PENALTY = 'ravvedimento_penalty';

    /**
     * @var list<string>
     */
    public const KINDS = [self::KIND_TAX, self::KIND_COMPENSATION, self::KIND_RAV_INTEREST, self::KIND_RAV_PENALTY];

    protected $table = 'f24_delegation_lines';

    protected function casts(): array
    {
        return [
            'debit_amount' => 'decimal:2',
            'credit_amount' => 'decimal:2',
            'position' => 'integer',
            'imu_flags' => 'array',
        ];
    }

    /**
     * @return BelongsTo<F24Delegation, $this>
     */
    public function delegation(): BelongsTo
    {
        return $this->belongsTo(F24Delegation::class, 'f24_delegation_id');
    }
}
