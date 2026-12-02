<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Models;

use App\Models\Contact;
use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;

/**
 * Guarantee facility (castelletto fideiussorio): the ceiling a bank or insurer grants for the guarantees it issues.
 *
 * @property string $issuer_bank_id
 * @property string|null $company_id
 * @property string|null $created_by
 * @property string|null $updated_by
 * @property string $code
 * @property string|null $description
 * @property string $currency
 * @property string $ceiling_amount
 * @property CarbonInterface|null $valid_from
 * @property CarbonInterface|null $valid_until
 * @property bool $is_active
 */
final class GuaranteeFacilityLine extends BaseEnterpriseModel
{
    protected $table = 'guarantee_facility_lines';

    protected function casts(): array
    {
        return [
            'ceiling_amount' => 'decimal:4',
            'valid_from' => 'date',
            'valid_until' => 'date',
            'is_active' => 'boolean',
        ];
    }

    /** @return BelongsTo<Contact, $this> */
    public function issuer(): BelongsTo
    {
        return $this->belongsTo(Contact::class, 'issuer_bank_id');
    }

    /** @return HasMany<BankGuaranteeSurety, $this> */
    public function guarantees(): HasMany
    {
        return $this->hasMany(BankGuaranteeSurety::class, 'credit_facility_line_id');
    }
}
