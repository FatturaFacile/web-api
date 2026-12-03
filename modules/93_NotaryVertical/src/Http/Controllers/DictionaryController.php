<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\NotaryVertical\Application\Services\NotaryCatalog;
use Modules\NotaryVertical\Application\Services\NotaryDictionary;
use Modules\NotaryVertical\Http\Controllers\Concerns\InteractsWithNotary;
use Modules\NotaryVertical\Models\DeedDossier;
use OpenApi\Attributes as OA;

/**
 * The dictionary of the vertical: every text (labels, enum labels, messages, errors) of the NOTARY group of the translation store in the language of
 * the request, plus the catalogues with the codes the texts belong to. The frontend keeps no text of its own.
 */
final class DictionaryController extends Controller
{
    use ApiResponse;
    use InteractsWithNotary;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/verticals/notary/dictionary', operationId: 'notaryVerticalDictionary', summary: 'Texts (it, de, fr, en) and catalogues of the notary vertical', security: self::SECURITY, tags: ['Notary'], responses: [new OA\Response(response: 200, description: 'Dictionary')])]
    #[OA\Get(path: '/api/v1/notary/dictionary', operationId: 'notaryVerticalDictionaryAlias', summary: 'Same dictionary under the module prefix', security: self::SECURITY, tags: ['Notary'], responses: [new OA\Response(response: 200, description: 'Dictionary')])]
    public function dictionary(NotaryCatalog $catalog, NotaryDictionary $dictionary): JsonResponse
    {
        Gate::authorize('viewAny', DeedDossier::class);

        $locale = $dictionary->language((string) app()->getLocale());

        return $this->successResponse(['locale' => $locale, 'texts' => $dictionary->texts($locale), 'catalogs' => $catalog->catalogs()], $this->message('loaded'));
    }
}
