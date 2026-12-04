<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Application\Services;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Carbon\CarbonInterface;
use Illuminate\Support\Str;
use Modules\ReturnableTransportItems\Domain\Enums\CounterpartyType;
use Modules\ReturnableTransportItems\Domain\Exceptions\RtiRuleViolation;
use Modules\ReturnableTransportItems\Models\RtiPortalLink;

/**
 * Account-less customer / carrier portal: the unguessable token of the link (stored hashed) selects the company and the counterparty. The links expire; the
 * public endpoints are throttled by IP. The callback runs inside the tenant of the link.
 */
final class PortalService
{
    public function __construct(private readonly TenantContext $tenants) {}

    /**
     * @return array{token: string, url: string, expires_at: CarbonInterface}
     */
    public function createLink(CounterpartyType $counterpartyType, string $counterpartyId, ?int $ttlDays = null): array
    {
        $token = Str::random(48);
        $expires = CarbonImmutable::now()->addDays($ttlDays ?? (int) config('rti.portal.link_ttl_days', 30));

        RtiPortalLink::query()->create([
            'counterparty_type' => $counterpartyType,
            'counterparty_id' => $counterpartyId,
            'token_hash' => $this->hash($token),
            'expires_at' => $expires,
        ]);

        return ['token' => $token, 'url' => rtrim((string) config('app.frontend_url'), '/').'/rti-portal/'.$token, 'expires_at' => $expires];
    }

    /**
     * @template TReturn
     *
     * @param  callable(CounterpartyType, string): TReturn  $callback
     * @return TReturn
     */
    public function withToken(string $token, callable $callback): mixed
    {
        $link = RtiPortalLink::withoutGlobalScopes()->where('token_hash', $this->hash($token))->whereNull('deleted_at')->first();

        if ($link === null || $link->tenant_id === null) {
            throw RtiRuleViolation::because('PORTAL_LINK_INVALID', [], 404);
        }

        if ($link->expires_at->lt(CarbonImmutable::now())) {
            throw RtiRuleViolation::because('PORTAL_LINK_EXPIRED', [], 410);
        }

        $tenant = Tenant::query()->find($link->tenant_id);

        if ($tenant === null) {
            throw RtiRuleViolation::because('PORTAL_LINK_INVALID', [], 404);
        }

        return $this->tenants->runWithTenant($tenant, function () use ($link, $callback): mixed {
            RtiPortalLink::query()->whereKey($link->getKey())->update(['last_used_at' => now()]);

            return $callback($link->counterparty_type, (string) $link->counterparty_id);
        });
    }

    public function hash(string $token): string
    {
        return hash('sha256', $token);
    }
}
