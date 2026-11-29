<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Application\Actions;

use App\Models\Product;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Storage;
use Modules\PoolWellness\Application\Commands\CompleteServiceVisitCommand;
use Modules\PoolWellness\Application\Commands\EvaluateWaterChemistryCommand;
use Modules\PoolWellness\Application\Contracts\VanStockGateway;
use Modules\PoolWellness\Application\Services\ChemistryLogRecorder;
use Modules\PoolWellness\Application\Services\PhotoStore;
use Modules\PoolWellness\Domain\Enums\BillingStatus;
use Modules\PoolWellness\Domain\Enums\ChecklistStep;
use Modules\PoolWellness\Domain\Enums\InvoiceChannel;
use Modules\PoolWellness\Domain\Enums\ReadingSource;
use Modules\PoolWellness\Domain\Enums\RegisterEntryType;
use Modules\PoolWellness\Domain\Enums\VisitStatus;
use Modules\PoolWellness\Domain\Exceptions\PoolWellnessException;
use Modules\PoolWellness\Events\PoolServiceVisitCompleted;
use Modules\PoolWellness\Models\RegisterEntry;
use Modules\PoolWellness\Models\SeasonalContract;
use Modules\PoolWellness\Models\ServiceVisit;
use Modules\PoolWellness\Models\ServiceVisitConsumable;
use Throwable;

/**
 * Completes a service visit: stores the water chemistry log (with its Langelier index and normative evaluation), the checklist and the photos,
 * deducts the chemicals and spare parts from the stock of the technician's van warehouse, stages the consumables outside the contract as billable
 * lines for the periodic invoice (FatturaPA for Italian customers, Swiss QR-Bill for Swiss ones) and enters the backwash and the fresh water make-up
 * in the self-control register. One transaction; the photos are written before it and removed again when it fails.
 *
 * Stock units: the product of a chemical is stocked in kg, l or pieces; a consumable entered in G or ML is converted (1000 G = 1 kg, 1000 ML = 1 l).
 */
final class CompletePoolServiceVisitAndDeductChemicalsAction
{
    private const array UNIT_TO_STOCK = ['G' => 0.001, 'ML' => 0.001, 'KG' => 1.0, 'L' => 1.0, 'PCS' => 1.0];

    public function __construct(
        private readonly TenantContext $tenantContext,
        private readonly EvaluatePoolWaterChemistryAndCalculateDosingAction $evaluation,
        private readonly ChemistryLogRecorder $logs,
        private readonly PhotoStore $photos,
        private readonly VanStockGateway $van,
    ) {}

    /**
     * @return array{visit: ServiceVisit, billable_lines: list<array<string, mixed>>, stock_movements: int}
     *
     * @throws PoolWellnessException visit_not_found, visit_not_open, van_warehouse_required, invalid_photo, volume_required
     */
    public function execute(CompleteServiceVisitCommand $command): array
    {
        $visit = ServiceVisit::query()->with(['installation', 'contract'])->find($command->visitId) ?? throw PoolWellnessException::because('visit_not_found', [], 404);

        if ($visit->status !== VisitStatus::PLANNED) {
            throw PoolWellnessException::because('visit_not_open');
        }

        $warehouseId = $command->vanWarehouseId ?? $visit->van_warehouse_id;
        $deducts = array_filter($command->consumables, static fn (array $line): bool => (bool) ($line['from_van_stock'] ?? false) && ! empty($line['product_id']));

        if ($deducts !== [] && $warehouseId === null) {
            throw PoolWellnessException::because('van_warehouse_required');
        }

        $evaluation = $command->readings === null || $command->readings === []
            ? null
            : $this->evaluation->execute(new EvaluateWaterChemistryCommand((string) $visit->installation_id, null, null, null, $command->readings));
        $stored = $command->photos === [] ? [] : $this->photos->store((string) $visit->id, $command->photos);

        try {
            $result = DB::transaction(fn (): array => $this->complete($command, (string) $visit->id, $evaluation, $stored, $warehouseId));
        } catch (Throwable $exception) {
            $disk = Storage::disk((string) config('pool_wellness.visit.photo_disk'));

            foreach ($stored as $photo) {
                $disk->delete($photo['path']);
            }

            throw $exception;
        }

        event(new PoolServiceVisitCompleted((string) $visit->id, (string) $visit->installation_id, $result['stock_movements'], count($result['billable_lines'])));

        return $result;
    }

    /**
     * @param  array<string, mixed>|null  $evaluation
     * @param  list<array{kind: string, path: string, captured_at: string}>  $photos
     * @return array{visit: ServiceVisit, billable_lines: list<array<string, mixed>>, stock_movements: int}
     */
    private function complete(CompleteServiceVisitCommand $command, string $visitId, ?array $evaluation, array $photos, ?string $warehouseId): array
    {
        $visit = ServiceVisit::query()->with(['installation', 'contract'])->whereKey($visitId)->lockForUpdate()->first() ?? throw PoolWellnessException::because('visit_not_found', [], 404);

        if ($visit->status !== VisitStatus::PLANNED) {
            throw PoolWellnessException::because('visit_not_open');
        }

        $tenantId = (string) $this->tenantContext->getTenantId();
        $completedAt = $command->completedAt === null ? now() : Carbon::parse($command->completedAt);
        $checklist = $this->checklist($visit, $command->checklist);
        $done = array_column(array_filter($checklist, static fn (array $item): bool => $item['done']), 'code');
        $backwash = $command->backwashPerformed ?? in_array(ChecklistStep::FILTER_BACKWASH->value, $done, true);
        $makeup = $command->waterMakeupM3 !== null && $command->waterMakeupM3 > 0 ? $command->waterMakeupM3 : null;

        if ($evaluation !== null) {
            $this->logs->record((string) $visit->installation_id, $evaluation, ReadingSource::MANUAL, $completedAt, $visitId, null, null, $command->userId);
        }

        $movements = 0;
        $billable = [];

        foreach ($command->consumables as $line) {
            [$consumable, $booked] = $this->consumable($visit, $line, $tenantId, $warehouseId);
            $movements += $booked ? 1 : 0;

            if ($consumable->billing_status === BillingStatus::PENDING_INVOICE) {
                $billable[] = [
                    'description' => $consumable->description,
                    'quantity' => (float) $consumable->quantity,
                    'unit' => $consumable->unit,
                    'unit_price' => (float) $consumable->unit_price,
                    'total_net' => (float) $consumable->total_net,
                    'vat_rate' => (float) $consumable->vat_rate,
                    'invoice_channel' => $consumable->invoice_channel?->value,
                ];
            }
        }

        if ($backwash) {
            $this->entry($tenantId, $visit, RegisterEntryType::FILTER_BACKWASH, $completedAt, null, $command->userId);
        }

        if ($makeup !== null) {
            $this->entry($tenantId, $visit, RegisterEntryType::WATER_MAKEUP, $completedAt, $makeup, $command->userId);
        }

        $visit->forceFill([
            'status' => VisitStatus::COMPLETED->value,
            'completed_at' => $completedAt,
            'checklist' => $checklist,
            'technician_notes' => $command->technicianNotes,
            'backwash_performed' => $backwash,
            'water_makeup_m3' => $makeup,
            'photos' => $photos === [] ? $visit->photos : array_merge($visit->photos ?? [], $photos),
            'van_warehouse_id' => $warehouseId,
        ])->save();

        return [
            'visit' => $visit->refresh()->load(['installation', 'contract', 'consumables', 'chemistryLog']),
            'billable_lines' => $billable,
            'stock_movements' => $movements,
        ];
    }

    /**
     * The planned checklist with the answers of the technician; steps that were not answered stay open.
     *
     * @param  list<array{code: string, done: bool, note?: string|null}>  $answers
     * @return list<array{code: string, done: bool, note: string|null}>
     */
    private function checklist(ServiceVisit $visit, array $answers): array
    {
        $byCode = [];

        foreach ($visit->checklist ?? [] as $item) {
            $byCode[$item['code']] = ['code' => $item['code'], 'done' => false, 'note' => $item['note'] ?? null];
        }

        foreach ($answers as $answer) {
            $byCode[$answer['code']] = ['code' => $answer['code'], 'done' => (bool) $answer['done'], 'note' => $answer['note'] ?? null];
        }

        return array_values($byCode);
    }

    /**
     * @param  array<string, mixed>  $line
     * @return array{0: ServiceVisitConsumable, 1: bool} the staged consumable and whether stock was booked for it
     */
    private function consumable(ServiceVisit $visit, array $line, string $tenantId, ?string $warehouseId): array
    {
        $unit = (string) $line['unit'];
        $factor = self::UNIT_TO_STOCK[$unit];
        $quantity = (float) $line['quantity'];
        $product = empty($line['product_id']) ? null : Product::query()->find((string) $line['product_id']);
        $contract = $visit->contract;
        $country = $visit->installation->country;
        $price = isset($line['unit_price']) ? (float) $line['unit_price'] : ($product === null ? 0.0 : round((float) $product->sale_price * $factor, 4));
        $included = $this->included($contract);
        $vat = $contract !== null ? (float) $contract->vat_rate : (float) config('pool_wellness.vat.'.$country, 0);

        $consumable = ServiceVisitConsumable::query()->create([
            'tenant_id' => $tenantId,
            'visit_id' => (string) $visit->id,
            'product_id' => $product?->id,
            'chemical_code' => $line['chemical_code'] ?? null,
            'description' => (string) $line['description'],
            'quantity' => $quantity,
            'unit' => $unit,
            'unit_price' => $price,
            'total_net' => round($quantity * $price, 2),
            'from_van_stock' => (bool) ($line['from_van_stock'] ?? false),
            'billing_status' => ($included ? BillingStatus::INCLUDED : BillingStatus::PENDING_INVOICE)->value,
            'invoice_channel' => $included ? null : ($country === 'CH' ? InvoiceChannel::QR_BILL : InvoiceChannel::FATTURAPA)->value,
            'vat_rate' => $vat,
        ]);

        $booked = $consumable->from_van_stock && $product !== null && $warehouseId !== null
            && $this->van->deduct((string) $product->id, round($quantity * $factor, 4), $warehouseId, $visit, (float) $product->cost_price, 'Pool visit '.$visit->number);

        return [$consumable, $booked];
    }

    /**
     * Consumables are part of the contract fee when the contract includes the chemicals or does not bill the extras; outside a contract they are billed.
     */
    private function included(?SeasonalContract $contract): bool
    {
        return $contract !== null && ($contract->chemicals_included || ! $contract->bills_extra_consumables);
    }

    private function entry(string $tenantId, ServiceVisit $visit, RegisterEntryType $type, Carbon $at, ?float $quantity, ?string $userId): void
    {
        RegisterEntry::query()->create([
            'tenant_id' => $tenantId,
            'installation_id' => (string) $visit->installation_id,
            'visit_id' => (string) $visit->id,
            'entry_type' => $type->value,
            'recorded_at' => $at,
            'quantity_m3' => $quantity,
            'operator_id' => $userId,
        ]);
    }
}
