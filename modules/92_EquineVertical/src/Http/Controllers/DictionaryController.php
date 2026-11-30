<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\EquineVertical\Application\Services\EquineCatalog;
use Modules\EquineVertical\Application\Services\EquineDictionary;
use Modules\EquineVertical\Http\Controllers\Concerns\InteractsWithEquine;
use Modules\EquineVertical\Models\PatientDossier;
use OpenApi\Attributes as OA;

/**
 * The dictionary of the vertical: every text (labels, PPE checklists, DPA / FEI warnings, enum labels, messages) of the EQUINE group of the translation
 * store in the language of the request, plus the catalogues with the codes the texts belong to. The frontend keeps no text of its own.
 */
final class DictionaryController extends Controller
{
    use ApiResponse;
    use InteractsWithEquine;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/verticals/equine/dictionary', operationId: 'equineVerticalDictionary', summary: 'Texts (it, de, fr, en) and catalogues of the equine vertical', security: self::SECURITY, tags: ['Equine'], responses: [new OA\Response(response: 200, description: 'Dictionary')])]
    #[OA\Get(path: '/api/v1/equine/dictionary', operationId: 'equineVerticalDictionaryAlias', summary: 'Same dictionary under the module prefix', security: self::SECURITY, tags: ['Equine'], responses: [new OA\Response(response: 200, description: 'Dictionary')])]
    public function dictionary(EquineCatalog $catalog, EquineDictionary $dictionary): JsonResponse
    {
        Gate::authorize('viewAny', PatientDossier::class);

        $locale = $dictionary->language((string) app()->getLocale());

        return $this->successResponse(['locale' => $locale, 'texts' => $dictionary->texts($locale), 'catalogs' => $catalog->catalogs()], $this->message('loaded'));
    }
}
