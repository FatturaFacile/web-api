<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Models\User;
use App\Services\Tenancy\PublicTenantResolver;
use Illuminate\Http\Response;
use Modules\Platform\Localization\Application\Queries\GetDictionaryHandler;
use Modules\Platform\Localization\Application\Queries\GetDictionaryQuery;
use Modules\Platform\Localization\Customizer\Application\Data\BundleData;
use Modules\Platform\Localization\Customizer\Application\Queries\GetMergedTenantTranslationBundleHandler;
use Modules\Platform\Localization\Customizer\Application\Queries\GetMergedTenantTranslationBundleQuery;
use Modules\Platform\Localization\Customizer\Domain\Enums\CustomizerLocale;
use Modules\Platform\Localization\Customizer\Http\Requests\BundleRequest;
use Modules\Platform\Localization\Customizer\Http\Resources\BundleResource;
use Modules\Platform\Localization\Domain\ValueObjects\Locale;
use Modules\Platform\Localization\Http\Controllers\RespondsWithEnvelope;
use Modules\Platform\Localization\Infrastructure\Policies\TranslationPolicy;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response as SymfonyResponse;

/**
 * The merged translation bundle of a locale (system dictionary, vertical presets, tenant overrides, fallback chain) for the Web,
 * WPF and Mobile clients: ETag with 304, delta sync for the offline SQLite stores, and the metadata mode of the administrators.
 */
final class BundleController extends Controller
{
    use RespondsWithEnvelope;

    #[OA\Get(
        path: '/api/v1/i18n/bundles/{locale}',
        operationId: 'getI18nBundle',
        description: 'The flat dictionary of a locale for the tenant of the signed-in member (system texts only for guests). The ETag header is the version hash; If-None-Match with that hash answers 304. since_version or since_timestamp return {added, updated, deleted, current_version_hash} for the offline clients (full_resync_required when the version is unknown or the system dictionary changed). include_metadata=true (tenant administrators) adds the default and custom value, fiscal protection and placeholders of every customised or protected text. The response is compatible with gzip and brotli.',
        summary: 'Get the merged translation bundle of a locale',
        tags: ['Localization'],
        parameters: [
            new OA\Parameter(name: 'locale', in: 'path', required: true, description: 'it-CH, it-IT, de-CH, fr-CH or en-US', schema: new OA\Schema(type: 'string', enum: ['it-CH', 'it-IT', 'de-CH', 'fr-CH', 'en-US'])),
            new OA\Parameter(name: 'since_version', in: 'query', required: false, description: 'Version hash the client holds (delta sync)', schema: new OA\Schema(type: 'string')),
            new OA\Parameter(name: 'since_timestamp', in: 'query', required: false, description: 'Unix time or ISO 8601 date of the last sync (delta sync)', schema: new OA\Schema(type: 'string')),
            new OA\Parameter(name: 'include_metadata', in: 'query', required: false, schema: new OA\Schema(type: 'boolean')),
            new OA\Parameter(name: 'If-None-Match', in: 'header', required: false, schema: new OA\Schema(type: 'string')),
            new OA\Parameter(name: 'X-Tenant-Id', in: 'header', required: false, description: 'Tenant UUID; honoured only for a signed-in member of that tenant', schema: new OA\Schema(type: 'string', format: 'uuid')),
        ],
        responses: [
            new OA\Response(response: 200, description: 'The bundle', headers: [new OA\Header(header: 'ETag', description: 'Quoted version hash', schema: new OA\Schema(type: 'string'))]),
            new OA\Response(response: 304, description: 'The client bundle is current'),
            new OA\Response(ref: '#/components/responses/LocalizationForbidden', response: 403),
            new OA\Response(response: 404, description: 'Unknown locale'),
        ]
    )]
    public function show(BundleRequest $request, string $locale, PublicTenantResolver $tenants, GetMergedTenantTranslationBundleHandler $handler): SymfonyResponse
    {
        $code = CustomizerLocale::tryFromLoose($locale);
        $plain = $code instanceof CustomizerLocale ? null : Locale::tryFrom($locale);
        $tenantId = $tenants->resolve($request);

        if ($plain instanceof Locale && ! $plain->isRegional() && ! $request->includeMetadata()) {
            // A plain language (it, de, fr) has no customizer layer of its own: the dictionary of the engine, same ETag contract
            // (a delta anchor is ignored: the answer is always the whole dictionary).
            $dictionary = app(GetDictionaryHandler::class)(new GetDictionaryQuery($tenantId, $plain));
            $bundle = new BundleData($dictionary->locale, $dictionary->versionHash, $dictionary->entries);

            return $this->bundleResponse($request, $bundle, $tenantId);
        }

        if (! $code instanceof CustomizerLocale) {
            return $this->problem(404, __('i18n_customizer.errors.unknown_locale_title'), __('i18n_customizer.errors.unknown_locale', ['locale' => $locale]));
        }

        if ($request->includeMetadata()) {
            $user = $request->user() ?? $request->user('sanctum');

            if (! $user instanceof User || $tenantId === null || ! app(TranslationPolicy::class)->update($user, $tenantId)) {
                return $this->problem(403, __('i18n_customizer.errors.metadata_forbidden_title'), __('i18n_customizer.errors.metadata_forbidden'));
            }
        }

        $bundle = $handler(new GetMergedTenantTranslationBundleQuery($tenantId, $code, $request->sinceVersion(), $request->sinceTimestamp(), $request->includeMetadata()));

        return $this->bundleResponse($request, $bundle, $tenantId);
    }

    private function bundleResponse(BundleRequest $request, BundleData $bundle, ?string $tenantId): SymfonyResponse
    {
        $headers = [
            'ETag' => $bundle->etag(),
            'Cache-Control' => $tenantId === null ? 'public, max-age=300, stale-while-revalidate=60' : 'private, no-cache',
            'Vary' => 'Authorization, X-Tenant-Id, Accept-Encoding',
        ];

        if ($request->includeMetadata()) {
            $headers['Cache-Control'] = 'private, no-store';
        } elseif ($bundle->matches($request->header('If-None-Match'))) {
            return new Response('', SymfonyResponse::HTTP_NOT_MODIFIED, $headers);
        }

        return $this->envelope((new BundleResource($bundle))->resolve($request), __('i18n_customizer.messages.bundle'), ['entries' => count($bundle->entries)])->withHeaders($headers);
    }
}
