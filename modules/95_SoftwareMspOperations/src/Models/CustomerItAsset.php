<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Models;

use App\Models\Contact;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\SoftwareMspOperations\Domain\Enums\AssetStatus;
use Modules\SoftwareMspOperations\Domain\Enums\AssetType;
use Modules\SoftwareMspOperations\Domain\Enums\Criticality;

/**
 * Configuration item of the customer CMDB: server, firewall, NAS, endpoint, cloud tenant or software license with serial, network data, warranty and maintenance dates.
 *
 * @property AssetType $asset_type
 * @property AssetStatus $status
 * @property Criticality $criticality
 * @property Carbon|null $purchased_on
 * @property Carbon|null $warranty_expires_on
 * @property Carbon|null $maintenance_expires_on
 * @property Carbon|null $warranty_alert_sent_for
 * @property Carbon|null $maintenance_alert_sent_for
 * @property array<string, mixed>|null $custom_attributes
 */
final class CustomerItAsset extends BaseEnterpriseModel
{
    protected $table = 'customer_it_assets';

    protected function casts(): array
    {
        return [
            'asset_type' => AssetType::class,
            'status' => AssetStatus::class,
            'criticality' => Criticality::class,
            'purchased_on' => 'date',
            'warranty_expires_on' => 'date',
            'maintenance_expires_on' => 'date',
            'warranty_alert_sent_for' => 'date',
            'maintenance_alert_sent_for' => 'date',
            'custom_attributes' => 'array',
        ];
    }

    /**
     * @return BelongsTo<Contact, $this>
     */
    public function customer(): BelongsTo
    {
        return $this->belongsTo(Contact::class, 'customer_id');
    }

    /**
     * @return HasMany<CustomerItAssetLink, $this>
     */
    public function links(): HasMany
    {
        return $this->hasMany(CustomerItAssetLink::class, 'customer_it_asset_id');
    }
}
