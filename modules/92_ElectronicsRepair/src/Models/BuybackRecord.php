<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Support\Carbon;
use Modules\ElectronicsRepair\Domain\Enums\BuybackPurpose;
use Modules\ElectronicsRepair\Domain\Enums\DeviceCondition;
use Modules\ElectronicsRepair\Domain\Enums\DeviceType;
use Modules\ElectronicsRepair\Domain\Enums\FmiStatus;

/**
 * Private purchase deed of a used or broken device bought from a customer, marked for refurbishing or for harvesting spare parts.
 *
 * @property string $deed_number
 * @property string $seller_name
 * @property string|null $seller_tax_code
 * @property string|null $seller_document
 * @property string|null $seller_address
 * @property DeviceType $device_type
 * @property string|null $device_brand
 * @property string|null $device_model
 * @property string $imei_or_serial
 * @property bool $imei_valid
 * @property DeviceCondition $condition
 * @property FmiStatus $fmi_status
 * @property string $purchase_price
 * @property string|null $expected_resale_price
 * @property string $currency
 * @property BuybackPurpose $purpose
 * @property string $vat_regime
 * @property Carbon $purchased_at
 */
final class BuybackRecord extends BaseEnterpriseModel
{
    protected $table = 'erepair_buyback_records';

    protected function casts(): array
    {
        return [
            'device_type' => DeviceType::class,
            'imei_valid' => 'boolean',
            'condition' => DeviceCondition::class,
            'fmi_status' => FmiStatus::class,
            'purchase_price' => 'decimal:2',
            'expected_resale_price' => 'decimal:2',
            'purpose' => BuybackPurpose::class,
            'purchased_at' => 'datetime',
        ];
    }
}
