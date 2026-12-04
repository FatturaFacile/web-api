<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Application\Services;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Http\Request;
use InvalidArgumentException;
use Modules\ArubaEInvoicing\Domain\Enums\ArubaInvoiceStatus;
use Modules\ArubaEInvoicing\Jobs\ProcessArubaWebhookJob;
use Modules\ArubaEInvoicing\Models\ArubaConfiguration;
use Modules\ArubaEInvoicing\Models\ArubaTransmission;
use Modules\ArubaEInvoicing\Models\ArubaWebhookLog;
use Throwable;

/**
 * Callbacks of Aruba (chapter 14): createInvoice, createNotification, updateInvoiceStatus, updateUsage.
 * Aruba sends a static API key in the Authorization header (the key of the tenant identifies it, as the URLs are shared), from known IPs, and retries
 * five times when the answer is not 200. Each call is logged raw (without the key), is idempotent by the hash of its body and is processed by a job.
 */
final class ArubaWebhookService
{
    public const int Accepted = 202;

    public const int Duplicate = 200;

    public function __construct(
        private readonly TenantContext $tenantContext,
        private readonly ArubaTransmissionLedger $ledger,
        private readonly ArubaSyncService $sync,
    ) {}

    /**
     * Tenant configuration whose API key is the one of the request, null when none matches.
     */
    public function authenticate(Request $request): ?ArubaConfiguration
    {
        $key = trim((string) preg_replace('/^Bearer\s+/i', '', (string) $request->header('Authorization')));

        if ($key === '') {
            return null;
        }

        $configuration = ArubaConfiguration::withoutGlobalScopes()->where('webhook_secret_hash', ArubaConfiguration::hashSecret($key))->first();

        return $configuration !== null && $configuration->enabled && hash_equals((string) $configuration->webhook_secret, $key) ? $configuration : null;
    }

    public function ipAllowed(Request $request): bool
    {
        $allowed = (array) config('aruba_einvoicing.webhook_allowed_ips', []);

        return $allowed === [] || in_array((string) $request->ip(), $allowed, true);
    }

    /**
     * Keep the call and queue its processing. A call already received is not stored twice; one that never got processed is queued again.
     *
     * @return array{log: ArubaWebhookLog, status: int}
     */
    public function accept(ArubaConfiguration $configuration, string $endpoint, Request $request): array
    {
        $tenant = Tenant::query()->findOrFail($configuration->tenant_id);
        $body = (string) $request->getContent();

        $log = $this->tenantContext->runWithTenant($tenant, fn (): ArubaWebhookLog => ArubaWebhookLog::query()->firstOrCreate(
            ['endpoint' => $endpoint, 'idempotency_key' => hash('sha256', $endpoint."\n".$body)],
            [
                'aruba_username' => $this->username($body),
                'headers' => $this->safeHeaders($request),
                'payload' => $body,
                'source_ip' => $request->ip(),
                'signature_valid' => true,
                'state' => 'received',
            ],
        ));

        if ($log->state === 'processed') {
            return ['log' => $log, 'status' => self::Duplicate];
        }

        ProcessArubaWebhookJob::dispatch($log->id, $tenant->id);

        return ['log' => $log, 'status' => self::Accepted];
    }

    /**
     * Apply a logged call. Runs in the tenant context; an error is kept on the log and rethrown so the queue retries.
     *
     * @throws Throwable
     */
    public function process(ArubaWebhookLog $log): void
    {
        if ($log->state === 'processed') {
            return;
        }

        try {
            $payload = json_decode((string) $log->payload, true, 512, JSON_THROW_ON_ERROR);

            if (! is_array($payload)) {
                throw new InvalidArgumentException('The callback body is not a JSON object.');
            }

            $configuration = ArubaConfiguration::query()->firstOrFail();

            match ($log->endpoint) {
                'createInvoice' => $this->createInvoice($configuration, $payload),
                'createNotification' => $this->createNotification($payload),
                'updateInvoiceStatus' => $this->updateInvoiceStatus($payload),
                'updateUsage' => $this->updateUsage($configuration, $payload),
                default => throw new InvalidArgumentException("Unknown callback [{$log->endpoint}]."),
            };

            $log->forceFill(['state' => 'processed', 'processed_at' => now(), 'error' => null])->save();
        } catch (Throwable $e) {
            $log->forceFill(['state' => 'failed', 'error' => mb_substr($e->getMessage(), 0, 2000)])->save();

            throw $e;
        }
    }

    /**
     * A new invoice received from the SDI. The metadata file (notification MT) arrives in the same call.
     *
     * @param  array<string, mixed>  $payload
     */
    private function createInvoice(ArubaConfiguration $configuration, array $payload): void
    {
        $tenant = Tenant::query()->findOrFail($configuration->tenant_id);

        $this->sync->receive($configuration, $tenant, [
            'filename' => (string) $payload['sdiInvoiceFileName'],
            'idSdi' => (string) $payload['sdiIdentification'],
            'file' => (string) $payload['invoiceXmlBase64'],
            'receiver' => ['vatCode' => $payload['vatCode'] ?? null, 'countryCode' => $payload['countryCode'] ?? null, 'fiscalCode' => $payload['fiscalCode'] ?? null],
            'creationDate' => now()->toIso8601String(),
        ]);

        $metadata = isset($payload['metadataXmlBase64']) ? base64_decode((string) $payload['metadataXmlBase64'], true) : false;

        if ($metadata !== false && ! empty($payload['sdiMetadataFileName'])) {
            $this->ledger->recordNotification(ArubaTransmission::In, [
                'filename' => (string) $payload['sdiMetadataFileName'],
                'type' => 'MT',
                'invoice_filename' => (string) $payload['sdiInvoiceFileName'],
                'sdi_id' => (string) $payload['sdiIdentification'],
                'xml' => $metadata,
            ]);
        }
    }

    /**
     * @param  array<string, mixed>  $payload
     */
    private function createNotification(array $payload): void
    {
        $xml = base64_decode((string) $payload['notifyXmlBase64'], true);

        $this->ledger->recordNotification(strtolower((string) $payload['inOut']) === 'in' ? ArubaTransmission::In : ArubaTransmission::Out, [
            'filename' => (string) $payload['notifyFileName'],
            'type' => (string) $payload['notifyType'],
            'sdi_id' => (string) $payload['sdiIdentification'],
            'notified_at' => isset($payload['notificationDate']) ? (string) $payload['notificationDate'] : null,
            'xml' => $xml === false ? null : $xml,
        ]);
    }

    /**
     * Status of a sent invoice: Inviata (accepted by the SDI) or Errore Elaborazione (with the description of the error).
     *
     * @param  array<string, mixed>  $payload
     */
    private function updateInvoiceStatus(array $payload): void
    {
        $transmission = ArubaTransmission::query()->firstOrNew(['direction' => ArubaTransmission::Out, 'filename' => (string) $payload['invoiceFileName']]);

        if (! $transmission->exists) {
            $transmission->fill(['status' => ArubaInvoiceStatus::Processing->value, 'source' => 'webhook', 'last_synced_at' => now()])->save();
        }

        if (! empty($payload['sdiIdentification'])) {
            $transmission->forceFill(['sdi_id' => (string) $payload['sdiIdentification']])->save();
        }

        $status = ArubaInvoiceStatus::fromAruba((string) $payload['status']);
        $description = (string) ($payload['errorDescription'] ?? '');

        if ($status === ArubaInvoiceStatus::ProcessingError) {
            $transmission->forceFill(['sync_error_description' => mb_substr($description, 0, 500)])->save();
        }

        $this->ledger->applyStatus($transmission, $status, $description !== '' ? $description : (string) $payload['status']);
        $this->ledger->linkInvoice($transmission);
    }

    /**
     * @param  array<string, mixed>  $payload
     */
    private function updateUsage(ArubaConfiguration $configuration, array $payload): void
    {
        $configuration->forceFill([
            'used_space_kb' => (int) $payload['usedSpaceKB'],
            'max_space_kb' => (int) $payload['maxSpaceKB'],
            'last_usage_update_at' => now(),
        ])->save();
    }

    private function username(string $body): ?string
    {
        $decoded = json_decode($body, true);

        return is_array($decoded) && isset($decoded['username']) ? mb_substr((string) $decoded['username'], 0, 190) : null;
    }

    /**
     * The API key never reaches the log.
     *
     * @return array<string, string>
     */
    private function safeHeaders(Request $request): array
    {
        $headers = [];

        foreach (['content-type', 'user-agent', 'content-length', 'x-forwarded-for'] as $name) {
            if ($request->headers->has($name)) {
                $headers[$name] = (string) $request->headers->get($name);
            }
        }

        return $headers;
    }
}
