<?php

declare(strict_types=1);

namespace Database\Seeders;

use App\Models\Contact;
use App\Models\Product;
use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Database\Seeder;
use Modules\RmaEngine\Domain\Enums\FinancialResolution;
use Modules\RmaEngine\Domain\Enums\FiscalCountry;
use Modules\RmaEngine\Domain\Enums\InspectionDisposition;
use Modules\RmaEngine\Domain\Enums\ReturnChannel;
use Modules\RmaEngine\Domain\Enums\ReturnReasonCode;
use Modules\RmaEngine\Domain\Enums\RmaStatus;
use Modules\RmaEngine\Models\RmaAuthorization;
use Modules\RmaEngine\Models\RmaAuthorizationLine;
use Modules\RmaEngine\Models\RmaPolicy;
use Modules\RmaEngine\Models\RmaStatusHistoryEntry;

/**
 * Idempotent reference and demo data for Mod 089 (Issue #277): the default return policies of the Italian and the Swiss legal entity and
 * realistic demo returns across the four channels and the lifecycle (requested, in transit, received, inspected, settled, rejected).
 * UI texts live in Database\Seeders\Translations\RmaEngineFrontendTranslations.
 */
final class RmaEngineDemoSeeder extends Seeder
{
    public function run(): void
    {
        $tenant = Tenant::query()->orderBy('created_at')->first();

        if ($tenant === null) {
            return;
        }

        app(TenantContext::class)->runWithTenant($tenant, function () use ($tenant): void {
            $tenantId = (string) $tenant->id;

            $this->policy($tenantId, null, 'IT', 30, '10.00', 'brt');
            $this->policy($tenantId, 'a0000000-0000-7000-8000-00000000c001', 'CH', 14, '15.00', 'swiss_post');

            $customer = Contact::query()->firstOrCreate(
                ['tenant_id' => $tenantId, 'company_name' => 'RMA Demo Cliente Srl'],
                ['country' => 'IT'],
            );
            $product = Product::query()->firstOrCreate(
                ['tenant_id' => $tenantId, 'sku' => 'RMA-DEMO-1'],
                ['name' => 'RMA demo cordless drill', 'cost_price' => 60, 'sale_price' => 120, 'tax_rate' => 22, 'track_inventory' => false],
            );

            $demo = [
                ['RMA-DEMO-00001', ReturnChannel::Portal, RmaStatus::Requested, FiscalCountry::IT, ReturnReasonCode::Defective, null, null],
                ['RMA-DEMO-00002', ReturnChannel::Ecommerce, RmaStatus::InTransit, FiscalCountry::IT, ReturnReasonCode::CustomerRemorse, null, null],
                ['RMA-DEMO-00003', ReturnChannel::Pos, RmaStatus::Received, FiscalCountry::IT, ReturnReasonCode::WrongItemSent, null, null],
                ['RMA-DEMO-00004', ReturnChannel::B2BCall, RmaStatus::Inspected, FiscalCountry::CH, ReturnReasonCode::DamagedInTransit, InspectionDisposition::QuarantineRepair, FinancialResolution::CreditNoteRefund],
                ['RMA-DEMO-00005', ReturnChannel::Portal, RmaStatus::Settled, FiscalCountry::IT, ReturnReasonCode::WarrantyClaim, InspectionDisposition::ReturnToSupplier, FinancialResolution::ReplacementShipment],
                ['RMA-DEMO-00006', ReturnChannel::Ecommerce, RmaStatus::Settled, FiscalCountry::CH, ReturnReasonCode::CustomerRemorse, InspectionDisposition::RestockSellable, FinancialResolution::StoreCreditGiftCard],
                ['RMA-DEMO-00007', ReturnChannel::B2BCall, RmaStatus::Rejected, FiscalCountry::IT, ReturnReasonCode::CustomerRemorse, null, null],
            ];

            foreach ($demo as [$number, $channel, $status, $country, $reason, $disposition, $resolution]) {
                $this->rma($tenantId, (string) $customer->id, (string) $product->id, $number, $channel, $status, $country, $reason, $disposition, $resolution);
            }
        });
    }

    private function policy(string $tenantId, ?string $legalEntityId, string $country, int $days, string $fee, string $carrier): void
    {
        RmaPolicy::query()->updateOrCreate(
            ['tenant_id' => $tenantId, 'legal_entity_id' => $legalEntityId],
            ['fiscal_country' => $country, 'return_window_days' => $days, 'warranty_months' => 24, 'restocking_fee_percent' => $fee, 'default_carrier_code' => $carrier, 'require_lot_match' => true, 'is_active' => true],
        );
    }

    private function rma(string $tenantId, string $customerId, string $productId, string $number, ReturnChannel $channel, RmaStatus $status, FiscalCountry $country, ReturnReasonCode $reason, ?InspectionDisposition $disposition, ?FinancialResolution $resolution): void
    {
        if (RmaAuthorization::withTrashed()->where('tenant_id', $tenantId)->where('rma_number', $number)->exists()) {
            return;
        }

        $moved = $status !== RmaStatus::Requested;
        $received = in_array($status, [RmaStatus::Received, RmaStatus::Inspected, RmaStatus::Settled], true);
        $rma = RmaAuthorization::create([
            'tenant_id' => $tenantId,
            'rma_number' => $number,
            'customer_id' => $customerId,
            'return_channel' => $channel,
            'status' => $status,
            'fiscal_country' => $country,
            'currency' => $country === FiscalCountry::CH ? 'CHF' : 'EUR',
            'legal_entity_id' => $country === FiscalCountry::CH ? 'a0000000-0000-7000-8000-00000000c001' : null,
            'carrier_code' => $moved && $status !== RmaStatus::Rejected ? ($country === FiscalCountry::CH ? 'swiss_post' : 'brt') : null,
            'tracking_number' => $moved && $status !== RmaStatus::Rejected ? '9900'.random_int(10000000, 99999999) : null,
            'rma_barcode' => $moved && $status !== RmaStatus::Rejected ? $number : null,
            'requested_at' => now()->subDays(8),
            'approved_at' => $moved && $status !== RmaStatus::Rejected ? now()->subDays(7) : null,
            'received_at' => $received ? now()->subDays(3) : null,
            'rejected_at' => $status === RmaStatus::Rejected ? now()->subDays(6) : null,
            'rejection_reason' => $status === RmaStatus::Rejected ? 'Return window expired (demo)' : null,
            'notes' => 'Demo return',
        ]);

        RmaAuthorizationLine::create([
            'tenant_id' => $tenantId,
            'rma_id' => $rma->id,
            'product_id' => $productId,
            'description' => 'RMA demo cordless drill',
            'requested_qty' => '2.0000',
            'approved_qty' => $moved && $status !== RmaStatus::Rejected ? '2.0000' : '0.0000',
            'received_qty' => $received ? '2.0000' : '0.0000',
            'unit_price' => '120.0000',
            'tax_rate' => '22.00',
            'return_reason_code' => $reason,
            'inspection_disposition' => $disposition,
            'financial_resolution' => $resolution,
            'restocking_fee_percent' => $reason->isCommercial() ? '10.00' : '0.00',
        ]);

        RmaStatusHistoryEntry::create(['tenant_id' => $tenantId, 'rma_id' => $rma->id, 'from_status' => null, 'to_status' => RmaStatus::Requested->value]);
    }
}
