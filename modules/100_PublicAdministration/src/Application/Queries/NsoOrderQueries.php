<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Application\Queries;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Modules\PublicAdministration\Domain\Enums\NsoMatchStatus;
use Modules\PublicAdministration\Domain\Enums\NsoOrderStatus;
use Modules\PublicAdministration\Models\IpaOffice;
use Modules\PublicAdministration\Models\NsoOrder;

/**
 * Read side of the NSO orders and of the IPA registry: the paged lists the screens use and the dashboard counters.
 */
final class NsoOrderQueries
{
    /**
     * @param  array<string, mixed>  $filters  status, match_status, cycle, document_kind, q (order id, buyer, CIG, CUP), contact_id
     * @return LengthAwarePaginator<int, NsoOrder>
     */
    public function orders(array $filters, int $perPage = 25): LengthAwarePaginator
    {
        $query = NsoOrder::query()->withCount('lines')->orderByDesc('issue_date')->orderByDesc('created_at');

        foreach (['status', 'match_status', 'cycle', 'document_kind', 'contact_id'] as $column) {
            if (isset($filters[$column]) && $filters[$column] !== '') {
                $query->where($column, (string) $filters[$column]);
            }
        }

        $search = isset($filters['q']) ? trim((string) $filters['q']) : '';

        if ($search !== '') {
            $like = '%'.mb_strtolower($search).'%';
            $query->where(static function ($inner) use ($like): void {
                foreach (['order_id', 'buyer_name', 'cig', 'cup', 'buyer_vat', 'triplet'] as $column) {
                    $inner->orWhereRaw('LOWER('.$column.') LIKE ?', [$like]);
                }
            });
        }

        return $query->paginate($perPage);
    }

    /**
     * @return array{total: int, by_status: array<string, int>, unmatched: int, to_invoice: int}
     */
    public function summary(): array
    {
        $byStatus = [];

        foreach (NsoOrderStatus::cases() as $status) {
            $byStatus[$status->value] = NsoOrder::query()->where('document_kind', 'order')->where('status', $status->value)->count();
        }

        return [
            'total' => array_sum($byStatus),
            'by_status' => $byStatus,
            'unmatched' => NsoOrder::query()->where('document_kind', 'order')->where('match_status', '!=', NsoMatchStatus::Matched->value)->whereNotIn('status', ['cancelled', 'rejected', 'invoiced'])->count(),
            'to_invoice' => NsoOrder::query()->where('document_kind', 'order')->where('status', NsoOrderStatus::Accepted->value)->whereNull('invoice_id')->count(),
        ];
    }

    /**
     * Offices of the registry whose code or name contains the text, for the autocomplete of the customer and invoice forms.
     *
     * @return list<IpaOffice>
     */
    public function searchOffices(string $text, int $limit = 10): array
    {
        $like = '%'.mb_strtolower(trim($text)).'%';

        return IpaOffice::query()
            ->where(static fn ($query) => $query
                ->whereRaw('LOWER(office_code) LIKE ?', [$like])
                ->orWhereRaw('LOWER(office_name) LIKE ?', [$like])
                ->orWhereRaw('LOWER(administration_name) LIKE ?', [$like]))
            ->orderBy('office_code')
            ->limit($limit)
            ->get()
            ->all();
    }
}
