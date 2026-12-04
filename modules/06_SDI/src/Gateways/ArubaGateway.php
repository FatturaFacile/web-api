<?php

declare(strict_types=1);

namespace Modules\SDI\Gateways;

use App\Exceptions\SdiProviderException;
use App\Models\Tenant;
use Illuminate\Http\Request;
use Illuminate\Validation\ValidationException;
use Modules\ArubaEInvoicing\Application\Services\ArubaSyncService;
use Modules\ArubaEInvoicing\Application\Services\ArubaUploadService;
use Modules\ArubaEInvoicing\Domain\Exceptions\ArubaApiException;
use Modules\ArubaEInvoicing\Models\ArubaConfiguration;
use Modules\SDI\Contracts\SdiGateway;
use Modules\SDI\DTOs\SdiInboundItem;

/**
 * Aruba Fatturazione Elettronica API v2 as an SDI channel. The invoice engine sends through it like through any provider; the module
 * ArubaEInvoicing keeps its own ledger, so receipts and supplier invoices are applied by that module while the channel is polled, and the poll
 * returns nothing for the generic inbound processor to apply twice.
 */
final class ArubaGateway implements SdiGateway
{
    public function __construct(
        private readonly ArubaUploadService $uploads,
        private readonly ArubaSyncService $sync,
    ) {}

    public function name(): string
    {
        return 'aruba';
    }

    public function send(Tenant $tenant, string $fileName, string $xml): array
    {
        try {
            $result = $this->uploads->uploadUnsigned($this->configuration(), $fileName, $xml, ['sender_vat' => null]);
        } catch (ArubaApiException $e) {
            throw new SdiProviderException($e->getMessage(), previous: $e);
        } catch (ValidationException $e) {
            throw new SdiProviderException(implode(' ', array_map('strval', $e->errors()['file'] ?? [$e->getMessage()])), previous: $e);
        }

        return [
            'uuid' => (string) ($result['upload_file_name'] ?? $fileName),
            'response' => ['provider' => 'aruba', 'upload_file_name' => $result['upload_file_name']],
        ];
    }

    public function poll(Tenant $tenant): array
    {
        $configuration = ArubaConfiguration::query()->where('enabled', true)->first();

        if ($configuration === null) {
            return [];
        }

        try {
            $this->sync->syncOut($configuration);
            $this->sync->syncIn($configuration, $tenant);
        } catch (ArubaApiException $e) {
            // A limit of Aruba is not a failure of the channel: the next poll continues from the stored cursor.
            if ($e->category !== ArubaApiException::RateLimited) {
                throw new SdiProviderException($e->getMessage(), previous: $e);
            }
        }

        return [];
    }

    public function acknowledge(Tenant $tenant, SdiInboundItem $item): void {}

    /**
     * The generic webhook only wakes the poll up: it carries the API key of the tenant as a bearer token, or in the token query parameter.
     */
    public function verifyWebhook(Tenant $tenant, Request $request): bool
    {
        $secret = (string) ArubaConfiguration::withoutGlobalScopes()->where('tenant_id', $tenant->id)->value('webhook_secret_hash');
        $given = (string) ($request->bearerToken() ?: $request->query('token', $request->header('Authorization', '')));

        return $secret !== '' && $given !== '' && hash_equals($secret, ArubaConfiguration::hashSecret($given));
    }

    /**
     * @throws SdiProviderException when the tenant has not configured Aruba
     */
    private function configuration(): ArubaConfiguration
    {
        return ArubaConfiguration::query()->where('enabled', true)->first()
            ?? throw new SdiProviderException(__('sdi.credentials_missing', ['provider' => 'aruba', 'key' => 'username']));
    }
}
