<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Application\Commands;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Http\Request;
use Modules\PagoPaEbillHub\Models\EbillBillerProfile;
use Modules\SwissEbill\Application\Services\EbillNotificationProcessor;
use Modules\SwissEbill\Domain\Enums\EbillEventSource;
use Modules\SwissEbill\Domain\Exceptions\EbillException;
use Modules\SwissEbill\Infrastructure\Webhook\EbillWebhookPayloadParser;
use Modules\SwissEbill\Infrastructure\Webhook\WebhookSignatureVerifier;

/**
 * Status notifications pushed by the network for the transmissions of a biller profile (delivery receipts, approvals, rejections, settlement). The profile
 * is found by its unguessable slug and the HMAC signature is checked with the secret of that profile before anything is parsed; the events are applied
 * through the same idempotent processor as the Mod 283 webhook.
 */
final class ProcessEbillHubWebhookHandler
{
    public function __construct(
        private readonly WebhookSignatureVerifier $verifier,
        private readonly EbillWebhookPayloadParser $parser,
        private readonly EbillNotificationProcessor $processor,
        private readonly TenantContext $tenants,
    ) {}

    /**
     * @param  array<string, mixed>  $body
     * @return list<array{event_id: string, outcome: string}>
     *
     * @throws EbillException unknown_webhook (404), invalid_signature (401), payload_unreadable (422), unknown_transaction (404)
     */
    public function handle(string $slug, Request $request, array $body): array
    {
        $profile = EbillBillerProfile::withoutGlobalScopes()->where('webhook_slug', $slug)->first();

        if ($profile === null || ! $profile->active) {
            // The same answer for an unknown slug and a disabled biller: the endpoint reveals nothing.
            throw new EbillException('unknown_webhook', 'Unknown webhook endpoint.', 404);
        }

        $setting = $profile->toGatewaySetting();
        $this->verifier->verify($setting, $request);
        $events = $this->parser->parse($body);
        $tenant = Tenant::query()->findOrFail($profile->tenant_id);

        return $this->tenants->runWithTenant($tenant, function () use ($setting, $events): array {
            $results = [];

            foreach ($events as $event) {
                $results[] = $this->processor->process($setting, $event['notification'], EbillEventSource::GatewayWebhook, $event['raw']);
            }

            return $results;
        });
    }
}
