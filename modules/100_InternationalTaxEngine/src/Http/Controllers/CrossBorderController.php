<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\InternationalTaxEngine\Application\Commands\ImportExchangeRatesCommand;
use Modules\InternationalTaxEngine\Application\Commands\ImportExchangeRatesHandler;
use Modules\InternationalTaxEngine\Application\Commands\SaveCompanyTaxSettingsCommand;
use Modules\InternationalTaxEngine\Application\Commands\SaveCompanyTaxSettingsHandler;
use Modules\InternationalTaxEngine\Application\Queries\GetCrossBorderSalesMapSummaryHandler;
use Modules\InternationalTaxEngine\Application\Queries\GetCrossBorderSalesMapSummaryQuery;
use Modules\InternationalTaxEngine\Application\Services\ThresholdTracker;
use Modules\InternationalTaxEngine\Http\Controllers\Concerns\InteractsWithTaxEngine;
use Modules\InternationalTaxEngine\Http\Requests\CrossBorderSummaryRequest;
use Modules\InternationalTaxEngine\Http\Requests\ImportExchangeRatesRequest;
use Modules\InternationalTaxEngine\Http\Requests\SaveCompanyTaxSettingsRequest;
use Modules\InternationalTaxEngine\Http\Resources\CompanyTaxSettingResource;
use Modules\InternationalTaxEngine\Models\CompanyTaxSetting;
use Modules\InternationalTaxEngine\Models\ExchangeRate;
use OpenApi\Attributes as OA;

/**
 * Cross-border dashboard: sales by destination country with the OSS and Swiss mail-order threshold gauges, the settings of the company (voluntary
 * regime elections) and the ECB reference rates.
 */
final class CrossBorderController extends Controller
{
    use ApiResponse;
    use InteractsWithTaxEngine;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/tax-engine/cross-border/summary', operationId: 'taxEngineCrossBorderSummary', summary: 'Cross-border revenue by country with the OSS and CH mail-order threshold progress', security: self::SECURITY, tags: ['Tax engine'], responses: [new OA\Response(response: 200, description: 'Summary')])]
    public function summary(CrossBorderSummaryRequest $request, GetCrossBorderSalesMapSummaryHandler $handler): JsonResponse
    {
        Gate::authorize('viewAny', CompanyTaxSetting::class);

        $year = (int) ($request->query('year') ?? CarbonImmutable::today()->year);
        $quarter = $request->query('quarter') === null ? null : (int) $request->query('quarter');

        return $this->successResponse($handler->handle(new GetCrossBorderSalesMapSummaryQuery($year, $quarter)), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/tax-engine/settings', operationId: 'taxEngineSettings', summary: 'Cross-border settings of the company', security: self::SECURITY, tags: ['Tax engine'], responses: [new OA\Response(response: 200, description: 'Settings')])]
    public function settings(ThresholdTracker $tracker): JsonResponse
    {
        Gate::authorize('viewAny', CompanyTaxSetting::class);

        return $this->successResponse(new CompanyTaxSettingResource($tracker->settings()), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/tax-engine/settings', operationId: 'taxEngineSettingsUpdate', summary: 'Change the cross-border settings (voluntary OSS and mail-order elections, VIES / UID status)', security: self::SECURITY, tags: ['Tax engine'], responses: [new OA\Response(response: 200, description: 'Settings saved')])]
    public function updateSettings(SaveCompanyTaxSettingsRequest $request, SaveCompanyTaxSettingsHandler $handler): JsonResponse
    {
        Gate::authorize('update', CompanyTaxSetting::class);

        return $this->successResponse(new CompanyTaxSettingResource($handler->handle(new SaveCompanyTaxSettingsCommand($request->validated()))), $this->message('settings_saved'));
    }

    #[OA\Post(path: '/api/v1/tax-engine/exchange-rates', operationId: 'taxEngineExchangeRatesImport', summary: 'Store ECB euro reference rates', security: self::SECURITY, tags: ['Tax engine'], responses: [new OA\Response(response: 201, description: 'Rates stored')])]
    public function importRates(ImportExchangeRatesRequest $request, ImportExchangeRatesHandler $handler): JsonResponse
    {
        Gate::authorize('create', ExchangeRate::class);

        /** @var list<array{rate_date: string, currency: string, rate_per_eur: string}> $rates */
        $rates = array_map(static fn (array $rate): array => [
            'rate_date' => (string) $rate['rate_date'],
            'currency' => (string) $rate['currency'],
            'rate_per_eur' => number_format((float) $rate['rate_per_eur'], 6, '.', ''),
        ], $request->validated('rates'));

        return $this->successResponse(['stored' => $handler->handle(new ImportExchangeRatesCommand($rates, $this->userId()))], $this->message('rates_stored'), 201);
    }
}
