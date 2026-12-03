<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Application\Services;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Modules\OmnichannelMessaging\Application\Commands\ProcessInboundCustomerReplyWebhookCommand;
use Modules\OmnichannelMessaging\Application\Handlers\ProcessInboundCustomerReplyWebhookHandler;
use Modules\OmnichannelMessaging\Gateways\GatewayResolver;
use Modules\OmnichannelMessaging\Models\OmnichannelMessagingAccount;

/**
 * Turns the verified body of a provider callback into events and applies them inside the tenant of the account.
 */
final class InboundWebhookProcessor
{
    public function __construct(
        private readonly GatewayResolver $gateways,
        private readonly TenantContext $tenants,
        private readonly ProcessInboundCustomerReplyWebhookHandler $handler,
    ) {}

    /**
     * @param  array<string, mixed>  $payload
     * @return int number of events that changed something
     */
    public function process(OmnichannelMessagingAccount $account, array $payload): int
    {
        $events = $this->gateways->for($account->channel_type)->parseWebhook($account, $payload);

        if ($events === []) {
            return 0;
        }

        $tenant = Tenant::query()->find($account->tenant_id);

        if ($tenant === null) {
            return 0;
        }

        return (int) $this->tenants->runWithTenant($tenant, fn (): int => $this->handler->handle(new ProcessInboundCustomerReplyWebhookCommand($account->id, $events)));
    }
}
