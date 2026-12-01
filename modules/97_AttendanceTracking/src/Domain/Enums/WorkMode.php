<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Domain\Enums;

use Modules\AttendanceTracking\Domain\Enums\Concerns\HasValues;

enum WorkMode: string
{
    use HasValues;

    case OnSiteOffice = 'on_site_office';
    case RemoteSmartWorking = 'remote_smart_working';
    case FieldClientSite = 'field_client_site';
    case BusinessTrip = 'business_trip';

    /** Whether a position is captured at the punch: never for remote work (privacy by design). */
    public function capturesPosition(): bool
    {
        return $this !== self::RemoteSmartWorking;
    }

    /** Whether the day counts for the meal voucher (buono pasto): the employee eats away from home. */
    public function givesMealVoucher(): bool
    {
        return $this === self::OnSiteOffice || $this === self::FieldClientSite;
    }
}
