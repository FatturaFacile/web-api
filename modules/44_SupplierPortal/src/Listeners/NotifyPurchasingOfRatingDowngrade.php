<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Listeners;

use App\Models\User;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Notification;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierPortal\Enums\VendorRatingTier;
use Modules\SupplierPortal\Events\VendorRatingTierChanged;
use Modules\SupplierPortal\Notifications\VendorRatingTierDowngradedNotification;
use Modules\SupplierPortal\Services\DocumentExpiryAlertService;

/**
 * Alerts the purchasing staff when a supplier falls to tier C or BLOCKED from a better tier (or is rated C or BLOCKED for the
 * first time). Improvements and moves between A and B are not notified.
 */
final class NotifyPurchasingOfRatingDowngrade
{
    public function handle(VendorRatingTierChanged $event): void
    {
        $tier = $event->tier === null ? null : VendorRatingTier::tryFrom($event->tier);

        if ($tier === null || $tier->rank() > VendorRatingTier::C->rank()) {
            return;
        }

        $previous = $event->previousTier === null ? null : VendorRatingTier::tryFrom($event->previousTier);

        if ($previous !== null && $previous->rank() <= $tier->rank()) {
            return;
        }

        $supplier = Supplier::withoutGlobalScopes()->where('tenant_id', $event->tenantId)->whereKey($event->supplierId)->first();

        if ($supplier === null) {
            return;
        }

        $ids = DB::table('tenant_user')->where('tenant_id', $event->tenantId)->whereIn('role', DocumentExpiryAlertService::RecipientRoles)->pluck('user_id')->all();

        Notification::send(User::query()->whereIn('id', $ids)->get(), new VendorRatingTierDowngradedNotification((string) $supplier->company_name, (string) $supplier->id, $event->previousTier, $tier->value, $event->score));
    }
}
