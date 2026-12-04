<?php

declare(strict_types=1);

namespace App\Contracts\Sandbox;

use App\Models\Tenant;

/**
 * The sink-hole switch of the sandbox and demo tenants (Mod 105). Every outbound integration (SDI, eBill, open banking, e-mail, SMS, webhooks) asks
 * whether the tenant is a sandbox and, when it is, hands what it would have sent to capture() instead of sending it.
 */
interface SandboxGuard
{
    /**
     * Whether the tenant (default: the active one) is a sandbox or demo tenant, so nothing may leave the platform for it.
     */
    public function isActive(?Tenant $tenant = null): bool;

    /**
     * Records what would have been sent in the sink-hole log of the sandbox.
     *
     * @param  string  $channel  email, sms, notification, sdi, ebill, qr_bill, banking, webhook or http
     * @param  array<string, mixed>  $payload
     */
    public function capture(string $channel, ?string $destination, ?string $subject, array $payload, ?Tenant $tenant = null): void;
}
