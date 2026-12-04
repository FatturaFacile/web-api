<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Application\Queries;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Modules\ArubaEInvoicing\Models\ArubaNotification;
use Modules\ArubaEInvoicing\Models\ArubaTransmission;

/**
 * Read side of the Aruba ledger: filtered lists and the counters of the dashboard. Everything is scoped to the active company by the models.
 */
final class ArubaTransmissionQueries
{
    /**
     * @param  'out'|'in'  $direction
     * @param  array<string, mixed>  $filters  status, search, from, to, imported
     * @return LengthAwarePaginator<int, ArubaTransmission>
     */
    public function list(string $direction, array $filters, int $perPage): LengthAwarePaginator
    {
        /** @var Builder<ArubaTransmission> $query */
        $query = ArubaTransmission::query()->where('direction', $direction);

        if (! empty($filters['status'])) {
            $query->where('status', (string) $filters['status']);
        }

        if (! empty($filters['from'])) {
            $query->whereDate('invoice_date', '>=', (string) $filters['from']);
        }

        if (! empty($filters['to'])) {
            $query->whereDate('invoice_date', '<=', (string) $filters['to']);
        }

        if (array_key_exists('imported', $filters)) {
            filter_var($filters['imported'], FILTER_VALIDATE_BOOLEAN) ? $query->whereNotNull('imported_at') : $query->whereNull('imported_at');
        }

        if (! empty($filters['search'])) {
            $like = '%'.mb_strtolower((string) $filters['search']).'%';

            $query->where(function (Builder $where) use ($like): void {
                foreach (['filename', 'invoice_number', 'sender_description', 'receiver_description', 'sender_vat_code', 'receiver_vat_code'] as $column) {
                    $where->orWhereRaw("LOWER({$column}) LIKE ?", [$like]);
                }
            });
        }

        return $query->orderByDesc('aruba_created_at')->orderByDesc('created_at')->paginate($perPage);
    }

    /**
     * @return array<string, int>
     */
    public function summary(): array
    {
        $count = static fn (string $direction, array $statuses = []): int => ArubaTransmission::query()
            ->where('direction', $direction)
            ->when($statuses !== [], fn (Builder $q) => $q->whereIn('status', $statuses))
            ->count();

        return [
            'out_total' => $count('out'),
            'out_pending' => $count('out', ['processing', 'sent', 'not_delivered', 'delivered']),
            'out_failed' => $count('out', ['processing_error', 'rejected', 'refused']),
            'in_total' => $count('in'),
            'in_to_import' => ArubaTransmission::query()->where('direction', 'in')->whereNull('imported_at')->count(),
        ];
    }

    /**
     * @param  array<string, mixed>  $filters  direction, type, search
     * @return LengthAwarePaginator<int, ArubaNotification>
     */
    public function notifications(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = ArubaNotification::query();

        if (! empty($filters['direction'])) {
            $query->where('direction', (string) $filters['direction']);
        }

        if (! empty($filters['type'])) {
            $query->where('notify_type', (string) $filters['type']);
        }

        if (! empty($filters['search'])) {
            $like = '%'.mb_strtolower((string) $filters['search']).'%';
            $query->where(fn (Builder $q) => $q->whereRaw('LOWER(filename) LIKE ?', [$like])->orWhereRaw('LOWER(invoice_filename) LIKE ?', [$like]));
        }

        return $query->orderByDesc('notified_at')->paginate($perPage);
    }
}
