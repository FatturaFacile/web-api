<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\NutritionPractice\Application\Queries\NutritionQueries;
use Modules\NutritionPractice\Application\Services\NutritionCatalog;
use Modules\NutritionPractice\Application\Services\NutritionDictionary;
use Modules\NutritionPractice\Http\Controllers\Concerns\InteractsWithNutrition;
use Modules\NutritionPractice\Models\NutritionRecord;
use OpenApi\Attributes as OA;

/**
 * The dictionary of the vertical (every text of the NUTRITION group of the translation store in the language of the request, plus the catalogues of
 * codes) and the dashboard of the practice. The frontend keeps no text of its own.
 */
final class DictionaryController extends Controller
{
    use ApiResponse;
    use InteractsWithNutrition;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/verticals/nutrition/dictionary', operationId: 'nutritionVerticalDictionary', summary: 'Texts (it, de, fr, en) and catalogues of the nutrition practice vertical', security: self::SECURITY, tags: ['Nutrition'], responses: [new OA\Response(response: 200, description: 'Dictionary')])]
    #[OA\Get(path: '/api/v1/nutrition/dictionary', operationId: 'nutritionVerticalDictionaryAlias', summary: 'Same dictionary under the module prefix', security: self::SECURITY, tags: ['Nutrition'], responses: [new OA\Response(response: 200, description: 'Dictionary')])]
    public function dictionary(NutritionCatalog $catalog, NutritionDictionary $dictionary): JsonResponse
    {
        Gate::authorize('viewAny', NutritionRecord::class);

        $locale = $dictionary->language((string) app()->getLocale());

        return $this->successResponse(['locale' => $locale, 'texts' => $dictionary->texts($locale), 'catalogs' => $catalog->catalogs()], $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/nutrition/dashboard', operationId: 'nutritionDashboard', summary: 'Practice dashboard: active patients, follow-ups due, unreviewed diary entries, expiring packages', security: self::SECURITY, tags: ['Nutrition'], responses: [new OA\Response(response: 200, description: 'Dashboard')])]
    public function dashboard(NutritionQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', NutritionRecord::class);

        return $this->successResponse($queries->dashboard(), $this->message('loaded'));
    }
}
