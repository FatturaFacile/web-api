<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\PublicAdministration\Application\Queries\NsoOrderQueries;
use Modules\PublicAdministration\Application\Services\PaDictionary;
use Modules\PublicAdministration\Domain\Enums\CigExemptionReason;
use Modules\PublicAdministration\Domain\Enums\NsoCycle;
use Modules\PublicAdministration\Domain\Enums\NsoMatchStatus;
use Modules\PublicAdministration\Domain\Enums\NsoOrderStatus;
use Modules\PublicAdministration\Domain\Enums\NsoResponseAction;
use Modules\PublicAdministration\Domain\Enums\PaReferenceBlock;
use Modules\PublicAdministration\Domain\Services\SplitPaymentPolicy;
use Modules\PublicAdministration\Http\Controllers\Concerns\InteractsWithPublicAdministration;
use Modules\PublicAdministration\Models\NsoOrder;
use OpenApi\Attributes as OA;

/**
 * The dictionary of the feature (every text of the PA group of the translation store in the language of the request, plus the catalogues of codes) and the
 * counters of the NSO orders. The frontend keeps no text of its own.
 */
final class DictionaryController extends Controller
{
    use ApiResponse;
    use InteractsWithPublicAdministration;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/public-administration/dictionary', operationId: 'publicAdministrationDictionary', summary: 'Texts (it, de, fr, en) and catalogues of the public administration, CIG / CUP and NSO features', security: self::SECURITY, tags: ['Public administration'], responses: [new OA\Response(response: 200, description: 'Dictionary')])]
    public function dictionary(PaDictionary $dictionary): JsonResponse
    {
        Gate::authorize('viewAny', NsoOrder::class);

        $locale = $dictionary->language((string) app()->getLocale());

        return $this->successResponse([
            'locale' => $locale,
            'texts' => $dictionary->texts($locale),
            'catalogs' => [
                'cig_exemption_reasons' => CigExemptionReason::values(),
                'reference_blocks' => PaReferenceBlock::values(),
                'nso_statuses' => NsoOrderStatus::values(),
                'nso_cycles' => NsoCycle::values(),
                'nso_match_statuses' => NsoMatchStatus::values(),
                'nso_actions' => NsoResponseAction::values(),
                'split_payment_exemptions' => [SplitPaymentPolicy::REVERSE_CHARGE, SplitPaymentPolicy::NO_VAT, SplitPaymentPolicy::WITHHOLDING, SplitPaymentPolicy::REGISTRY_EXCLUDED],
                'patterns' => ['cig' => '^[0-9A-Za-z]{10}$', 'cup' => '^[A-Za-z][0-9A-Za-z]{14}$', 'ipa' => '^[0-9A-Za-z]{6}$'],
            ],
        ], $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/public-administration/nso/summary', operationId: 'publicAdministrationNsoSummary', summary: 'Counters of the NSO orders by status', security: self::SECURITY, tags: ['Public administration'], responses: [new OA\Response(response: 200, description: 'Summary')])]
    public function summary(NsoOrderQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', NsoOrder::class);

        return $this->successResponse($queries->summary(), $this->message('loaded'));
    }
}
