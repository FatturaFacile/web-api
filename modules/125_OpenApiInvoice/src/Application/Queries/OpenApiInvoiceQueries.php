<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Application\Queries;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Support\Facades\DB;
use Modules\OpenApiInvoice\Domain\Enums\InvoiceState;
use Modules\OpenApiInvoice\Domain\Enums\WebhookStatus;
use Modules\OpenApiInvoice\Models\OaiApiLog;
use Modules\OpenApiInvoice\Models\OaiCashier;
use Modules\OpenApiInvoice\Models\OaiCompanyConfiguration;
use Modules\OpenApiInvoice\Models\OaiEreport;
use Modules\OpenApiInvoice\Models\OaiInvoice;
use Modules\OpenApiInvoice\Models\OaiReceipt;
use Modules\OpenApiInvoice\Models\OaiStoreEvent;
use Modules\OpenApiInvoice\Models\OaiWebhookEvent;

/**
 * Read side of the module: filtered, paged lists of the local mirror and the dashboard counters. Everything is scoped to the
 * active company by the tenant scope of the models. Text filters use LOWER() so they behave the same on SQLite and PostgreSQL.
 */
final class OpenApiInvoiceQueries
{
    /**
     * @param  array<string, mixed>  $filters  country, direction, state, document_number, fiscal_id, issue_from, issue_to, search
     * @return LengthAwarePaginator<int, OaiInvoice>
     */
    public function invoices(array $filters, int $perPage): LengthAwarePaginator
    {
        return OaiInvoice::query()
            ->when($filters['country'] ?? null, fn (Builder $query, string $value) => $query->where('country', $value))
            ->when($filters['direction'] ?? null, fn (Builder $query, string $value) => $query->where('direction', $value))
            ->when($filters['state'] ?? null, fn (Builder $query, string $value) => $query->whereIn('state', explode(',', $value)))
            ->when($filters['fiscal_id'] ?? null, fn (Builder $query, string $value) => $query->where('fiscal_id', $value))
            ->when($filters['document_number'] ?? null, fn (Builder $query, string $value) => $query->whereRaw('LOWER(document_number) LIKE ?', ['%'.mb_strtolower($value).'%']))
            ->when($filters['issue_from'] ?? null, fn (Builder $query, string $value) => $query->whereDate('issue_date', '>=', $value))
            ->when($filters['issue_to'] ?? null, fn (Builder $query, string $value) => $query->whereDate('issue_date', '<=', $value))
            ->orderByDesc('created_at')
            ->paginate($perPage);
    }

    /**
     * @param  array<string, mixed>  $filters  kind, type, status, document_number, fiscal_id, store_id
     * @return LengthAwarePaginator<int, OaiReceipt>
     */
    public function receipts(array $filters, int $perPage): LengthAwarePaginator
    {
        return OaiReceipt::query()
            ->when($filters['kind'] ?? null, fn (Builder $query, string $value) => $query->where('kind', $value))
            ->when($filters['type'] ?? null, fn (Builder $query, string $value) => $query->whereIn('type', explode(',', $value)))
            ->when($filters['status'] ?? null, fn (Builder $query, string $value) => $query->whereIn('status', explode(',', $value)))
            ->when($filters['fiscal_id'] ?? null, fn (Builder $query, string $value) => $query->where('fiscal_id', $value))
            ->when($filters['store_id'] ?? null, fn (Builder $query, string $value) => $query->where('store_id', $value))
            ->when($filters['document_number'] ?? null, fn (Builder $query, string $value) => $query->whereRaw('LOWER(document_number) LIKE ?', ['%'.mb_strtolower($value).'%']))
            ->orderByDesc('document_date')
            ->orderByDesc('created_at')
            ->paginate($perPage);
    }

    /**
     * @param  array<string, mixed>  $filters  country
     * @return LengthAwarePaginator<int, OaiCompanyConfiguration>
     */
    public function configurations(array $filters, int $perPage): LengthAwarePaginator
    {
        return OaiCompanyConfiguration::query()
            ->when($filters['country'] ?? null, fn (Builder $query, string $value) => $query->where('country', $value))
            ->orderBy('country')
            ->orderBy('name')
            ->paginate($perPage);
    }

    /**
     * @return LengthAwarePaginator<int, OaiCashier>
     */
    public function cashiers(int $perPage): LengthAwarePaginator
    {
        return OaiCashier::query()->orderBy('name')->paginate($perPage);
    }

    /**
     * @param  array<string, mixed>  $filters  store_id, fiscal_id, action
     * @return LengthAwarePaginator<int, OaiStoreEvent>
     */
    public function storeEvents(array $filters, int $perPage): LengthAwarePaginator
    {
        return OaiStoreEvent::query()
            ->when($filters['store_id'] ?? null, fn (Builder $query, string $value) => $query->where('store_id', $value))
            ->when($filters['fiscal_id'] ?? null, fn (Builder $query, string $value) => $query->where('fiscal_id', $value))
            ->when($filters['action'] ?? null, fn (Builder $query, string $value) => $query->where('action', $value))
            ->orderByDesc('occurred_at')
            ->paginate($perPage);
    }

    /**
     * @param  array<string, mixed>  $filters  kind, state, fiscal_id
     * @return LengthAwarePaginator<int, OaiEreport>
     */
    public function ereports(array $filters, int $perPage): LengthAwarePaginator
    {
        return OaiEreport::query()
            ->when($filters['kind'] ?? null, fn (Builder $query, string $value) => $query->where('kind', $value))
            ->when($filters['state'] ?? null, fn (Builder $query, string $value) => $query->where('state', $value))
            ->when($filters['fiscal_id'] ?? null, fn (Builder $query, string $value) => $query->where('fiscal_id', $value))
            ->orderByDesc('created_at')
            ->paginate($perPage);
    }

    /**
     * @param  array<string, mixed>  $filters  success, method, path
     * @return LengthAwarePaginator<int, OaiApiLog>
     */
    public function apiLogs(array $filters, int $perPage): LengthAwarePaginator
    {
        return OaiApiLog::query()
            ->when(isset($filters['success']) && $filters['success'] !== '', fn (Builder $query) => $query->where('success', filter_var($filters['success'], FILTER_VALIDATE_BOOLEAN)))
            ->when($filters['method'] ?? null, fn (Builder $query, string $value) => $query->where('method', strtoupper($value)))
            ->when($filters['path'] ?? null, fn (Builder $query, string $value) => $query->whereRaw('LOWER(path) LIKE ?', ['%'.mb_strtolower($value).'%']))
            ->orderByDesc('created_at')
            ->paginate($perPage);
    }

    /**
     * @param  array<string, mixed>  $filters  status, event
     * @return LengthAwarePaginator<int, OaiWebhookEvent>
     */
    public function webhookEvents(array $filters, int $perPage): LengthAwarePaginator
    {
        return OaiWebhookEvent::query()
            ->when($filters['status'] ?? null, fn (Builder $query, string $value) => $query->where('status', $value))
            ->when($filters['event'] ?? null, fn (Builder $query, string $value) => $query->where('event', $value))
            ->orderByDesc('received_at')
            ->paginate($perPage);
    }

    /**
     * @return array<string, mixed>
     */
    public function dashboard(): array
    {
        $byState = OaiInvoice::query()->select('state', DB::raw('COUNT(*) as total'))->groupBy('state')->pluck('total', 'state')->map(fn (mixed $total): int => (int) $total)->all();
        $byCountry = OaiInvoice::query()->select('country', DB::raw('COUNT(*) as total'))->groupBy('country')->pluck('total', 'country')->map(fn (mixed $total): int => (int) $total)->all();
        $receiptsByStatus = OaiReceipt::query()->select('status', DB::raw('COUNT(*) as total'))->groupBy('status')->pluck('total', 'status')->map(fn (mixed $total): int => (int) $total)->all();

        return [
            'invoices_by_state' => $byState,
            'invoices_by_country' => $byCountry,
            'invoices_failed' => ($byState[InvoiceState::Failed->value] ?? 0) + ($byState[InvoiceState::Error->value] ?? 0),
            'invoices_in_flight' => ($byState[InvoiceState::Queued->value] ?? 0) + ($byState[InvoiceState::New->value] ?? 0) + ($byState[InvoiceState::Sent->value] ?? 0),
            'receipts_by_status' => $receiptsByStatus,
            'configurations' => OaiCompanyConfiguration::query()->count(),
            'cashiers' => OaiCashier::query()->count(),
            'webhooks_failed' => OaiWebhookEvent::query()->where('status', WebhookStatus::Failed->value)->count(),
            'webhooks_received' => OaiWebhookEvent::query()->count(),
            'api_calls_failed_24h' => OaiApiLog::query()->where('success', false)->where('created_at', '>=', now()->subDay())->count(),
            'api_calls_24h' => OaiApiLog::query()->where('created_at', '>=', now()->subDay())->count(),
        ];
    }
}
