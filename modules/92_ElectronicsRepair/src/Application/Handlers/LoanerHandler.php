<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Application\Handlers;

use Modules\ElectronicsRepair\Domain\Exceptions\RepairException;
use Modules\ElectronicsRepair\Models\LoanerDevice;

/**
 * The fleet of courtesy devices. The assignment to a ticket is a ticket operation (see TicketHandler); here the fleet itself is kept.
 */
final class LoanerHandler
{
    /**
     * @param  array<string, mixed>  $data
     */
    public function save(array $data, ?string $id = null): LoanerDevice
    {
        $loaner = $id === null ? new LoanerDevice : LoanerDevice::query()->findOrFail($id);
        $loaner->fill(array_intersect_key($data, array_flip(['label', 'device_type', 'imei_or_serial', 'condition', 'deposit_amount', 'is_active', 'notes'])))->save();
        $loaner->refresh();

        return $loaner;
    }

    /**
     * @throws RepairException loaner_on_loan
     */
    public function delete(string $id): void
    {
        $loaner = LoanerDevice::query()->findOrFail($id);

        if ($loaner->current_ticket_id !== null) {
            throw RepairException::because('loaner_on_loan');
        }

        $loaner->delete();
    }
}
