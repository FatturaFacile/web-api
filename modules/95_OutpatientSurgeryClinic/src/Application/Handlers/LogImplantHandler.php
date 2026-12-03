<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Application\Handlers;

use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Modules\OutpatientSurgeryClinic\Application\Commands\LogImplantCommand;
use Modules\OutpatientSurgeryClinic\Application\Services\ClinicalAuditTrail;
use Modules\OutpatientSurgeryClinic\Application\Services\ProcedureFinder;
use Modules\OutpatientSurgeryClinic\Domain\Enums\ProcedureStatus;
use Modules\OutpatientSurgeryClinic\Domain\Exceptions\ClinicException;
use Modules\OutpatientSurgeryClinic\Domain\Services\UdiParser;
use Modules\OutpatientSurgeryClinic\Models\ImplantableProsthesisLog;
use Modules\OutpatientSurgeryClinic\Models\ImplantStockLot;

/**
 * Logs an implanted device from its scanned UDI barcode and deducts it from the stock of the clinic in the same transaction. The barcode is parsed (GTIN with
 * check digit, lot, serial, expiry), an expired device is refused, a serial numbered device can be implanted once, and the stock lot (own or consignment)
 * must hold the quantity. A consignment device that is not yet in the stock list is entered on first use when the scanner operator names it.
 */
final class LogImplantHandler
{
    public function __construct(
        private readonly TenantContext $tenantContext,
        private readonly ProcedureFinder $finder,
        private readonly UdiParser $parser,
        private readonly ClinicalAuditTrail $audit,
    ) {}

    /**
     * @throws ClinicException procedure_not_found, procedure_not_in_surgery, udi_invalid, udi_gtin_checksum, udi_expired, udi_already_implanted, udi_stock_unavailable, udi_quantity_invalid
     */
    public function handle(LogImplantCommand $command): ImplantableProsthesisLog
    {
        $udi = $this->parser->parse($command->barcode);

        return DB::transaction(function () use ($command, $udi): ImplantableProsthesisLog {
            $procedure = $this->finder->find($command->procedureId, true);

            if ($procedure->status !== ProcedureStatus::IN_SURGERY) {
                throw ClinicException::because('procedure_not_in_surgery', ['status' => $procedure->status->value]);
            }

            if ($udi['expiry'] !== null && $udi['expiry'] < now()->toDateString()) {
                throw ClinicException::because('udi_expired', ['expiry' => $udi['expiry']]);
            }

            if ($command->quantity < 1 || ($udi['serial'] !== null && $command->quantity !== 1)) {
                throw ClinicException::because('udi_quantity_invalid');
            }

            if ($udi['serial'] !== null && ImplantableProsthesisLog::query()->where('gtin', $udi['gtin'])->where('serial_number', $udi['serial'])->exists()) {
                throw ClinicException::because('udi_already_implanted', ['serial' => $udi['serial']]);
            }

            $lot = ImplantStockLot::query()->where('gtin', $udi['gtin'])
                ->when($udi['lot'] !== null, static fn ($query) => $query->where('lot_number', $udi['lot']))
                ->when($udi['serial'] !== null, static fn ($query) => $query->where('serial_number', $udi['serial']))
                ->lockForUpdate()->first();

            if ($lot === null) {
                $lot = $this->enterConsignment($command, $udi);
            }

            if ($lot === null || $lot->quantity_on_hand < $command->quantity) {
                throw ClinicException::because('udi_stock_unavailable', ['gtin' => $udi['gtin'], 'lot' => (string) $udi['lot']]);
            }

            if ($lot->expiry_date !== null && $lot->expiry_date->toDateString() < now()->toDateString()) {
                throw ClinicException::because('udi_expired', ['expiry' => $lot->expiry_date->toDateString()]);
            }

            $lot->update(['quantity_on_hand' => $lot->quantity_on_hand - $command->quantity]);

            $log = ImplantableProsthesisLog::query()->create([
                'tenant_id' => $procedure->tenant_id,
                'surgical_procedure_id' => $procedure->id,
                'implant_stock_lot_id' => $lot->id,
                'udi_barcode' => $command->barcode,
                'gtin' => $udi['gtin'],
                'lot_number' => $udi['lot'] ?? $lot->lot_number,
                'serial_number' => $udi['serial'] ?? $lot->serial_number,
                'expiry_date' => $udi['expiry'] ?? $lot->expiry_date?->toDateString(),
                'device_name' => $lot->device_name,
                'manufacturer' => $lot->manufacturer,
                'quantity' => $command->quantity,
                'patient_name' => $procedure->patient_name,
                'implanted_at' => now(),
                'is_consignment' => $lot->is_consignment,
                'unit_cost' => $lot->unit_cost,
                'logged_by' => $command->userId,
            ]);

            $this->audit->event('IMPLANT_LOGGED', $procedure, ['gtin' => $udi['gtin'], 'lot' => $udi['lot'], 'serial' => $udi['serial'], 'quantity' => $command->quantity, 'stock_after' => $lot->quantity_on_hand]);

            return $log->refresh();
        });
    }

    /**
     * @param  array{gtin: string, lot: string|null, serial: string|null, expiry: string|null, production_date: string|null}  $udi
     */
    private function enterConsignment(LogImplantCommand $command, array $udi): ?ImplantStockLot
    {
        if ($command->deviceName === null || $command->manufacturer === null || $udi['lot'] === null) {
            return null;
        }

        return ImplantStockLot::query()->create([
            'tenant_id' => (string) $this->tenantContext->getTenantId(),
            'gtin' => $udi['gtin'],
            'lot_number' => $udi['lot'],
            'serial_number' => $udi['serial'],
            'expiry_date' => $udi['expiry'],
            'device_name' => $command->deviceName,
            'manufacturer' => $command->manufacturer,
            'is_consignment' => true,
            'quantity_on_hand' => $command->quantity,
            'unit_cost' => 0,
        ]);
    }
}
