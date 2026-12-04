<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Application\Services;

use Modules\OpenApiInvoice\Domain\Exceptions\OpenApiNotFoundException;
use Modules\OpenApiInvoice\Domain\Support\PayloadRedactor;
use Modules\OpenApiInvoice\Models\OaiEreport;

/**
 * French e-reporting (FR-ereporting: transaction and payment reports) and payment notifications (FR-payment-notifications).
 */
final class EReportingService
{
    public function __construct(private readonly SettingsService $settings) {}

    /**
     * @param  array<string, mixed>  $payload
     */
    public function create(array $payload): OaiEreport
    {
        $response = $this->settings->gateway()->createEReport($payload);

        return $this->store($response->record() + ['fiscal_id' => $payload['fiscal_id'] ?? null, 'type_code' => $payload['type_code'] ?? null, 'document_id' => $payload['document_id'] ?? null], 'report', $payload);
    }

    public function refresh(OaiEreport $report): OaiEreport
    {
        $response = $this->settings->gateway()->getEReport((string) $report->remote_id);

        return $this->store($response->record() + ['id' => $report->remote_id], $report->kind, null, $report);
    }

    /**
     * @param  array<string, mixed>  $filters  fiscal_id, state, type, kind
     * @return array{synced: int}
     */
    public function sync(array $filters = []): array
    {
        $gateway = $this->settings->gateway();
        $synced = 0;

        for ($page = 0; $page < max(1, (int) config('openapi_invoice.sync_max_pages', 20)); $page++) {
            $rows = $gateway->listEReports($filters + ['skip' => $page * 100, 'limit' => 100])->records();

            foreach ($rows as $row) {
                $this->store($row, (string) ($row['kind'] ?? $filters['kind'] ?? 'report'));
                $synced++;
            }

            if (count($rows) < 100) {
                break;
            }
        }

        return ['synced' => $synced];
    }

    /**
     * POST /FR-payment-notifications: tells the platform an invoice was paid (by invoice id or document number).
     *
     * @param  array{invoice_id?: string, document_number?: string}  $payload
     */
    public function notifyPayment(array $payload): OaiEreport
    {
        $response = $this->settings->gateway()->createPaymentNotification($payload);

        return $this->store($response->record() + ['document_id' => $payload['document_number'] ?? $payload['invoice_id'] ?? null], 'payment_notification', $payload);
    }

    public function find(string $id): OaiEreport
    {
        return OaiEreport::query()->find($id) ?? throw new OpenApiNotFoundException('ereport_not_found');
    }

    /**
     * @param  array<string, mixed>  $row
     * @param  array<string, mixed>|null  $request
     */
    private function store(array $row, string $kind, ?array $request = null, ?OaiEreport $existing = null): OaiEreport
    {
        $remoteId = isset($row['id']) ? (string) $row['id'] : null;
        $report = $existing ?? ($remoteId === null ? null : OaiEreport::query()->where('kind', $kind)->where('remote_id', $remoteId)->first()) ?? new OaiEreport;

        $report->fill([
            'kind' => $kind,
            'remote_id' => $remoteId ?? $report->remote_id,
            'fiscal_id' => $row['fiscal_id'] ?? $report->fiscal_id,
            'type_code' => $row['type_code'] ?? $report->type_code,
            'document_id' => $row['document_id'] ?? $report->document_id,
            'state' => isset($row['state']) ? (string) $row['state'] : ($row['status'] ?? $report->state),
            'request_payload' => $request === null ? $report->request_payload : PayloadRedactor::redact($request),
            'payload' => $row !== [] ? $row : $report->payload,
            'error_code' => isset($row['error_code']) ? (string) $row['error_code'] : null,
            'error_message' => isset($row['error_message']) ? (string) $row['error_message'] : null,
        ])->forceFill(['last_synced_at' => now()])->save();

        return $report->refresh();
    }
}
