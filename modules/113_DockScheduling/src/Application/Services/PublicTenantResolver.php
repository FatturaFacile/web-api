<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Application\Services;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Modules\DockScheduling\Exceptions\DockSchedulingException;
use Modules\DockScheduling\Models\DockAppointment;

/**
 * Finds the appointment behind a public credential and runs the work inside the tenant of that appointment: the unguessable booking token (stored hashed) of
 * the carrier link, or the signed QR code / booking reference + plate of the gate kiosk. The credential selects the tenant; the endpoints are throttled by IP.
 */
final class PublicTenantResolver
{
    public function __construct(private readonly TenantContext $tenants, private readonly BookingLinkService $links) {}

    /**
     * @template TReturn
     *
     * @param  callable(DockAppointment): TReturn  $callback
     * @return TReturn
     */
    public function withToken(string $token, callable $callback): mixed
    {
        $found = DockAppointment::withoutGlobalScopes()->where('booking_token', $this->links->hash($token))->whereNull('deleted_at')->first();

        if ($found === null || $found->tenant_id === null) {
            throw DockSchedulingException::refuse('link_invalid', 'The booking link is not valid.', [], 404);
        }

        if ($found->token_expires_at !== null && $found->token_expires_at->lt(CarbonImmutable::now())) {
            throw DockSchedulingException::refuse('link_expired', 'The booking link has expired.', [], 410);
        }

        return $this->inTenant($found, $callback);
    }

    /**
     * @template TReturn
     *
     * @param  callable(DockAppointment): TReturn  $callback
     * @return TReturn
     */
    public function withKioskCredentials(?string $qrCode, ?string $reference, ?string $plate, callable $callback): mixed
    {
        $found = null;

        if ($qrCode !== null && $qrCode !== '') {
            $ref = $this->links->referenceOfQr($qrCode);
            $found = $ref === null ? null : DockAppointment::withoutGlobalScopes()->where('booking_reference', $ref)->whereNull('deleted_at')->first();
        } elseif ($reference !== null && $reference !== '' && $plate !== null && $plate !== '') {
            $candidate = DockAppointment::withoutGlobalScopes()->where('booking_reference', strtoupper(trim($reference)))->whereNull('deleted_at')->first();
            $wanted = $this->normalizePlate($plate);

            if ($candidate !== null && ($this->normalizePlate((string) $candidate->tractor_plate) === $wanted || $this->normalizePlate((string) $candidate->trailer_plate) === $wanted)) {
                $found = $candidate;
            }
        }

        if ($found === null || $found->tenant_id === null) {
            throw DockSchedulingException::refuse('booking_not_found', 'No booking matches the code or the reference and plate.', [], 404);
        }

        return $this->inTenant($found, $callback);
    }

    public function normalizePlate(string $plate): string
    {
        return strtoupper((string) preg_replace('/[^A-Za-z0-9]/', '', $plate));
    }

    /**
     * @template TReturn
     *
     * @param  callable(DockAppointment): TReturn  $callback
     * @return TReturn
     */
    private function inTenant(DockAppointment $found, callable $callback): mixed
    {
        $tenant = Tenant::query()->find($found->tenant_id);

        if ($tenant === null) {
            throw DockSchedulingException::refuse('booking_not_found', 'No booking matches the code or the reference and plate.', [], 404);
        }

        return $this->tenants->runWithTenant($tenant, fn (): mixed => $callback(DockAppointment::query()->findOrFail($found->id)));
    }
}
