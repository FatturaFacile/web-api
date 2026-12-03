<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Application\Services;

use Illuminate\Database\Eloquent\Collection;
use Modules\DangerousGoods\Application\Exceptions\DangerousGoodsException;
use Modules\DangerousGoods\Models\AdrDriverCertificate;
use Modules\DangerousGoods\Models\AdrVehicleProfile;
use Modules\DangerousGoods\Models\DeliveryNoteAdrSummary;
use Modules\Invoicing\Models\SalesDeliveryNote;

/**
 * ADR certificates of the drivers (CFP ADR) and ADR equipment of the vehicles, and their assignment to a delivery note.
 */
final class AdrEquipmentService
{
    /**
     * @return Collection<int, AdrDriverCertificate>
     */
    public function drivers(): Collection
    {
        return AdrDriverCertificate::query()->orderBy('driver_name')->get();
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function saveDriver(?string $id, array $data, ?string $userId): AdrDriverCertificate
    {
        $values = array_intersect_key($data, array_flip(['employee_id', 'driver_name', 'cfp_adr_number', 'cfp_adr_classes', 'cfp_adr_expiry_date']));

        if ($id === null) {
            return AdrDriverCertificate::query()->create($values + ['created_by' => $userId]);
        }

        $driver = AdrDriverCertificate::query()->find($id) ?? throw DangerousGoodsException::because('DRIVER_NOT_FOUND', [], 404);
        $driver->update($values);

        return $driver->refresh();
    }

    public function deleteDriver(string $id): void
    {
        (AdrDriverCertificate::query()->find($id) ?? throw DangerousGoodsException::because('DRIVER_NOT_FOUND', [], 404))->delete();
    }

    /**
     * @return Collection<int, AdrVehicleProfile>
     */
    public function vehicles(): Collection
    {
        return AdrVehicleProfile::query()->orderBy('license_plate')->get();
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function saveVehicle(?string $id, array $data, ?string $userId): AdrVehicleProfile
    {
        $values = array_intersect_key($data, array_flip(['fleet_vehicle_id', 'license_plate', 'has_orange_plates', 'has_adr_equipment_kit', 'adr_vehicle_certificate_expiry', 'tunnel_permit_category']));

        if ($id === null) {
            return AdrVehicleProfile::query()->create($values + ['created_by' => $userId]);
        }

        $vehicle = AdrVehicleProfile::query()->find($id) ?? throw DangerousGoodsException::because('VEHICLE_NOT_FOUND', [], 404);
        $vehicle->update($values);

        return $vehicle->refresh();
    }

    public function deleteVehicle(string $id): void
    {
        (AdrVehicleProfile::query()->find($id) ?? throw DangerousGoodsException::because('VEHICLE_NOT_FOUND', [], 404))->delete();
    }

    /**
     * The driver certificate and the vehicle that carry a delivery note; the compliance check reads them back.
     */
    public function assign(SalesDeliveryNote $note, ?string $driverCertificateId, ?string $vehicleProfileId): DeliveryNoteAdrSummary
    {
        $summary = DeliveryNoteAdrSummary::query()->firstOrNew(['delivery_note_id' => $note->id]);

        if (! $summary->exists) {
            $summary->fill(['total_adr_points' => 0, 'is_1000_points_exempt' => true, 'has_mixed_loading_violation' => false, 'calculated_at' => now()]);
        }

        $summary->driver_certificate_id = $driverCertificateId;
        $summary->vehicle_profile_id = $vehicleProfileId;
        $summary->save();

        return $summary;
    }
}
