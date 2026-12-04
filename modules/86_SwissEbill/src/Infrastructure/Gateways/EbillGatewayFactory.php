<?php

declare(strict_types=1);

namespace Modules\SwissEbill\Infrastructure\Gateways;

use App\Contracts\Sandbox\SandboxGuard;
use App\Models\Tenant;
use Modules\SwissEbill\Application\Ports\EbillGatewayInterface;
use Modules\SwissEbill\Domain\Exceptions\EbillException;
use Modules\SwissEbill\Models\EbillSetting;

/**
 * Picks the gateway of a company: the sandbox simulator, or the HTTP client for SIX Paynet and PostFinance.
 */
final class EbillGatewayFactory
{
    public function __construct(private readonly SandboxEbillGateway $sandbox, private readonly HttpEbillGateway $http) {}

    public function for(EbillSetting $setting): EbillGatewayInterface
    {
        // A sandbox or demo tenant never reaches the eBill network: the simulator answers and the submission goes to the sink-hole log (Mod 105).
        $tenant = $setting->tenant_id !== null ? Tenant::query()->find($setting->tenant_id) : null;

        if ($tenant !== null && app(SandboxGuard::class)->isActive($tenant)) {
            return new SinkholeEbillGateway($this->sandbox, app(SandboxGuard::class));
        }

        if (! $setting->provider->isSandbox()) {
            return $this->http;
        }

        // Production never silently falls back to the simulator: a sandbox provider is refused there.
        if (app()->isProduction()) {
            throw new EbillException('sandbox_not_allowed', 'The sandbox simulator is not available in production.', 422);
        }

        return $this->sandbox;
    }
}
