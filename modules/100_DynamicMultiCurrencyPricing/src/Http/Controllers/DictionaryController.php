<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\DynamicMultiCurrencyPricing\Application\Services\FxSpotRateProvider;
use Modules\DynamicMultiCurrencyPricing\Application\Services\QuoteFxClauseResolver;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\BreachDirection;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\CorridorStatus;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\FxSource;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\MarginAlertStatus;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\MarginDocumentType;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\MarginLineStatus;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\PegSourceType;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\PricingCurrency;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\ProposalStatus;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\RoundingDirection;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\RoundingStrategy;
use Modules\DynamicMultiCurrencyPricing\Domain\Exceptions\FxPricingException;
use Modules\DynamicMultiCurrencyPricing\Http\Controllers\Concerns\InteractsWithFxPricing;
use Modules\DynamicMultiCurrencyPricing\Models\CurrencyPriceList;
use Modules\DynamicMultiCurrencyPricing\Models\MarginGuardAlert;
use OpenApi\Attributes as OA;

/**
 * Enumerations, defaults and permissions the screens need, and the spot rate lookup of a currency pair.
 */
final class DictionaryController extends Controller
{
    use ApiResponse;
    use InteractsWithFxPricing;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/fx-pricing/dictionary', operationId: 'fxPricingDictionary', summary: 'Enumerations, defaults and the permissions of the caller for the multi-currency pricing screens', security: self::SECURITY, tags: ['FX Pricing'], responses: [new OA\Response(response: 200, description: 'Dictionary')])]
    public function dictionary(TenantContext $tenants): JsonResponse
    {
        Gate::authorize('viewAny', CurrencyPriceList::class);

        $tenantId = $tenants->getTenantId();
        $company = $tenantId === null ? null : Tenant::query()->whereKey($tenantId)->value('default_currency');

        return $this->successResponse([
            'enums' => [
                'currencies' => PricingCurrency::values(),
                'peg_sources' => PegSourceType::values(),
                'fx_sources' => FxSource::values(),
                'rounding_strategies' => RoundingStrategy::values(),
                'rounding_directions' => RoundingDirection::values(),
                'corridor_statuses' => CorridorStatus::values(),
                'breach_directions' => BreachDirection::values(),
                'proposal_statuses' => ProposalStatus::values(),
                'margin_document_types' => MarginDocumentType::values(),
                'margin_alert_statuses' => MarginAlertStatus::values(),
                'margin_line_statuses' => MarginLineStatus::values(),
            ],
            'defaults' => [
                'corridor_tolerance_pct' => (string) config('fx_pricing.default_corridor_tolerance_pct'),
                'breach_days_threshold' => (int) config('fx_pricing.default_breach_days_threshold'),
                'min_margin_percentage' => (string) config('fx_pricing.default_min_margin_percentage'),
                'override_reason_min_length' => (int) config('fx_pricing.override_reason_min_length'),
                'clause_template_key' => QuoteFxClauseResolver::STANDARD_TEMPLATE,
            ],
            'company_currency' => strtoupper((string) ($company ?: 'EUR')),
            'permissions' => [
                'approve_margin_override' => $this->canApprove(),
            ],
        ], $this->message('shown'));
    }

    #[OA\Get(path: '/api/v1/fx-pricing/spot-rate', operationId: 'fxPricingSpotRate', summary: 'Latest spot rate of a currency pair from the FX source of the platform rate table', security: self::SECURITY, tags: ['FX Pricing'], parameters: [new OA\Parameter(name: 'from', in: 'query', required: true, schema: new OA\Schema(type: 'string')), new OA\Parameter(name: 'to', in: 'query', required: true, schema: new OA\Schema(type: 'string')), new OA\Parameter(name: 'source', in: 'query', required: false, schema: new OA\Schema(type: 'string'))], responses: [new OA\Response(response: 200, description: 'Spot rate'), new OA\Response(response: 404, description: 'No recent rate')])]
    public function spotRate(FxSpotRateProvider $rates): JsonResponse
    {
        Gate::authorize('viewAny', CurrencyPriceList::class);

        $from = strtoupper((string) request()->query('from'));
        $to = strtoupper((string) request()->query('to'));
        $source = FxSource::tryFrom((string) request()->query('source'));

        if (! in_array($from, PricingCurrency::values(), true) || ! in_array($to, PricingCurrency::values(), true)) {
            throw FxPricingException::because('currency_unsupported', ['from' => $from, 'to' => $to]);
        }

        $spot = $rates->freshSpot($from, $to, $source === null ? null : [$source]);

        if ($spot === null) {
            throw FxPricingException::because('fx_rate_unavailable', ['pair' => $from.'/'.$to], 404);
        }

        return $this->successResponse($spot->toArray(), $this->message('shown'));
    }

    private function canApprove(): bool
    {
        $user = request()->user();

        return $user instanceof User && Gate::forUser($user)->allows('approveMarginOverride', MarginGuardAlert::class);
    }
}
