<?php

declare(strict_types=1);

namespace Modules\SDI\Services;

use App\Contracts\Sandbox\SandboxGuard;
use App\Exceptions\SdiProviderException;
use App\Models\Tenant;
use Modules\SDI\Contracts\SdiGateway;
use Modules\SDI\Enums\SdiChannel;
use Modules\SDI\Gateways\AcubeGateway;
use Modules\SDI\Gateways\ArubaGateway;
use Modules\SDI\Gateways\InvoicetronicGateway;
use Modules\SDI\Gateways\LocalGateway;
use Modules\SDI\Gateways\ManualGateway;
use Modules\SDI\Gateways\OpenapiGateway;
use Modules\SDI\Gateways\PecGateway;
use Modules\SDI\Gateways\SandboxGateway;

/**
 * Finds the SDI channel of a tenant. Each company of an installation can use a different one.
 */
final class SdiGatewayManager
{
    public function channelFor(?Tenant $tenant): ?SdiChannel
    {
        return SdiChannel::tryFrom((string) ($tenant?->sdi_channel ?: config('services.sdi.default_channel')));
    }

    /**
     * @throws SdiProviderException when the tenant has not chosen a channel
     */
    public function for(?Tenant $tenant): SdiGateway
    {
        // A sandbox or demo tenant never reaches SDI, whatever channel it was cloned with: the file goes to the sink-hole log (Mod 105).
        if ($tenant !== null && app(SandboxGuard::class)->isActive($tenant)) {
            return app(SandboxGateway::class);
        }

        $channel = $this->channelFor($tenant);

        if ($channel === null) {
            throw new SdiProviderException(__('sdi.channel_not_configured'));
        }

        return app(match ($channel) {
            SdiChannel::Pec => PecGateway::class,
            SdiChannel::Openapi => OpenapiGateway::class,
            SdiChannel::Acube => AcubeGateway::class,
            SdiChannel::Invoicetronic => InvoicetronicGateway::class,
            SdiChannel::Aruba => ArubaGateway::class,
            SdiChannel::Manual => ManualGateway::class,
            SdiChannel::Local => LocalGateway::class,
        });
    }
}
