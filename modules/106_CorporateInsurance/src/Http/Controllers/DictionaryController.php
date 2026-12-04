<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\CorporateInsurance\Application\Services\InsuranceDictionary;
use Modules\CorporateInsurance\Http\Controllers\Concerns\InteractsWithInsurance;
use Modules\CorporateInsurance\Models\CorporatePolicy;
use OpenApi\Attributes as OA;

/**
 * Texts (it, de, fr, en) and catalogues of the module: the frontend keeps no text of its own.
 */
final class DictionaryController extends Controller
{
    use ApiResponse;
    use InteractsWithInsurance;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/corporate-insurance/dictionaries', operationId: 'corporateInsuranceDictionaries', summary: 'Labels, enumerations, fiscal presets and alert thresholds of the corporate insurance module', security: self::SECURITY, tags: ['CorporateInsurance'], responses: [new OA\Response(response: 200, description: 'Dictionaries')])]
    public function dictionaries(InsuranceDictionary $dictionary): JsonResponse
    {
        Gate::authorize('viewAny', CorporatePolicy::class);

        $locale = $dictionary->language((string) app()->getLocale());

        return $this->successResponse(['locale' => $locale, 'texts' => $dictionary->texts($locale), 'catalogs' => $dictionary->catalogs($locale)], $this->message('loaded'));
    }
}
