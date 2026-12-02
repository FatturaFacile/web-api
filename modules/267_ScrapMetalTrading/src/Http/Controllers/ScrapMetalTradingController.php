<?php

declare(strict_types=1);

namespace Modules\ScrapMetalTrading\Http\Controllers;

use DomainException;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Response;
use Illuminate\Routing\Controller;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\Artisan;
use Illuminate\Support\Str;
use Modules\ScrapMetalTrading\Domain\Services\AmlCashLimitGuard;
use Modules\ScrapMetalTrading\Domain\Services\ReverseChargeInvoiceMapper;
use Modules\ScrapMetalTrading\Domain\Services\ScrapPricingCalculator;
use Modules\ScrapMetalTrading\Domain\ValueObjects\LicensePlate;
use Modules\ScrapMetalTrading\Domain\ValueObjects\LmePriceQuote;
use Modules\ScrapMetalTrading\Domain\ValueObjects\WeightMeasurement;
use Modules\ScrapMetalTrading\Models\LmeDailyQuote;
use Modules\ScrapMetalTrading\Models\LmeFixingContract;
use Modules\ScrapMetalTrading\Models\ScrapPurchaseReceipt;
use Modules\ScrapMetalTrading\Models\VehicleTareRegistry;
use Modules\ScrapMetalTrading\Models\WeighbridgeTicket;
use Modules\ScrapMetalTrading\Models\WeighbridgeTicketItem;
use Modules\ScrapMetalTrading\Models\WeighbridgeTicketPhoto;

class ScrapMetalTradingController extends Controller
{
    public function __construct(
        private readonly ScrapPricingCalculator $pricingCalculator,
        private readonly AmlCashLimitGuard $amlGuard,
        private readonly ReverseChargeInvoiceMapper $invoiceMapper,
    ) {}

    public function dashboard(Request $request): JsonResponse
    {
        $tenantId = $this->resolveTenantId($request);

        $activeTrucks = WeighbridgeTicket::query()
            ->where('tenant_id', $tenantId)
            ->where('status', 'FIRST_WEIGH')
            ->orderByDesc('first_weighed_at')
            ->get();

        $latestQuotes = LmeDailyQuote::query()
            ->where('tenant_id', $tenantId)
            ->orderByDesc('quote_date')
            ->limit(6)
            ->get();

        $todayTonnage = WeighbridgeTicket::query()
            ->where('tenant_id', $tenantId)
            ->whereDate('created_at', Carbon::today())
            ->sum('payable_net_kg') / 1000.0;

        $pendingReceipts = ScrapPurchaseReceipt::query()
            ->where('tenant_id', $tenantId)
            ->where('id_verified', false)
            ->count();

        return response()->json([
            'data' => [
                'active_trucks' => $activeTrucks,
                'lme_quotes' => $latestQuotes,
                'today_tonnage' => round($todayTonnage, 3),
                'pending_receipts_count' => $pendingReceipts,
            ],
        ]);
    }

    public function indexTickets(Request $request): JsonResponse
    {
        $tenantId = $this->resolveTenantId($request);
        $tickets = WeighbridgeTicket::query()
            ->with(['items', 'photos', 'purchaseReceipt'])
            ->where('tenant_id', $tenantId)
            ->orderByDesc('created_at')
            ->paginate(25);

        return response()->json($tickets);
    }

    public function storeTicket(Request $request): JsonResponse
    {
        $tenantId = $this->resolveTenantId($request);
        $validated = $request->validate([
            'direction' => 'required|in:INBOUND,OUTBOUND',
            'license_plate' => 'required|string|max:32',
            'driver_name' => 'nullable|string|max:255',
            'supplier_id' => 'nullable|uuid',
            'supplier_name' => 'nullable|string|max:255',
            'is_private_seller' => 'boolean',
            'gross_kg' => 'required|numeric|min:0',
            'tare_kg' => 'nullable|numeric|min:0',
            'weigh_mode' => 'nullable|in:TWO_PASS,SINGLE_PASS_TARE',
            'scale_id' => 'nullable|string|max:64',
            'currency' => 'nullable|string|size:3',
            'notes' => 'nullable|string',
        ]);

        $plate = new LicensePlate($validated['license_plate']);
        $tareKg = (float) ($validated['tare_kg'] ?? 0);
        $weighMode = $validated['weigh_mode'] ?? 'TWO_PASS';

        if ($weighMode === 'SINGLE_PASS_TARE' && $tareKg <= 0) {
            $registry = VehicleTareRegistry::query()
                ->where('tenant_id', $tenantId)
                ->where('license_plate', $plate->normalized)
                ->first();
            if ($registry !== null) {
                $tareKg = $registry->tare_kg;
            }
        }

        $measurement = new WeightMeasurement(
            grossKg: (float) $validated['gross_kg'],
            tareKg: $tareKg,
        );

        $status = $tareKg > 0 ? 'COMPLETED' : 'FIRST_WEIGH';

        $ticket = WeighbridgeTicket::query()->create([
            'tenant_id' => $tenantId,
            'ticket_number' => 'WB-'.Carbon::now()->format('Ymd').'-'.strtoupper(Str::random(5)),
            'direction' => $validated['direction'],
            'status' => $status,
            'license_plate' => $plate->normalized,
            'driver_name' => $validated['driver_name'] ?? null,
            'supplier_id' => $validated['supplier_id'] ?? null,
            'supplier_name' => $validated['supplier_name'] ?? null,
            'is_private_seller' => (bool) ($validated['is_private_seller'] ?? false),
            'gross_kg' => $measurement->grossKg,
            'tare_kg' => $measurement->tareKg,
            'net_kg' => $measurement->netKg,
            'payable_net_kg' => $measurement->payableNetKg,
            'weigh_mode' => $weighMode,
            'scale_id' => $validated['scale_id'] ?? null,
            'currency' => strtoupper($validated['currency'] ?? 'EUR'),
            'first_weighed_at' => Carbon::now(),
            'second_weighed_at' => $tareKg > 0 ? Carbon::now() : null,
            'notes' => $validated['notes'] ?? null,
        ]);

        return response()->json(['data' => $ticket->load(['items', 'photos'])], 201);
    }

    public function showTicket(Request $request, string $id): JsonResponse
    {
        $tenantId = $this->resolveTenantId($request);
        $ticket = WeighbridgeTicket::query()
            ->with(['items', 'photos', 'purchaseReceipt'])
            ->where('tenant_id', $tenantId)
            ->findOrFail($id);

        return response()->json(['data' => $ticket]);
    }

    public function recordSecondWeigh(Request $request, string $id): JsonResponse
    {
        $tenantId = $this->resolveTenantId($request);
        $ticket = WeighbridgeTicket::query()
            ->where('tenant_id', $tenantId)
            ->findOrFail($id);

        $validated = $request->validate([
            'tare_kg' => 'required|numeric|min:0',
            'save_to_registry' => 'boolean',
        ]);

        $measurement = new WeightMeasurement(
            grossKg: $ticket->gross_kg,
            tareKg: (float) $validated['tare_kg'],
        );

        $ticket->update([
            'tare_kg' => $measurement->tareKg,
            'net_kg' => $measurement->netKg,
            'payable_net_kg' => $measurement->payableNetKg,
            'status' => 'COMPLETED',
            'second_weighed_at' => Carbon::now(),
        ]);

        if (! empty($validated['save_to_registry'])) {
            VehicleTareRegistry::query()->updateOrCreate(
                [
                    'tenant_id' => $tenantId,
                    'license_plate' => $ticket->license_plate,
                ],
                [
                    'tare_kg' => $measurement->tareKg,
                    'last_verified_at' => Carbon::now(),
                ]
            );
        }

        return response()->json(['data' => $ticket->fresh(['items', 'photos'])]);
    }

    public function finalizeTicket(Request $request, string $id): JsonResponse
    {
        $tenantId = $this->resolveTenantId($request);
        $ticket = WeighbridgeTicket::query()
            ->where('tenant_id', $tenantId)
            ->findOrFail($id);

        $validated = $request->validate([
            'items' => 'required|array|min:1',
            'items.*.metal_code' => 'required|string|max:16',
            'items.*.grade_code' => 'required|string|max:32',
            'items.*.cer_code' => 'nullable|string|max:16',
            'items.*.gross_item_kg' => 'required|numeric|min:0.001',
            'items.*.impurity_deduction_pct' => 'numeric|min:0|max:100',
            'items.*.yield_pct' => 'numeric|min:0|max:100',
            'items.*.pricing_source' => 'required|in:LME_SPOT,FIXING_CONTRACT,MANUAL',
            'items.*.fixing_contract_id' => 'nullable|uuid',
            'items.*.unit_price_per_kg' => 'nullable|numeric|min:0',
            'items.*.inspection_grade' => 'nullable|string|max:32',
            'items.*.inspection_notes' => 'nullable|string',
        ]);

        $ticket->items()->delete();
        $totalAmount = 0.0;
        $totalPayableKg = 0.0;

        foreach ($validated['items'] as $itemData) {
            $lmeQuoteVo = null;
            $fixingContract = null;

            if ($itemData['pricing_source'] === 'LME_SPOT') {
                $quote = LmeDailyQuote::query()
                    ->where('tenant_id', $tenantId)
                    ->where('metal_code', $itemData['metal_code'])
                    ->orderByDesc('quote_date')
                    ->first();

                if ($quote !== null) {
                    $lmeQuoteVo = new LmePriceQuote(
                        metalCode: $quote->metal_code,
                        priceUsdPerTon: $quote->price_usd_per_ton,
                        eurUsdRate: $quote->eur_usd_rate,
                        eurChfRate: $quote->eur_chf_rate,
                        quoteDate: $quote->quote_date->toDateString(),
                    );
                }
            } elseif ($itemData['pricing_source'] === 'FIXING_CONTRACT' && ! empty($itemData['fixing_contract_id'])) {
                $fixingContract = LmeFixingContract::query()
                    ->where('tenant_id', $tenantId)
                    ->findOrFail($itemData['fixing_contract_id']);
            }

            $calc = $this->pricingCalculator->calculateItem(
                grossItemKg: (float) $itemData['gross_item_kg'],
                impurityDeductionPct: (float) ($itemData['impurity_deduction_pct'] ?? 0),
                yieldPct: (float) ($itemData['yield_pct'] ?? 100),
                pricingSource: $itemData['pricing_source'],
                currency: $ticket->currency,
                lmeQuote: $lmeQuoteVo,
                fixingContract: $fixingContract,
                manualUnitPricePerKg: isset($itemData['unit_price_per_kg']) ? (float) $itemData['unit_price_per_kg'] : null,
            );

            WeighbridgeTicketItem::query()->create([
                'tenant_id' => $tenantId,
                'weighbridge_ticket_id' => $ticket->id,
                'metal_code' => $itemData['metal_code'],
                'grade_code' => $itemData['grade_code'],
                'cer_code' => $itemData['cer_code'] ?? null,
                'gross_item_kg' => (float) $itemData['gross_item_kg'],
                'impurity_deduction_pct' => (float) ($itemData['impurity_deduction_pct'] ?? 0),
                'yield_pct' => (float) ($itemData['yield_pct'] ?? 100),
                'payable_kg' => $calc['payable_kg'],
                'pricing_source' => $itemData['pricing_source'],
                'fixing_contract_id' => $fixingContract?->id,
                'unit_price_per_kg' => $calc['unit_price_per_kg'],
                'line_total' => $calc['line_total'],
                'inspection_grade' => $itemData['inspection_grade'] ?? 'STANDARD',
                'inspection_notes' => $itemData['inspection_notes'] ?? null,
            ]);

            if ($fixingContract !== null) {
                $fixingContract->consumeTonnage($calc['payable_kg'] / 1000.0);
            }

            $totalPayableKg += $calc['payable_kg'];
            $totalAmount += $calc['line_total'];
        }

        $ticket->update([
            'payable_net_kg' => round($totalPayableKg, 3),
            'total_amount' => round($totalAmount, 2),
            'status' => 'COMPLETED',
        ]);

        return response()->json(['data' => $ticket->fresh(['items', 'photos'])]);
    }

    public function ingestScaleReading(Request $request, string $id): JsonResponse
    {
        $tenantId = $this->resolveTenantId($request);
        $ticket = WeighbridgeTicket::query()
            ->where('tenant_id', $tenantId)
            ->findOrFail($id);

        $validated = $request->validate([
            'scale_id' => 'required|string|max:64',
            'weight_kg' => 'required|numeric|min:0',
            'pass' => 'required|in:GROSS,TARE',
            'stable' => 'boolean',
        ]);

        if ($validated['pass'] === 'GROSS') {
            $ticket->gross_kg = (float) $validated['weight_kg'];
            $ticket->first_weighed_at = Carbon::now();
        } else {
            $ticket->tare_kg = (float) $validated['weight_kg'];
            $ticket->second_weighed_at = Carbon::now();
            $ticket->status = 'COMPLETED';
        }

        $measurement = new WeightMeasurement($ticket->gross_kg, $ticket->tare_kg);
        $ticket->net_kg = $measurement->netKg;
        $ticket->payable_net_kg = $measurement->payableNetKg;
        $ticket->scale_id = $validated['scale_id'];
        $ticket->save();

        return response()->json(['data' => $ticket]);
    }

    public function uploadPhotos(Request $request, string $id): JsonResponse
    {
        $tenantId = $this->resolveTenantId($request);
        $ticket = WeighbridgeTicket::query()
            ->where('tenant_id', $tenantId)
            ->findOrFail($id);

        $validated = $request->validate([
            'camera_id' => 'nullable|string|max:64',
            'photo_type' => 'nullable|in:ENTRY,LOAD_INSPECTION,EXIT,PLATE',
            'file_path' => 'nullable|string|max:512',
            'photos' => 'nullable|array',
            'photos.*' => 'file|image|max:10240',
        ]);

        $created = [];
        if ($request->hasFile('photos')) {
            foreach ($request->file('photos') as $file) {
                $path = $file->store("scrap-metal/{$tenantId}/{$ticket->id}", 'public');
                $created[] = WeighbridgeTicketPhoto::query()->create([
                    'tenant_id' => $tenantId,
                    'weighbridge_ticket_id' => $ticket->id,
                    'camera_id' => $validated['camera_id'] ?? 'IP-CAM-01',
                    'photo_type' => $validated['photo_type'] ?? 'LOAD_INSPECTION',
                    'file_path' => $path,
                    'captured_at' => Carbon::now(),
                ]);
            }
        } elseif (! empty($validated['file_path'])) {
            $created[] = WeighbridgeTicketPhoto::query()->create([
                'tenant_id' => $tenantId,
                'weighbridge_ticket_id' => $ticket->id,
                'camera_id' => $validated['camera_id'] ?? 'IP-CAM-01',
                'photo_type' => $validated['photo_type'] ?? 'LOAD_INSPECTION',
                'file_path' => $validated['file_path'],
                'captured_at' => Carbon::now(),
            ]);
        }

        return response()->json(['data' => $created], 201);
    }

    public function acceptanceReportPdf(Request $request, string $id): Response
    {
        $tenantId = $this->resolveTenantId($request);
        $ticket = WeighbridgeTicket::query()
            ->with(['items', 'photos'])
            ->where('tenant_id', $tenantId)
            ->findOrFail($id);

        $html = sprintf(
            '<html><body><h1>Verbale Fotografico di Accettazione - %s</h1>'
            .'<p>Targa: %s | Lordo: %.3f kg | Tara: %.3f kg | Netto Pagabile: %.3f kg</p>'
            .'<p>Totale: %.2f %s | Foto allegate: %d</p></body></html>',
            e($ticket->ticket_number),
            e($ticket->license_plate),
            $ticket->gross_kg,
            $ticket->tare_kg,
            $ticket->payable_net_kg,
            $ticket->total_amount,
            e($ticket->currency),
            $ticket->photos->count(),
        );

        return response($html, 200, [
            'Content-Type' => 'application/pdf',
            'Content-Disposition' => "inline; filename=\"acceptance-report-{$ticket->ticket_number}.pdf\"",
        ]);
    }

    public function generateReverseChargeInvoice(Request $request, string $id): JsonResponse
    {
        $tenantId = $this->resolveTenantId($request);
        $ticket = WeighbridgeTicket::query()
            ->with('items')
            ->where('tenant_id', $tenantId)
            ->findOrFail($id);

        $payload = $this->invoiceMapper->mapToInvoicePayload($ticket);
        $invoiceId = (string) Str::uuid();

        $ticket->update([
            'invoice_id' => $invoiceId,
            'status' => 'INVOICED',
        ]);

        return response()->json([
            'data' => [
                'invoice_id' => $invoiceId,
                'reverse_charge_payload' => $payload,
            ],
        ], 201);
    }

    public function indexVehicleTares(Request $request): JsonResponse
    {
        $tenantId = $this->resolveTenantId($request);
        $tares = VehicleTareRegistry::query()
            ->where('tenant_id', $tenantId)
            ->orderBy('license_plate')
            ->get();

        return response()->json(['data' => $tares]);
    }

    public function storeVehicleTare(Request $request): JsonResponse
    {
        $tenantId = $this->resolveTenantId($request);
        $validated = $request->validate([
            'license_plate' => 'required|string|max:32',
            'country_code' => 'nullable|string|max:8',
            'vehicle_description' => 'nullable|string|max:255',
            'tare_kg' => 'required|numeric|min:0',
        ]);

        $plate = new LicensePlate($validated['license_plate'], $validated['country_code'] ?? 'IT');

        $tare = VehicleTareRegistry::query()->updateOrCreate(
            [
                'tenant_id' => $tenantId,
                'license_plate' => $plate->normalized,
            ],
            [
                'country_code' => $plate->countryCode,
                'vehicle_description' => $validated['vehicle_description'] ?? null,
                'tare_kg' => (float) $validated['tare_kg'],
                'last_verified_at' => Carbon::now(),
            ]
        );

        return response()->json(['data' => $tare], 201);
    }

    public function lookupVehicleTare(Request $request, string $plate): JsonResponse
    {
        $tenantId = $this->resolveTenantId($request);
        $normalized = (new LicensePlate($plate))->normalized;

        $tare = VehicleTareRegistry::query()
            ->where('tenant_id', $tenantId)
            ->where('license_plate', $normalized)
            ->first();

        return response()->json(['data' => $tare]);
    }

    public function indexLmeQuotes(Request $request): JsonResponse
    {
        $tenantId = $this->resolveTenantId($request);
        $quotes = LmeDailyQuote::query()
            ->where('tenant_id', $tenantId)
            ->orderByDesc('quote_date')
            ->limit(50)
            ->get();

        return response()->json(['data' => $quotes]);
    }

    public function upsertLmeQuote(Request $request): JsonResponse
    {
        $tenantId = $this->resolveTenantId($request);
        $validated = $request->validate([
            'quote_date' => 'required|date',
            'metal_code' => 'required|string|max:16',
            'metal_name' => 'required|string|max:64',
            'price_usd_per_ton' => 'required|numeric|min:0',
            'eur_usd_rate' => 'required|numeric|gt:0',
            'eur_chf_rate' => 'required|numeric|gt:0',
        ]);

        $quote = LmeDailyQuote::query()->updateOrCreate(
            [
                'tenant_id' => $tenantId,
                'quote_date' => $validated['quote_date'],
                'metal_code' => strtoupper($validated['metal_code']),
            ],
            [
                'metal_name' => $validated['metal_name'],
                'price_usd_per_ton' => (float) $validated['price_usd_per_ton'],
                'eur_usd_rate' => (float) $validated['eur_usd_rate'],
                'eur_chf_rate' => (float) $validated['eur_chf_rate'],
                'is_manual_override' => true,
                'source' => 'MANUAL_OVERRIDE',
            ]
        );

        return response()->json(['data' => $quote], 201);
    }

    public function syncLmeQuotes(Request $request): JsonResponse
    {
        $tenantId = $this->resolveTenantId($request);
        Artisan::call('scrap-metal:sync-lme-quotes', ['--tenant' => $tenantId]);

        return response()->json(['message' => 'LME quotes synchronized.']);
    }

    public function indexFixingContracts(Request $request): JsonResponse
    {
        $tenantId = $this->resolveTenantId($request);
        $contracts = LmeFixingContract::query()
            ->where('tenant_id', $tenantId)
            ->orderByDesc('created_at')
            ->get();

        return response()->json(['data' => $contracts]);
    }

    public function storeFixingContract(Request $request): JsonResponse
    {
        $tenantId = $this->resolveTenantId($request);
        $validated = $request->validate([
            'contract_number' => 'required|string|max:64',
            'supplier_id' => 'nullable|uuid',
            'supplier_name' => 'required|string|max:255',
            'metal_code' => 'required|string|max:16',
            'locked_tonnage' => 'required|numeric|gt:0',
            'fixed_price_per_ton' => 'required|numeric|gt:0',
            'currency' => 'required|string|size:3',
            'valid_from' => 'required|date',
            'valid_until' => 'required|date|after_or_equal:valid_from',
        ]);

        $contract = LmeFixingContract::query()->create([
            'tenant_id' => $tenantId,
            'contract_number' => $validated['contract_number'],
            'supplier_id' => $validated['supplier_id'] ?? null,
            'supplier_name' => $validated['supplier_name'],
            'metal_code' => strtoupper($validated['metal_code']),
            'locked_tonnage' => (float) $validated['locked_tonnage'],
            'consumed_tonnage' => 0.0,
            'fixed_price_per_ton' => (float) $validated['fixed_price_per_ton'],
            'currency' => strtoupper($validated['currency']),
            'valid_from' => $validated['valid_from'],
            'valid_until' => $validated['valid_until'],
            'status' => 'ACTIVE',
        ]);

        return response()->json(['data' => $contract], 201);
    }

    public function indexPurchaseReceipts(Request $request): JsonResponse
    {
        $tenantId = $this->resolveTenantId($request);
        $receipts = ScrapPurchaseReceipt::query()
            ->with('ticket')
            ->where('tenant_id', $tenantId)
            ->orderByDesc('created_at')
            ->get();

        return response()->json(['data' => $receipts]);
    }

    public function storePurchaseReceipt(Request $request): JsonResponse
    {
        $tenantId = $this->resolveTenantId($request);
        $validated = $request->validate([
            'weighbridge_ticket_id' => 'required|uuid',
            'seller_full_name' => 'required|string|max:255',
            'seller_tax_code' => 'nullable|string|max:32',
            'id_document_type' => 'required|in:ID_CARD,PASSPORT,DRIVING_LICENSE',
            'id_document_number' => 'required|string|max:64',
            'id_issuing_authority' => 'nullable|string|max:128',
            'waste_origin_declaration' => 'required|string|max:512',
            'payment_method' => 'required|in:CASH,BANK_TRANSFER,CHEQUE',
            'currency' => 'required|string|size:3',
            'total_amount' => 'required|numeric|min:0',
        ]);

        try {
            $this->amlGuard->assertCompliant(
                $validated['payment_method'],
                (float) $validated['total_amount'],
                $validated['currency'],
            );
        } catch (DomainException $e) {
            return response()->json(['message' => $e->getMessage()], 422);
        }

        $receipt = ScrapPurchaseReceipt::query()->create([
            'tenant_id' => $tenantId,
            'receipt_number' => 'PR-'.Carbon::now()->format('Ymd').'-'.strtoupper(Str::random(5)),
            'weighbridge_ticket_id' => $validated['weighbridge_ticket_id'],
            'seller_full_name' => $validated['seller_full_name'],
            'seller_tax_code' => $validated['seller_tax_code'] ?? null,
            'id_document_type' => $validated['id_document_type'],
            'id_document_number' => $validated['id_document_number'],
            'id_issuing_authority' => $validated['id_issuing_authority'] ?? null,
            'waste_origin_declaration' => $validated['waste_origin_declaration'],
            'payment_method' => $validated['payment_method'],
            'currency' => strtoupper($validated['currency']),
            'total_amount' => (float) $validated['total_amount'],
            'aml_compliant' => true,
        ]);

        return response()->json(['data' => $receipt], 201);
    }

    public function verifyPurchaseReceiptId(Request $request, string $id): JsonResponse
    {
        $tenantId = $this->resolveTenantId($request);
        $receipt = ScrapPurchaseReceipt::query()
            ->where('tenant_id', $tenantId)
            ->findOrFail($id);

        $path = $receipt->id_document_photo_path;
        if ($request->hasFile('id_document_photo')) {
            $path = $request->file('id_document_photo')->store("scrap-metal/{$tenantId}/ids", 'public');
        }

        $receipt->update([
            'id_document_photo_path' => $path,
            'id_verified' => true,
            'id_verified_at' => Carbon::now(),
        ]);

        return response()->json(['data' => $receipt]);
    }

    private function resolveTenantId(Request $request): string
    {
        return (string) ($request->user()->tenant_id ?? $request->header('X-Tenant-ID', '00000000-0000-0000-0000-000000000001'));
    }
}
