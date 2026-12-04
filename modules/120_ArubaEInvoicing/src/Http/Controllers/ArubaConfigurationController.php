<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Services\Tenancy\TenantContext;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response;
use Modules\ArubaEInvoicing\Application\Services\ArubaConfigurationService;
use Modules\ArubaEInvoicing\Http\Controllers\Concerns\InteractsWithAruba;
use Modules\ArubaEInvoicing\Http\Requests\UpdateArubaConfigurationRequest;
use Modules\ArubaEInvoicing\Jobs\SyncArubaJob;
use Modules\SDI\Enums\SdiChannel;

/**
 * Aruba settings of the company: environment, credentials, tier, connection test, webhook URLs and key, usage gauge.
 */
final class ArubaConfigurationController extends Controller
{
    use InteractsWithAruba;

    public function __construct(private readonly ArubaConfigurationService $configurations, private readonly TenantContext $tenantContext) {}

    public function show(): JsonResponse
    {
        $configuration = $this->configurations->current();

        return $this->successResponse(
            $configuration === null ? $this->empty() : $this->configurations->describe($configuration, revealWebhookSecret: true),
            $this->message('configuration_shown'),
        );
    }

    public function update(UpdateArubaConfigurationRequest $request): JsonResponse
    {
        $data = $request->validated();
        $configuration = $this->configurations->save($data, $this->userId());

        if ($request->boolean('activate_channel')) {
            // From now on the invoice engine sends and reads through Aruba for this company.
            $this->tenantContext->getTenant()?->forceFill(['sdi_channel' => SdiChannel::Aruba->value, 'sdi_environment' => $configuration->environment === 'demo' ? 'sandbox' : 'production'])->save();
        }

        return $this->successResponse($this->configurations->describe($configuration, revealWebhookSecret: true), $this->message('configuration_saved'));
    }

    public function testConnection(): JsonResponse|Response
    {
        return $this->guard(function (): JsonResponse {
            $configuration = $this->configuration();
            $result = $this->configurations->testConnection($configuration);

            return $this->successResponse([
                'ok' => $result['ok'],
                'error' => $result['error'],
                'configuration' => $this->configurations->describe($configuration->refresh()),
            ], $this->message($result['ok'] ? 'connection_ok' : 'connection_failed'));
        });
    }

    public function rotateWebhookSecret(): JsonResponse|Response
    {
        return $this->guard(function (): JsonResponse {
            $configuration = $this->configuration();
            $this->configurations->rotateWebhookSecret($configuration);

            return $this->successResponse($this->configurations->describe($configuration->refresh(), revealWebhookSecret: true), $this->message('webhook_secret_rotated'));
        });
    }

    public function sync(): JsonResponse|Response
    {
        return $this->guard(function (): JsonResponse {
            $this->configuration();
            SyncArubaJob::dispatch((string) $this->tenantContext->getTenantId());

            return $this->successResponse(null, $this->message('sync_queued'), Response::HTTP_ACCEPTED);
        });
    }

    /**
     * @return array<string, mixed>
     */
    private function empty(): array
    {
        return [
            'id' => null,
            'environment' => 'demo',
            'has_credentials' => false,
            'reference_recipient_code' => config('aruba_einvoicing.recipient_code'),
            'codice_destinatario' => config('aruba_einvoicing.recipient_code'),
            'tiers' => config('aruba_einvoicing.tiers'),
            'webhook_urls' => $this->configurations->webhookUrls(),
            'webhook_secret' => null,
        ];
    }
}
