<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Models;

use App\Models\Contact;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\SoftwareMspOperations\Domain\Enums\BillingCycle;
use Modules\SoftwareMspOperations\Domain\Enums\CloudStatus;
use Modules\SoftwareMspOperations\Domain\Enums\CloudVendor;
use Modules\SoftwareMspOperations\Domain\Enums\LicenseUnit;

/**
 * Cloud / SaaS subscription resold to a customer (Microsoft CSP / NCE, Google Workspace, backup, cybersecurity): seats or GB, selling price and distributor cost.
 *
 * @property CloudVendor $vendor
 * @property LicenseUnit $unit
 * @property string $quantity
 * @property string $unit_price
 * @property string $unit_cost
 * @property BillingCycle $billing_cycle
 * @property Carbon $billing_anchor
 * @property CloudStatus $status
 * @property Carbon $started_on
 * @property Carbon|null $ended_on
 * @property Carbon|null $billed_through
 * @property string $tax_rate
 */
final class MspCloudSubscription extends BaseEnterpriseModel
{
    protected $table = 'msp_cloud_subscriptions';

    protected function casts(): array
    {
        return [
            'vendor' => CloudVendor::class,
            'unit' => LicenseUnit::class,
            'quantity' => 'decimal:2',
            'unit_price' => 'decimal:4',
            'unit_cost' => 'decimal:4',
            'billing_cycle' => BillingCycle::class,
            'billing_anchor' => 'date',
            'status' => CloudStatus::class,
            'started_on' => 'date',
            'ended_on' => 'date',
            'billed_through' => 'date',
            'tax_rate' => 'decimal:2',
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
     * @return BelongsTo<MspContract, $this>
     */
    public function contract(): BelongsTo
    {
        return $this->belongsTo(MspContract::class, 'msp_contract_id');
    }

    /**
     * @return HasMany<SubscriptionSeatEvent, $this>
     */
    public function seatEvents(): HasMany
    {
        return $this->hasMany(SubscriptionSeatEvent::class, 'cloud_subscription_id');
    }
}
