<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Application\Services;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\DB;
use Modules\OpenApiInvoice\Application\Dto\InvoiceRecord;
use Modules\OpenApiInvoice\Application\Dto\ReceiptRecord;
use Modules\OpenApiInvoice\Domain\Enums\OpenApiCountry;
use Modules\OpenApiInvoice\Domain\Enums\ReceiptKind;
use Modules\OpenApiInvoice\Domain\Enums\WebhookStatus;
use Modules\OpenApiInvoice\Domain\Exceptions\OpenApiInvoiceException;
use Modules\OpenApiInvoice\Domain\Exceptions\OpenApiNotFoundException;
use Modules\OpenApiInvoice\Domain\Support\PayloadRedactor;
use Modules\OpenApiInvoice\Infrastructure\Jobs\ProcessWebhookEventJob;
use Modules\OpenApiInvoice\Infrastructure\Webhook\WebhookPayloadParser;
use Modules\OpenApiInvoice\Models\OaiCompanyConfiguration;
use Modules\OpenApiInvoice\Models\OaiSetting;
use Modules\OpenApiInvoice\Models\OaiWebhookEvent;
use Throwable;

/**
 * Inbound callbacks of OpenAPI.com. The secret bound in the callback headers authenticates the call; every distinct delivery is
 * stored once (idempotent inbox) and applied by a queued job, so the endpoint answers fast and a replay has no second effect.
 */
final class WebhookService
{
    public function __construct(
        private readonly WebhookPayloadParser $parser,
        private readonly InvoiceService $invoices,
        private readonly ReceiptService $receipts,
        private readonly TenantContext $tenants,
    ) {}

    /**
     * @param  array<array-key, mixed>  $body
     * @return array{event_id: string, event: string, duplicate: bool}
     *
     * @throws OpenApiInvoiceException unknown_webhook (404), invalid_signature (401)
     */
    public function receive(string $slug, Request $request, array $body): array
    {
        $setting = OaiSetting::withoutGlobalScopes()->where('webhook_slug', $slug)->whereNull('deleted_at')->first();

        if ($setting === null || ! $setting->is_enabled) {
            // The same answer for an unknown slug and a disabled company: the endpoint reveals nothing.
            throw new OpenApiInvoiceException('unknown_webhook', 'Unknown webhook endpoint.', 404);
        }

        $this->authenticate($setting, $request);

        $parsed = $this->parser->parse($body, $request->header('X-Event') ?: $request->header('X-OpenApi-Event'));
        $tenant = Tenant::query()->findOrFail($setting->tenant_id);

        return $this->tenants->runWithTenant($tenant, function () use ($parsed, $body, $tenant): array {
            $key = $this->parser->fingerprint($parsed['event'], $body);
            $existing = OaiWebhookEvent::query()->where('dedup_key', $key)->first();

            if ($existing !== null) {
                return ['event_id' => $existing->id, 'event' => $existing->event, 'duplicate' => true];
            }

            $event = OaiWebhookEvent::query()->create([
                'dedup_key' => $key,
                'event' => $parsed['event'],
                'resource' => $parsed['resource'],
                'remote_id' => $parsed['remote_id'],
                'status' => WebhookStatus::Received->value,
                'payload' => PayloadRedactor::redact($body),
                'received_at' => now(),
            ]);

            ProcessWebhookEventJob::dispatch($event->id, (string) $tenant->id)->afterCommit();

            return ['event_id' => $event->id, 'event' => $parsed['event'], 'duplicate' => false];
        });
    }

    /**
     * Applies one stored callback. A failure is kept on the event and rethrown so the job retries; a replay is refused
     * once it is processed.
     */
    public function process(OaiWebhookEvent $event): OaiWebhookEvent
    {
        if (in_array($event->status, [WebhookStatus::Processed, WebhookStatus::Ignored], true)) {
            return $event;
        }

        $event->forceFill(['attempts' => $event->attempts + 1])->save();
        $parsed = $this->parser->parse((array) $event->payload, $event->event);

        try {
            $outcome = DB::transaction(fn (): WebhookStatus => $this->apply($parsed, $event));
        } catch (Throwable $e) {
            $event->forceFill(['status' => WebhookStatus::Failed->value, 'error_message' => $e->getMessage()])->save();

            throw $e;
        }

        $event->forceFill(['status' => $outcome->value, 'processed_at' => now(), 'error_message' => null])->save();

        return $event->refresh();
    }

    /**
     * Puts a failed (or stuck) callback back through processing by hand.
     */
    public function reprocess(OaiWebhookEvent $event): OaiWebhookEvent
    {
        $event->forceFill(['status' => WebhookStatus::Received->value, 'error_message' => null])->save();

        return $this->process($event);
    }

    public function find(string $id): OaiWebhookEvent
    {
        return OaiWebhookEvent::query()->find($id) ?? throw new OpenApiNotFoundException('webhook_event_not_found');
    }

    /**
     * @param  array{event: string, resource: string, remote_id: string|null, data: array<string, mixed>, country: string|null}  $parsed
     */
    private function apply(array $parsed, OaiWebhookEvent $event): WebhookStatus
    {
        $data = (array) $parsed['data'];

        return match ($parsed['resource']) {
            'invoice' => $this->applyInvoice($parsed, $data),
            'receipt' => $this->applyReceipt($parsed, $data),
            'configuration' => $this->applyConfiguration($data),
            default => WebhookStatus::Ignored,
        };
    }

    /**
     * @param  array{event: string, resource: string, remote_id: string|null, data: array<string, mixed>, country: string|null}  $parsed
     * @param  array<string, mixed>  $data
     */
    private function applyInvoice(array $parsed, array $data): WebhookStatus
    {
        if ($parsed['remote_id'] === null) {
            return WebhookStatus::Ignored;
        }

        $country = OpenApiCountry::tryFrom((string) $parsed['country']) ?? OpenApiCountry::Italy;
        $record = InvoiceRecord::fromApi($data + ['direction' => $parsed['event'] === 'supplier-invoice' ? 'incoming' : 'outgoing'], $country);
        $this->invoices->upsert($record, 'webhook', $data);

        return WebhookStatus::Processed;
    }

    /**
     * @param  array{event: string, resource: string, remote_id: string|null, data: array<string, mixed>, country: string|null}  $parsed
     * @param  array<string, mixed>  $data
     */
    private function applyReceipt(array $parsed, array $data): WebhookStatus
    {
        if ($parsed['remote_id'] === null) {
            return WebhookStatus::Ignored;
        }

        $kind = isset($data['cr_id']) || isset($data['store_id']) || isset($data['is_voidable']) ? ReceiptKind::EReceipt : ReceiptKind::Receipt;

        // The receipt-error / receipt-retry callbacks carry the state the document is in even when the body names no status.
        if (empty($data['status'])) {
            $data['status'] = match ($parsed['event']) {
                'receipt-error' => 'failed',
                'receipt-retry' => 'retry',
                default => null,
            };
        }

        $this->receipts->upsert(ReceiptRecord::fromApi(array_filter($data, static fn (mixed $value): bool => $value !== null), $kind));

        return WebhookStatus::Processed;
    }

    /**
     * The French formal agreement (Annuaire mandate) progressed: the status is kept on the configuration.
     *
     * @param  array<string, mixed>  $data
     */
    private function applyConfiguration(array $data): WebhookStatus
    {
        $fiscalId = isset($data['fiscal_id']) ? (string) $data['fiscal_id'] : null;
        $configuration = $fiscalId === null ? null : OaiCompanyConfiguration::query()->where('country', OpenApiCountry::France->value)->where('fiscal_id', $fiscalId)->first();

        if ($configuration === null) {
            return WebhookStatus::Ignored;
        }

        $annuaire = (array) ($configuration->annuaire ?? []);
        $annuaire['formal_agreement'] = array_merge((array) ($annuaire['formal_agreement'] ?? []), (array) ($data['formal_agreement'] ?? $data['annuaire']['formal_agreement'] ?? array_diff_key($data, ['fiscal_id' => 1])));
        $configuration->forceFill(['annuaire' => $annuaire, 'last_synced_at' => now()])->save();

        return WebhookStatus::Processed;
    }

    private function authenticate(OaiSetting $setting, Request $request): void
    {
        $expected = (string) $setting->webhook_secret;
        $given = (string) ($request->header(CallbackBindingBuilder::SECRET_HEADER) ?? '');

        if ($given === '' && str_starts_with((string) $request->header('Authorization'), 'Bearer ')) {
            $given = substr((string) $request->header('Authorization'), 7);
        }

        if ($expected === '' || $given === '' || ! hash_equals($expected, $given)) {
            throw new OpenApiInvoiceException('invalid_signature', 'The webhook secret is not valid.', 401);
        }
    }
}
