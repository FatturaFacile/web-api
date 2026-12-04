<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Application\Services;

use App\Models\Contact;
use App\Services\Tenancy\TenantContext;
use Modules\ConsignmentStock\Domain\Enums\Direction;
use Modules\Inventory\Models\Warehouse;
use Modules\Logistics\Enums\LegalOwnerType;
use Modules\Logistics\Enums\WarehouseType;

/**
 * The virtual logical warehouse "Deposito presso [partner]": a consignment warehouse linked to the partner. The goods at a customer stay legally ours (and in
 * our fiscal inventory), the goods of a supplier at our premises are owned by the vendor (kept off the balance sheet by the valuation of the logistics module).
 */
final class VirtualWarehouseProvisioner
{
    public function __construct(private readonly ConsignmentDictionary $dictionary, private readonly TenantContext $tenantContext) {}

    public function provision(Contact $partner, Direction $direction): Warehouse
    {
        $type = $direction->isOutbound() ? WarehouseType::CustomerConsignment : WarehouseType::VendorConsignment;

        $existing = Warehouse::query()
            ->where('warehouse_type', $type->value)
            ->where('linked_partner_id', $partner->id)
            ->first();

        if ($existing !== null) {
            return $existing;
        }

        $partnerName = $partner->company_name ?: trim((string) $partner->first_name.' '.(string) $partner->last_name);
        $name = $this->dictionary->text(
            app()->getLocale(),
            $direction->isOutbound() ? 'CONSIGNMENT.WAREHOUSE.AT_CUSTOMER' : 'CONSIGNMENT.WAREHOUSE.OF_SUPPLIER',
            ['partner' => $partnerName],
        );

        return Warehouse::create([
            'tenant_id' => $this->tenantContext->getTenantId(),
            'code' => 'CS-'.strtoupper(substr(md5($partner->id.'|'.$type->value), 0, 8)),
            'name' => mb_substr($name, 0, 100),
            'warehouse_type' => $type->value,
            'legal_owner_type' => ($direction->isOutbound() ? LegalOwnerType::Company : LegalOwnerType::Vendor)->value,
            'linked_partner_id' => $partner->id,
        ]);
    }
}
