<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Application\Queries;

use App\Models\Contact;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Modules\ReturnableTransportItems\Models\RtiCustodyBalance;

/**
 * Custody balances (current account per counterparty and container type) with the name of the counterparty.
 */
final class BalanceQuery
{
    /**
     * @param  array<string, mixed>  $filters
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        $page = RtiCustodyBalance::query()
            ->with('type')
            ->when($filters['counterparty_type'] ?? null, fn ($query, $value) => $query->where('counterparty_type', $value))
            ->when($filters['counterparty_id'] ?? null, fn ($query, $value) => $query->where('counterparty_id', $value))
            ->when($filters['rti_container_type_id'] ?? null, fn ($query, $value) => $query->where('rti_container_type_id', $value))
            ->when($filters['overdue_only'] ?? null, fn ($query) => $query->where('overdue_quantity', '>', 0))
            ->when(! ($filters['include_empty'] ?? false), fn ($query) => $query->where(fn ($inner) => $inner->where('quantity_in_custody', '>', 0)->orWhere('accrued_unbilled_demurrage', '>', 0)))
            ->orderByDesc('overdue_quantity')
            ->orderByDesc('quantity_in_custody')
            ->paginate($perPage);

        $names = Contact::query()->whereIn('id', collect($page->items())->pluck('counterparty_id')->unique()->all())->get()
            ->mapWithKeys(static fn (Contact $contact): array => [(string) $contact->getKey() => (string) ($contact->company_name ?: trim((string) $contact->first_name.' '.(string) $contact->last_name))]);

        foreach ($page->items() as $balance) {
            $balance->setAttribute('counterparty_name', $names[$balance->counterparty_id] ?? '');
        }

        return $page;
    }
}
