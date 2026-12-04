<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Models;

use App\Models\Contact;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\PagoPaEbillHub\Domain\Enums\SubscriptionStatus;

/**
 * The eBill subscription of a customer towards one biller, as the SIX Paynet recipient directory last answered (cached, refreshed on demand).
 *
 * @property string $customer_id
 * @property string $biller_profile_id
 * @property string|null $ebill_account_id
 * @property string|null $lookup_email
 * @property string|null $lookup_uid
 * @property SubscriptionStatus $subscription_status
 * @property bool $standing_approval_active
 * @property Carbon|null $last_verified_at
 */
final class EbillRecipientSubscription extends BaseEnterpriseModel
{
    protected $table = 'ebill_recipient_subscriptions';

    protected function casts(): array
    {
        return [
            'subscription_status' => SubscriptionStatus::class,
            'standing_approval_active' => 'boolean',
            'last_verified_at' => 'datetime',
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
     * @return BelongsTo<EbillBillerProfile, $this>
     */
    public function biller(): BelongsTo
    {
        return $this->belongsTo(EbillBillerProfile::class, 'biller_profile_id');
    }

    public function canReceiveEbill(): bool
    {
        return $this->subscription_status === SubscriptionStatus::Active;
    }
}
