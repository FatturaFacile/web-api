<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\IntellectualProperty\Domain\Enums\IpStatus;
use Modules\IntellectualProperty\Domain\Enums\IpType;

/**
 * @property string $code
 * @property string $title
 * @property string|null $abstract
 * @property IpType $ip_type
 * @property IpStatus $status
 * @property CarbonInterface|null $earliest_priority_date
 * @property string|null $priority_country_code
 * @property string|null $priority_application_number
 * @property string|null $rd_project_id
 * @property list<string>|null $protected_product_skus
 * @property string|null $oecd_nexus_ratio
 * @property array<string, mixed>|null $metadata
 */
final class IpFamily extends BaseEnterpriseModel
{
    protected $table = 'ip_families';

    /**
     * @return array<string, mixed>
     */
    protected function casts(): array
    {
        return [
            'ip_type' => IpType::class,
            'status' => IpStatus::class,
            'earliest_priority_date' => 'date:Y-m-d',
            'protected_product_skus' => 'array',
            'oecd_nexus_ratio' => 'decimal:4',
            'metadata' => 'array',
        ];
    }

    /** @return HasMany<IpNationalFiling, $this> */
    public function filings(): HasMany
    {
        return $this->hasMany(IpNationalFiling::class, 'ip_family_id');
    }

    /** @return HasMany<IpInventorAward, $this> */
    public function inventorAwards(): HasMany
    {
        return $this->hasMany(IpInventorAward::class, 'ip_family_id');
    }

    /** @return HasMany<IpPatentBoxLedger, $this> */
    public function ledgers(): HasMany
    {
        return $this->hasMany(IpPatentBoxLedger::class, 'ip_family_id');
    }
}
