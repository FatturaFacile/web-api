<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\CorporateInsurance\Domain\Enums\CoveredAssetType;

/**
 * Link between a policy and an insured fixed asset, fleet vehicle or site, with the declared value and the cover period.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string|null $company_id
 * @property Carbon|null $created_at
 * @property Carbon|null $updated_at
 * @property Carbon|null $deleted_at
 * @property string|null $created_by
 * @property string|null $updated_by
 * @property string|null $deleted_by
 * @property string $policy_id
 * @property CoveredAssetType $asset_type
 * @property string $asset_id
 * @property string $asset_label
 * @property string $declared_value
 * @property string|null $sub_limit
 * @property Carbon $coverage_start
 * @property Carbon|null $coverage_end
 */
final class CoveredAsset extends BaseEnterpriseModel
{
    protected $table = 'policy_covered_assets';

    protected function casts(): array
    {
        return [
            'asset_type' => CoveredAssetType::class,
            'declared_value' => 'decimal:2',
            'sub_limit' => 'decimal:2',
            'coverage_start' => 'date',
            'coverage_end' => 'date',
        ];
    }

    /** @return BelongsTo<CorporatePolicy, $this> */
    public function policy(): BelongsTo
    {
        return $this->belongsTo(CorporatePolicy::class, 'policy_id');
    }
}
