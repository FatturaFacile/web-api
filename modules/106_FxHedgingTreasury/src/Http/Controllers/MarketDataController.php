<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\FxHedgingTreasury\Application\Services\AccountMappingService;
use Modules\FxHedgingTreasury\Application\Services\MarketRateService;
use Modules\FxHedgingTreasury\Domain\Enums\AllocationStatus;
use Modules\FxHedgingTreasury\Domain\Enums\AssetClass;
use Modules\FxHedgingTreasury\Domain\Enums\CommercialItemType;
use Modules\FxHedgingTreasury\Domain\Enums\ContractStatus;
use Modules\FxHedgingTreasury\Domain\Enums\DayCountConvention;
use Modules\FxHedgingTreasury\Domain\Enums\EntryEvent;
use Modules\FxHedgingTreasury\Domain\Enums\EntryStatus;
use Modules\FxHedgingTreasury\Domain\Enums\FinancingCategory;
use Modules\FxHedgingTreasury\Domain\Enums\HedgePurpose;
use Modules\FxHedgingTreasury\Domain\Enums\HedgingAccountRole;
use Modules\FxHedgingTreasury\Domain\Enums\InstrumentType;
use Modules\FxHedgingTreasury\Domain\Enums\PoolingType;
use Modules\FxHedgingTreasury\Domain\Enums\PoolStatus;
use Modules\FxHedgingTreasury\Domain\Enums\RateSource;
use Modules\FxHedgingTreasury\Domain\Enums\SafeHarbourDirection;
use Modules\FxHedgingTreasury\Domain\Enums\SafeHarbourEnforcement;
use Modules\FxHedgingTreasury\Domain\Enums\SafeHarbourStatus;
use Modules\FxHedgingTreasury\Domain\Enums\SecurityTransactionType;
use Modules\FxHedgingTreasury\Domain\Services\SecuritiesMath;
use Modules\FxHedgingTreasury\Http\Controllers\Concerns\InteractsWithFxHedging;
use Modules\FxHedgingTreasury\Http\Requests\ImportMarketRatesRequest;
use Modules\FxHedgingTreasury\Http\Requests\SaveAccountMappingsRequest;
use Modules\FxHedgingTreasury\Http\Requests\StoreMarketRateRequest;
use Modules\FxHedgingTreasury\Http\Resources\MarketRateResource;
use OpenApi\Attributes as OA;

/**
 * Market data of the treasury (ECB / SNB spot and forward points, manual overrides), the enumerations of the module and the ledger account mapping.
 */
final class MarketDataController extends Controller
{
    use ApiResponse;
    use InteractsWithFxHedging;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/fx-hedging/options', operationId: 'fxHedgingOptions', summary: 'Enumerations and defaults of the FX hedging, securities and cash pooling screens', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 200, description: 'Options')])]
    public function options(): JsonResponse
    {
        $values = static fn (string $enum): array => $enum::values();

        return $this->successResponse([
            'instrument_types' => $values(InstrumentType::class),
            'hedge_purposes' => $values(HedgePurpose::class),
            'contract_statuses' => $values(ContractStatus::class),
            'commercial_item_types' => $values(CommercialItemType::class),
            'allocation_statuses' => $values(AllocationStatus::class),
            'asset_classes' => $values(AssetClass::class),
            'security_transaction_types' => $values(SecurityTransactionType::class),
            'coupon_frequencies' => array_keys(SecuritiesMath::FREQUENCIES),
            'pooling_types' => $values(PoolingType::class),
            'day_count_conventions' => $values(DayCountConvention::class),
            'pool_statuses' => $values(PoolStatus::class),
            'safe_harbour_statuses' => $values(SafeHarbourStatus::class),
            'safe_harbour_directions' => $values(SafeHarbourDirection::class),
            'safe_harbour_enforcements' => $values(SafeHarbourEnforcement::class),
            'financing_categories' => $values(FinancingCategory::class),
            'rate_sources' => $values(RateSource::class),
            'entry_events' => $values(EntryEvent::class),
            'entry_statuses' => $values(EntryStatus::class),
            'account_roles' => $values(HedgingAccountRole::class),
            'currencies' => ['CHF', 'EUR', 'USD', 'GBP'],
            'sensitivity_presets' => config('fx_hedging.sensitivity_presets'),
            'hedge_policy' => config('fx_hedging.hedge_policy'),
            'effectiveness_corridor' => config('fx_hedging.effectiveness'),
        ], $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/fx-hedging/market-rates', operationId: 'fxHedgingMarketRatesIndex', summary: 'FX spot and forward points (ECB / SNB feeds and manual overrides)', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 200, description: 'Rates')])]
    public function index(Request $request, MarketRateService $service): JsonResponse
    {
        return $this->paged($service->paginate($request->query(), $this->perPage()), MarketRateResource::class);
    }

    #[OA\Post(path: '/api/v1/fx-hedging/market-rates', operationId: 'fxHedgingMarketRatesStore', summary: 'Store a manual FX rate override (spot or forward point)', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 201, description: 'Rate')])]
    public function store(StoreMarketRateRequest $request, MarketRateService $service): JsonResponse
    {
        /** @var array{rate_date: string, base_currency: string, quote_currency: string, rate: string|int|float, tenor_days?: int|null, swap_points?: string|int|float|null} $data */
        $data = $request->validated();

        return $this->createdResponse(new MarketRateResource($service->store($data, $this->userId())), $this->message('rate_saved'));
    }

    #[OA\Post(path: '/api/v1/fx-hedging/market-rates/import', operationId: 'fxHedgingMarketRatesImport', summary: 'Import the daily ECB (per EUR) or SNB (CHF per unit) fixing', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 201, description: 'Imported rates')])]
    public function import(ImportMarketRatesRequest $request, MarketRateService $service): JsonResponse
    {
        $rows = $service->importFixing(RateSource::from((string) $request->validated('source')), (string) $request->validated('rate_date'), (array) $request->validated('quotes'), $this->userId());

        return $this->createdResponse(MarketRateResource::collection($rows), $this->message('rates_imported'));
    }

    #[OA\Delete(path: '/api/v1/fx-hedging/market-rates/{id}', operationId: 'fxHedgingMarketRatesDestroy', summary: 'Delete a rate of the company', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, MarketRateService $service): JsonResponse
    {
        $service->delete($id);

        return $this->successResponse(null, $this->message('deleted'));
    }

    #[OA\Get(path: '/api/v1/fx-hedging/account-mappings', operationId: 'fxHedgingAccountMappingsIndex', summary: 'Ledger account mapping of the posting roles with the OIC 32 / FER 27 template', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 200, description: 'Mappings')])]
    public function mappings(AccountMappingService $service): JsonResponse
    {
        return $this->successResponse($service->overview(), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/fx-hedging/account-mappings', operationId: 'fxHedgingAccountMappingsSave', summary: 'Map posting roles to ledger accounts', security: self::SECURITY, tags: ['FX Hedging'], responses: [new OA\Response(response: 200, description: 'Mappings')])]
    public function saveMappings(SaveAccountMappingsRequest $request, AccountMappingService $service): JsonResponse
    {
        /** @var list<array{role: string, account_id: string}> $mappings */
        $mappings = (array) $request->validated('mappings');
        $service->save($mappings, $this->userId());

        return $this->successResponse($service->overview(), $this->message('mappings_saved'));
    }
}
