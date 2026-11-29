<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Services\Tenancy\TenantContext;
use Database\Seeders\TranslationSeeder;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Gate;
use Modules\NotaryVertical\Application\Services\NotaryCatalog;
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

    public function __construct(private readonly TenantContext $tenantContext) {}

    #[OA\Get(path: '/api/v1/verticals/notary/dictionary', operationId: 'notaryVerticalDictionary', summary: 'Texts (it, de, fr, en) and catalogues of the notary vertical', security: self::SECURITY, tags: ['Notary'], responses: [new OA\Response(response: 200, description: 'Dictionary')])]
    #[OA\Get(path: '/api/v1/notary/dictionary', operationId: 'notaryVerticalDictionaryAlias', summary: 'Same dictionary under the module prefix', security: self::SECURITY, tags: ['Notary'], responses: [new OA\Response(response: 200, description: 'Dictionary')])]
    public function dictionary(NotaryCatalog $catalog): JsonResponse
    {
        Gate::authorize('viewAny', DeedDossier::class);

        $locale = strtolower(substr((string) app()->getLocale(), 0, 2));
        $locale = in_array($locale, TranslationSeeder::LOCALES, true) ? $locale : 'en';
        $tenantId = $this->tenantContext->getTenantId();

        // Global rows first, then the company overrides win.
        $rows = DB::table('translations')
            ->where('locale', $locale)
            ->where('group', 'NOTARY')
            ->where(static fn ($query) => $query->whereNull('tenant_id')->orWhere('tenant_id', $tenantId))
            ->orderByRaw('CASE WHEN tenant_id IS NULL THEN 0 ELSE 1 END')
            ->get(['key', 'value']);

        $texts = [];

        foreach ($rows as $row) {
            $texts[(string) $row->key] = (string) $row->value;
        }

        return $this->successResponse(['locale' => $locale, 'texts' => $texts, 'catalogs' => $catalog->catalogs()], $this->message('loaded'));
    }
}
