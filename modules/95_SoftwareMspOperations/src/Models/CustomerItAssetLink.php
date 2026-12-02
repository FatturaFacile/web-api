<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * Link of a configuration item to a helpdesk ticket or a maintenance contract.
 */
final class CustomerItAssetLink extends BaseEnterpriseModel
{
    protected $table = 'customer_it_asset_links';

    /**
     * @return BelongsTo<CustomerItAsset, $this>
     */
    public function asset(): BelongsTo
    {
        return $this->belongsTo(CustomerItAsset::class, 'customer_it_asset_id');
    }
}
