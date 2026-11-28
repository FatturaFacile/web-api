<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Application\Handlers;

use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Modules\ElectronicsRepair\Application\Services\ImeiLookupService;
use Modules\ElectronicsRepair\Application\Services\NumberSequence;
use Modules\ElectronicsRepair\Domain\Exceptions\RepairException;
use Modules\ElectronicsRepair\Domain\ValueObjects\ImeiNumber;
use Modules\ElectronicsRepair\Models\BuybackRecord;

/**
 * Buyback of used or broken devices: the private purchase deed with the IMEI check, the VAT margin regime of the shop country and the
 * destination of the device (refurbish or harvest spare parts).
 */
final class BuybackHandler
{
    public function __construct(
        private readonly NumberSequence $numbers,
        private readonly ImeiLookupService $lookup,
        private readonly TenantContext $tenants,
    ) {}

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws RepairException invalid_imei
     */
    public function record(array $data, ?string $actorId): BuybackRecord
    {
        $imei = ImeiNumber::from((string) $data['imei_or_serial']);

        if (! $imei->isAcceptable()) {
            throw RepairException::because('invalid_imei');
        }

        $known = $imei->luhnValid ? $this->lookup->lookup($imei->value) : null;
        $country = strtoupper((string) ($this->tenants->getTenant()?->country ?? 'IT'));
        $regime = (array) config('erepair.buyback_margin_regime');

        return DB::transaction(fn (): BuybackRecord => BuybackRecord::query()->create([
            'deed_number' => $this->numbers->next(BuybackRecord::class, 'deed_number', 'BB'),
            'contact_id' => $data['contact_id'] ?? null,
            'seller_name' => (string) $data['seller_name'],
            'seller_tax_code' => $data['seller_tax_code'] ?? null,
            'seller_document' => $data['seller_document'] ?? null,
            'seller_address' => $data['seller_address'] ?? null,
            'device_type' => $data['device_type'] ?? 'SMARTPHONE',
            'device_brand' => $data['device_brand'] ?? $known['brand'] ?? null,
            'device_model' => $data['device_model'] ?? $known['model'] ?? null,
            'imei_or_serial' => $imei->value,
            'imei_valid' => $imei->isImei && $imei->luhnValid,
            'condition' => $data['condition'] ?? 'BROKEN',
            'fmi_status' => $data['fmi_status'] ?? 'UNKNOWN',
            'purchase_price' => $data['purchase_price'],
            'expected_resale_price' => $data['expected_resale_price'] ?? null,
            'currency' => $data['currency'] ?? ($this->tenants->getTenant()?->default_currency ?? 'EUR'),
            'purpose' => $data['purpose'] ?? 'REFURBISH',
            'vat_regime' => (string) ($regime[$country] ?? 'NONE'),
            'purchased_at' => Carbon::now(),
            'created_by' => $actorId,
        ]));
    }
}
