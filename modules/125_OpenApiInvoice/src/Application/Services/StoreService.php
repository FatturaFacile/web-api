<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Application\Services;

use Illuminate\Support\Carbon;
use Modules\OpenApiInvoice\Domain\Exceptions\OpenApiNotFoundException;
use Modules\OpenApiInvoice\Infrastructure\Gateways\HttpOpenApiInvoiceGateway;
use Modules\OpenApiInvoice\Models\OaiCashier;
use Modules\OpenApiInvoice\Models\OaiStoreEvent;
use Throwable;

/**
 * Cashiers (IT-cashiers) and stores (IT-store, IT-store-events) of the e-receipt flow. Store answers are applied to the
 * stores of the Italian company configuration; every store action is kept in the local event journal.
 */
final class StoreService
{
    public function __construct(
        private readonly SettingsService $settings,
        private readonly CompanyConfigurationService $configurations,
    ) {}

    // --- Cashiers ---

    /**
     * @return array{synced: int, removed: int}
     */
    public function syncCashiers(): array
    {
        $rows = $this->settings->gateway()->listCashiers()->records();
        $seen = [];

        foreach ($rows as $row) {
            if (empty($row['id'])) {
                continue;
            }

            $this->storeCashier($row);
            $seen[] = (string) $row['id'];
        }

        $removed = OaiCashier::query()->whereNotIn('remote_id', $seen)->get()->each->delete()->count();

        return ['synced' => count($seen), 'removed' => $removed];
    }

    /**
     * @param  array{email: string, name: string, fiscal_id: string}  $payload
     */
    public function createCashier(array $payload): OaiCashier
    {
        $response = $this->settings->gateway()->createCashier($payload);

        return $this->storeCashier($response->record() + $payload);
    }

    public function refreshCashier(OaiCashier $cashier): OaiCashier
    {
        $response = $this->settings->gateway()->getCashier($cashier->remote_id);

        return $this->storeCashier($response->record() + ['id' => $cashier->remote_id]);
    }

    public function deleteCashier(OaiCashier $cashier): void
    {
        $this->settings->gateway()->deleteCashier($cashier->remote_id);
        $cashier->delete();
    }

    public function findCashier(string $id): OaiCashier
    {
        return OaiCashier::query()->find($id) ?? throw new OpenApiNotFoundException('cashier_not_found');
    }

    // --- Stores ---

    /**
     * DELETE /IT-store/{id}: the store (and its PEM) is discarded.
     *
     * @return array<string, mixed>
     */
    public function discard(string $storeId, ?string $reason): array
    {
        $store = $this->settings->gateway()->discardStore($storeId, array_filter(['reason' => $reason]))->record();
        $this->configurations->applyStore($storeId, $store);

        return $store;
    }

    /**
     * PATCH /IT-store/{id}: (re)activation for the given number of years.
     *
     * @return array<string, mixed>
     */
    public function activate(string $storeId, ?int $years): array
    {
        $store = $this->settings->gateway()->activateStore($storeId, array_filter(['active' => 1, 'years' => $years], static fn (mixed $value): bool => $value !== null))->record();
        $this->configurations->applyStore($storeId, $store);

        return $store;
    }

    /**
     * POST /IT-store/{id}/{action}. The action is journaled with its request and answer.
     *
     * @param  array<string, mixed>  $payload
     */
    public function action(string $storeId, string $action, array $payload, ?string $fiscalId = null): OaiStoreEvent
    {
        $response = $this->settings->gateway()->runStoreAction($storeId, $action, $payload);

        return OaiStoreEvent::query()->create([
            'remote_id' => $response->eventId,
            'fiscal_id' => $fiscalId,
            'store_id' => $storeId,
            'action' => $action,
            'request_data' => $payload,
            'response' => $response->body,
            'occurred_at' => now(),
        ]);
    }

    /**
     * @param  array<string, mixed>  $filters  store_id, fiscal_id
     * @return array{synced: int}
     */
    public function syncEvents(array $filters = []): array
    {
        $gateway = $this->settings->gateway();
        $synced = 0;

        for ($page = 0; $page < max(1, (int) config('openapi_invoice.sync_max_pages', 20)); $page++) {
            $rows = $gateway->listStoreEvents($filters + ['skip' => $page * 100, 'limit' => 100])->records();

            foreach ($rows as $row) {
                $this->storeEvent($row);
                $synced++;
            }

            if (count($rows) < 100) {
                break;
            }
        }

        return ['synced' => $synced];
    }

    public function refreshEvent(OaiStoreEvent $event): OaiStoreEvent
    {
        if ($event->remote_id === null) {
            return $event;
        }

        return $this->storeEvent($this->settings->gateway()->getStoreEvent($event->remote_id)->record());
    }

    public function findEvent(string $id): OaiStoreEvent
    {
        return OaiStoreEvent::query()->find($id) ?? throw new OpenApiNotFoundException('store_event_not_found');
    }

    /**
     * @return list<string>
     */
    public function actions(): array
    {
        return HttpOpenApiInvoiceGateway::STORE_ACTIONS;
    }

    /**
     * @param  array<string, mixed>  $row
     */
    private function storeCashier(array $row): OaiCashier
    {
        $remoteId = (string) ($row['id'] ?? '');
        $cashier = OaiCashier::query()->where('remote_id', $remoteId)->first() ?? new OaiCashier;

        $cashier->fill([
            'remote_id' => $remoteId,
            'fiscal_id' => $row['fiscal_id'] ?? $cashier->fiscal_id,
            'name' => (string) ($row['name'] ?? $cashier->name ?? ''),
            'email' => (string) ($row['email'] ?? $cashier->email ?? ''),
            'status' => $row['status'] ?? $cashier->status,
        ])->save();

        return $cashier->refresh();
    }

    /**
     * @param  array<string, mixed>  $row
     */
    private function storeEvent(array $row): OaiStoreEvent
    {
        $remoteId = isset($row['id']) ? (string) $row['id'] : null;
        $event = $remoteId === null ? null : OaiStoreEvent::query()->where('remote_id', $remoteId)->first();
        $event ??= new OaiStoreEvent;

        $event->fill([
            'remote_id' => $remoteId,
            'fiscal_id' => $row['fiscal_id'] ?? $event->fiscal_id,
            'store_id' => (string) ($row['store_id'] ?? $event->store_id ?? ''),
            'pem_serial' => $row['pem_serial'] ?? $event->pem_serial,
            'action' => (string) ($row['action'] ?? $event->action ?? ''),
            'request_data' => is_array($row['request_data'] ?? null) ? $row['request_data'] : $event->request_data,
            'response' => is_array($row['response'] ?? null) ? $row['response'] : $event->response,
            'occurred_at' => $this->moment($row['created_at'] ?? null) ?? $event->occurred_at ?? now(),
        ])->save();

        return $event->refresh();
    }

    private function moment(mixed $value): ?Carbon
    {
        try {
            return is_string($value) && $value !== '' ? Carbon::parse($value) : null;
        } catch (Throwable) {
            return null;
        }
    }
}
