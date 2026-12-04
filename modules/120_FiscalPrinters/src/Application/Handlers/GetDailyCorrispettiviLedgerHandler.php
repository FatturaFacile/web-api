<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Application\Handlers;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Modules\FiscalPrinters\Application\Queries\GetDailyCorrispettiviLedgerQuery;
use Modules\FiscalPrinters\Domain\Enums\ClosureTransmissionStatus;
use Modules\FiscalPrinters\Models\DailyCorrispettiviClosure;

/**
 * The paginated ledger of the daily closures with the figures of the whole filtered selection (not of the page): cash, electronic, total, VAT and the
 * closures the Agenzia delle Entrate has not accepted yet.
 */
final readonly class GetDailyCorrispettiviLedgerHandler
{
    /**
     * @return array{page: LengthAwarePaginator<int, DailyCorrispettiviClosure>, kpis: array<string, string|int>}
     */
    public function handle(GetDailyCorrispettiviLedgerQuery $query): array
    {
        $page = $this->filtered($query)->with('device:id,name,country_code,driver_protocol')
            ->orderByDesc('closure_date')->orderByDesc('z_report_number')
            ->paginate($query->perPage);

        return ['page' => $page, 'kpis' => $this->kpis($query)];
    }

    /**
     * Raw, unpaged rows of the selection, for the XML export.
     */
    public function find(string $id): DailyCorrispettiviClosure
    {
        return DailyCorrispettiviClosure::query()->with('device:id,name,country_code,driver_protocol')->findOrFail($id);
    }

    /**
     * @return Builder<DailyCorrispettiviClosure>
     */
    private function filtered(GetDailyCorrispettiviLedgerQuery $query): Builder
    {
        return DailyCorrispettiviClosure::query()
            ->when($query->from, static fn (Builder $builder, string $from) => $builder->whereDate('closure_date', '>=', $from))
            ->when($query->to, static fn (Builder $builder, string $to) => $builder->whereDate('closure_date', '<=', $to))
            ->when($query->fiscalDeviceId, static fn (Builder $builder, string $device) => $builder->where('fiscal_device_id', $device))
            ->when($query->transmissionStatus, static fn (Builder $builder, string $status) => $builder->where('transmission_status', $status));
    }

    /**
     * @return array<string, string|int>
     */
    private function kpis(GetDailyCorrispettiviLedgerQuery $query): array
    {
        $rows = $this->filtered($query)->get(['total_cash', 'total_electronic_payment', 'total_amount', 'total_vat_breakdown_json', 'transmission_status']);
        $vat = '0.00';

        foreach ($rows as $row) {
            foreach ($row->total_vat_breakdown_json ?? [] as $bucket) {
                $vat = bcadd($vat, (string) $bucket['vat'], 2);
            }
        }

        $sum = static fn (string $field): string => $rows->reduce(static fn (string $total, DailyCorrispettiviClosure $row): string => bcadd($total, (string) $row->getAttribute($field), 2), '0.00');

        return [
            'total_cash' => $sum('total_cash'),
            'total_electronic' => $sum('total_electronic_payment'),
            'total_amount' => $sum('total_amount'),
            'total_vat' => $vat,
            'pending_transmissions' => $rows->filter(static fn (DailyCorrispettiviClosure $row): bool => in_array($row->transmission_status, [ClosureTransmissionStatus::Pending, ClosureTransmissionStatus::Rejected], true))->count(),
        ];
    }
}
