<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Application\Services;

use Modules\WorkshopTireShop\Domain\Contracts\Clock;
use Modules\WorkshopTireShop\Domain\ValueObjects\LookupKey;

/**
 * The booking deep link of the reminders: <frontend base url>/workshop-tire-shop/booking?plate=...&token=... The token is an expiry plus an HMAC of the
 * company, the plate and the expiry, so a link opens the booking widget for that plate only, only for that company and only for a limited time. The booking
 * endpoint verifies it; the token is not a login.
 */
final readonly class BookingLinkSigner
{
    public function __construct(private CompanyContext $company, private Clock $clock)
    {
    }

    public function link(string $plate, ?string $baseUrl = null): string
    {
        $base = rtrim($baseUrl !== null && $baseUrl !== '' ? $baseUrl : (string) config('app.frontend_url'), '/');
        $normalized = LookupKey::normalize($plate);

        return $base.(string) config('workshop_tire_shop.campaign.booking_path', '/workshop-tire-shop/booking').'?plate='.rawurlencode($normalized).'&token='.rawurlencode($this->token($normalized));
    }

    public function token(string $plate): string
    {
        $expires = $this->clock->now()->addDays(max(1, (int) config('workshop_tire_shop.campaign.link_token_ttl_days', 120)))->getTimestamp();

        return $expires.'.'.$this->signature(LookupKey::normalize($plate), $expires);
    }

    public function verify(string $plate, string $token): bool
    {
        [$expires, $signature] = array_pad(explode('.', $token, 2), 2, '');

        if (! ctype_digit($expires) || (int) $expires < $this->clock->now()->getTimestamp()) {
            return false;
        }

        return hash_equals($this->signature(LookupKey::normalize($plate), (int) $expires), $signature);
    }

    private function signature(string $plate, int $expires): string
    {
        return hash_hmac('sha256', $this->company->tenantId().'|'.$plate.'|'.$expires, (string) config('app.key'));
    }
}
