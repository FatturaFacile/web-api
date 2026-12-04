<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Services;

use App\Domain\Procurement\Rfq\Contracts\RfqInvitationPortalNotifierInterface;
use Modules\SupplierPortal\Enums\PortalUserStatus;
use Modules\SupplierPortal\Models\SupplierPortalUser;
use Modules\SupplierPortal\Notifications\RfqInvitationPortalNotification;

/**
 * Sends the in-app RFQ invitation notice to every active portal user of the invited supplier, in the user's language.
 */
final class RfqInvitationPortalNotifier implements RfqInvitationPortalNotifierInterface
{
    public function notifyInvited(
        string $supplierId,
        string $rfqId,
        string $rfqNumber,
        string $rfqTitle,
        string $buyerCompanyName,
        string $submissionDeadlineIso,
    ): int {
        $users = SupplierPortalUser::query()
            ->where('supplier_id', $supplierId)
            ->where('status', PortalUserStatus::Active->value)
            ->get();

        foreach ($users as $user) {
            $user->notify(
                (new RfqInvitationPortalNotification($rfqId, $rfqNumber, $rfqTitle, $buyerCompanyName, $submissionDeadlineIso))
                    ->locale($user->preferredLocale())
            );
        }

        return $users->count();
    }
}
