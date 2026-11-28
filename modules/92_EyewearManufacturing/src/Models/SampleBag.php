<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Models;

use App\Models\Contact;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\EyewearManufacturing\Domain\Enums\BagStatus;
use Modules\EyewearManufacturing\Domain\Enums\MissingResolution;

/**
 * Sample bag or trolley in consignment to a sales agent for a campaign or trade fair.
 *
 * @property string|null $agent_contact_id
 * @property string $reference
 * @property string $agent_name
 * @property string $campaign
 * @property int $campaign_year
 * @property BagStatus $status
 * @property Carbon|null $assigned_at
 * @property Carbon|null $reconciled_at
 * @property string|null $outlet_warehouse_id
 * @property MissingResolution|null $missing_resolution
 * @property string|null $invoice_id
 * @property string $missing_amount
 * @property string $commission_deduction
 * @property string|null $created_by
 */
final class SampleBag extends BaseEnterpriseModel
{
    protected $table = 'eyewear_agent_sample_bags';

    protected function casts(): array
    {
        return [
            'campaign_year' => 'integer',
            'status' => BagStatus::class,
            'assigned_at' => 'datetime',
            'reconciled_at' => 'datetime',
            'missing_resolution' => MissingResolution::class,
            'missing_amount' => 'decimal:2',
            'commission_deduction' => 'decimal:2',
        ];
    }

    /**
     * @return HasMany<SampleBagItem, $this>
     */
    public function items(): HasMany
    {
        return $this->hasMany(SampleBagItem::class, 'bag_id');
    }

    /**
     * @return BelongsTo<Contact, $this>
     */
    public function agent(): BelongsTo
    {
        return $this->belongsTo(Contact::class, 'agent_contact_id');
    }
}
