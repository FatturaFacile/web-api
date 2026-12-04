<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Response;
use InvalidArgumentException;
use Modules\Platform\Localization\Customizer\Application\Commands\DeleteTenantTranslationOverrideCommand;
use Modules\Platform\Localization\Customizer\Application\Commands\DeleteTenantTranslationOverrideHandler;
use Modules\Platform\Localization\Customizer\Application\Commands\ImportTenantTranslationOverridesCommand;
use Modules\Platform\Localization\Customizer\Application\Commands\ImportTenantTranslationOverridesHandler;
use Modules\Platform\Localization\Customizer\Application\Commands\UpsertTenantTranslationOverrideCommand;
use Modules\Platform\Localization\Customizer\Application\Commands\UpsertTenantTranslationOverrideHandler;
use Modules\Platform\Localization\Customizer\Application\Queries\ListDictionaryEntriesHandler;
use Modules\Platform\Localization\Customizer\Application\Queries\ListDictionaryEntriesQuery;
use Modules\Platform\Localization\Customizer\Domain\Enums\CustomizerLocale;
use Modules\Platform\Localization\Customizer\Domain\Exceptions\InvalidImportException;
use Modules\Platform\Localization\Customizer\Domain\Exceptions\InvalidOverrideException;
use Modules\Platform\Localization\Customizer\Domain\Exceptions\OverrideBatchRejectedException;
use Modules\Platform\Localization\Customizer\Http\Requests\DeleteOverridesRequest;
use Modules\Platform\Localization\Customizer\Http\Requests\ExportOverridesRequest;
use Modules\Platform\Localization\Customizer\Http\Requests\ImportOverridesRequest;
use Modules\Platform\Localization\Customizer\Http\Requests\ListEntriesRequest;
use Modules\Platform\Localization\Customizer\Http\Requests\UpsertOverridesRequest;
use Modules\Platform\Localization\Customizer\Http\Resources\DictionaryEntryResource;
use Modules\Platform\Localization\Customizer\Infrastructure\Exchange\OverrideExporter;
use Modules\Platform\Localization\Customizer\Infrastructure\Exchange\OverrideImportParser;
use Modules\Platform\Localization\Http\Controllers\RespondsWithEnvelope;
use OpenApi\Attributes as OA;

/**
 * The terminology management of a company: dictionary explorer, batch override upsert, reset to the system default, import and
 * export, and the connection settings of the live channel. Owners, administrators and ERP consultants only.
 */
final class CustomizerAdminController extends Controller
{
    use RespondsWithEnvelope;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(
        path: '/api/v1/i18n/admin/entries',
        operationId: 'listI18nAdminEntries',
        description: 'The keys of the dictionary with the five locales side by side: system text, tenant text, effective text and origin (override, preset, system), the module scope, the fiscal protection and the placeholders. Filters: search (key, system text or custom text), key (exact), module_scope, locale, overridden_only, fiscal_protected.',
        summary: 'Dictionary explorer',
        security: self::SECURITY,
        tags: ['Localization'],
        responses: [
            new OA\Response(response: 200, description: 'A page of entries'),
            new OA\Response(ref: '#/components/responses/LocalizationUnauthenticated', response: 401),
            new OA\Response(ref: '#/components/responses/LocalizationForbidden', response: 403),
        ]
    )]
    public function entries(ListEntriesRequest $request, ListDictionaryEntriesHandler $handler): JsonResponse
    {
        $page = $handler(new ListDictionaryEntriesQuery(
            $this->tenantId(),
            $request->filled('search') ? (string) $request->validated('search') : null,
            $request->filled('key') ? (string) $request->validated('key') : null,
            $request->filled('module_scope') ? (string) $request->validated('module_scope') : null,
            CustomizerLocale::tryFromLoose($request->validated('locale')),
            $request->flag('overridden_only'),
            $request->flag('fiscal_protected'),
            (int) $request->validated('page', 1),
            (int) $request->validated('per_page', 50),
        ));

        return $this->envelope(
            array_map(static fn (array $row): array => (new DictionaryEntryResource($row))->resolve($request), $page['rows']),
            __('i18n_customizer.messages.entries'),
            ['total' => $page['total'], 'current_page' => $page['current_page'], 'per_page' => $page['per_page'], 'last_page' => $page['last_page'], 'modules' => $page['modules'], 'locales' => CustomizerLocale::values()],
        );
    }

    #[OA\Put(
        path: '/api/v1/i18n/admin/overrides',
        operationId: 'upsertI18nOverrides',
        description: 'Saves overrides across one or several locales in one transaction. Every text must keep the placeholders of the system text ({{name}}, {name}, {0}, ICU plural and select). A statutory text (HARD_BLOCK) answers 403; a fiscal label (WARN_UI_ONLY) needs acknowledge_fiscal_warning=true. On success the dictionary caches are invalidated and the tenant channel receives translations.updated.',
        summary: 'Batch upsert tenant translation overrides',
        security: self::SECURITY,
        tags: ['Localization'],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(required: ['overrides'], properties: [
            new OA\Property(property: 'overrides', type: 'array', items: new OA\Items(required: ['resource_key', 'locale_code', 'value'], properties: [
                new OA\Property(property: 'resource_key', type: 'string', example: 'invoicing.fields.project_reference'),
                new OA\Property(property: 'locale_code', type: 'string', example: 'de-CH'),
                new OA\Property(property: 'value', type: 'string'),
            ], type: 'object')),
            new OA\Property(property: 'acknowledge_fiscal_warning', type: 'boolean'),
        ])),
        responses: [
            new OA\Response(response: 200, description: 'Saved'),
            new OA\Response(ref: '#/components/responses/LocalizationUnauthenticated', response: 401),
            new OA\Response(ref: '#/components/responses/LocalizationForbidden', response: 403),
            new OA\Response(ref: '#/components/responses/LocalizationUnprocessable', response: 422),
        ]
    )]
    public function upsert(UpsertOverridesRequest $request, UpsertTenantTranslationOverrideHandler $handler): JsonResponse
    {
        try {
            $result = $handler(new UpsertTenantTranslationOverrideCommand($this->tenantId(), $this->userId($request), $request->overrides(), $request->flag('acknowledge_fiscal_warning')));
        } catch (OverrideBatchRejectedException $exception) {
            return $this->rejection($exception);
        } catch (InvalidOverrideException $exception) {
            return $this->problem(422, __('i18n_customizer.errors.invalid_override_title'), __('i18n_customizer.errors.unsupported_locale', ['locale' => $exception->locale]), ['key' => $exception->key]);
        }

        return $this->envelope($result, __('i18n_customizer.messages.saved'), ['saved' => $result['saved'], 'reset' => $result['reset']]);
    }

    #[OA\Delete(
        path: '/api/v1/i18n/admin/overrides',
        operationId: 'resetI18nOverrides',
        description: 'Resets to the system default: the given keys (for the given locales, or all), a whole module scope (module_scope), or every override of the company (all=true).',
        summary: 'Reset tenant translation overrides',
        security: self::SECURITY,
        tags: ['Localization'],
        responses: [
            new OA\Response(response: 200, description: 'Reset'),
            new OA\Response(ref: '#/components/responses/LocalizationUnauthenticated', response: 401),
            new OA\Response(ref: '#/components/responses/LocalizationForbidden', response: 403),
            new OA\Response(ref: '#/components/responses/LocalizationUnprocessable', response: 422),
        ]
    )]
    public function destroy(DeleteOverridesRequest $request, DeleteTenantTranslationOverrideHandler $handler): JsonResponse
    {
        try {
            $result = $handler(new DeleteTenantTranslationOverrideCommand(
                $this->tenantId(),
                $request->keys(),
                $request->localeFilter(),
                $request->filled('module_scope') ? (string) $request->validated('module_scope') : null,
                $request->flag('all'),
            ));
        } catch (InvalidArgumentException) {
            return $this->problem(422, __('i18n_customizer.errors.invalid_override_title'), __('i18n_customizer.validation.reset_scope'));
        }

        return $this->envelope($result, __('i18n_customizer.messages.reset'), ['deleted' => $result['deleted']]);
    }

    #[OA\Get(
        path: '/api/v1/i18n/admin/export',
        operationId: 'exportI18nOverrides',
        description: 'Exports the overrides of the company (or, with scope=all, the whole dictionary) as JSON, XLIFF 1.2 / 2.0 (source = system default, target = company text) or CSV (UTF-8 with BOM). Also served at /api/v1/i18n/overrides/export.',
        summary: 'Export translations',
        security: self::SECURITY,
        tags: ['Localization'],
        parameters: [
            new OA\Parameter(name: 'format', in: 'query', required: true, schema: new OA\Schema(type: 'string', enum: ['json', 'xliff', 'csv'])),
            new OA\Parameter(name: 'locale', in: 'query', required: false, schema: new OA\Schema(type: 'string')),
            new OA\Parameter(name: 'module', in: 'query', required: false, schema: new OA\Schema(type: 'string')),
            new OA\Parameter(name: 'scope', in: 'query', required: false, schema: new OA\Schema(type: 'string', enum: ['overrides', 'all'])),
            new OA\Parameter(name: 'xliff_version', in: 'query', required: false, schema: new OA\Schema(type: 'string', enum: ['1.2', '2.0'])),
        ],
        responses: [
            new OA\Response(response: 200, description: 'The file'),
            new OA\Response(ref: '#/components/responses/LocalizationForbidden', response: 403),
            new OA\Response(ref: '#/components/responses/LocalizationUnprocessable', response: 422),
        ]
    )]
    public function export(ExportOverridesRequest $request, OverrideExporter $exporter): Response
    {
        $file = $exporter->export(
            $this->tenantId(),
            (string) $request->validated('format'),
            CustomizerLocale::tryFromLoose($request->validated('locale')),
            $request->filled('module') ? (string) $request->validated('module') : null,
            (string) $request->validated('scope', 'overrides'),
            (string) $request->validated('xliff_version', '1.2'),
        );

        return response($file['content'], 200, [
            'Content-Type' => $file['mime'],
            'Content-Disposition' => 'attachment; filename="'.$file['filename'].'"',
            'X-Export-Rows' => (string) $file['rows'],
            'Cache-Control' => 'private, no-store',
        ]);
    }

    #[OA\Post(
        path: '/api/v1/i18n/admin/import',
        operationId: 'importI18nOverrides',
        description: 'Imports a JSON, XLIFF or CSV file of overrides. Every row passes the placeholder validator and the fiscal protection. dry_run=true (default) writes nothing and returns the valid rows, the warnings and the rejected rows with their reasons; dry_run=false commits the valid rows atomically. Also served at /api/v1/i18n/overrides/import.',
        summary: 'Import translations',
        security: self::SECURITY,
        tags: ['Localization'],
        requestBody: new OA\RequestBody(required: true, content: new OA\MediaType(mediaType: 'multipart/form-data', schema: new OA\Schema(required: ['file'], properties: [
            new OA\Property(property: 'file', type: 'string', format: 'binary'),
            new OA\Property(property: 'format', type: 'string', enum: ['json', 'xliff', 'csv']),
            new OA\Property(property: 'dry_run', type: 'boolean'),
            new OA\Property(property: 'acknowledge_fiscal_warning', type: 'boolean'),
        ]))),
        responses: [
            new OA\Response(response: 200, description: 'The import report'),
            new OA\Response(ref: '#/components/responses/LocalizationForbidden', response: 403),
            new OA\Response(ref: '#/components/responses/LocalizationUnprocessable', response: 422),
        ]
    )]
    public function import(ImportOverridesRequest $request, OverrideImportParser $parser, ImportTenantTranslationOverridesHandler $handler): JsonResponse
    {
        $file = $request->file('file');
        $content = $file === null ? false : file_get_contents($file->getRealPath());

        if ($content === false) {
            return $this->problem(422, __('i18n_customizer.errors.import_invalid_title'), __('i18n_customizer.errors.import_unreadable'));
        }

        try {
            $rows = $parser->parse($request->fileFormat(), $content);
            $report = $handler(new ImportTenantTranslationOverridesCommand(
                $this->tenantId(),
                $this->userId($request),
                $rows,
                $request->flag('dry_run', true),
                $request->flag('acknowledge_fiscal_warning'),
                $request->flag('strict'),
            ));
        } catch (InvalidImportException $exception) {
            return $this->problem(422, __('i18n_customizer.errors.import_invalid_title'), __('i18n_customizer.errors.import_invalid', ['reason' => $exception->reason]), ['reason' => $exception->reason]);
        } catch (OverrideBatchRejectedException $exception) {
            return $this->rejection($exception);
        }

        return $this->envelope($report, $report['dry_run'] ? __('i18n_customizer.messages.import_preview') : __('i18n_customizer.messages.import_committed'), $report['summary']);
    }

    #[OA\Get(
        path: '/api/v1/i18n/realtime',
        operationId: 'getI18nRealtime',
        description: 'Connection parameters of the WebSocket server and the private channel tenant.{tenantId}.translations on which translations.updated is pushed after every change of the texts of the company. `enabled` is false when broadcasting is not configured.',
        summary: 'Live translation channel settings',
        security: self::SECURITY,
        tags: ['Localization'],
        responses: [
            new OA\Response(response: 200, description: 'Realtime settings'),
            new OA\Response(ref: '#/components/responses/LocalizationUnauthenticated', response: 401),
        ]
    )]
    public function realtime(): JsonResponse
    {
        $connection = (array) config('broadcasting.connections.reverb');
        $options = (array) ($connection['options'] ?? []);
        $enabled = config('broadcasting.default') === 'reverb' && ! empty($connection['key']) && ! empty($options['host']);

        return response()->json(['data' => [
            'enabled' => $enabled,
            'key' => $enabled ? $connection['key'] : null,
            'host' => $enabled ? $options['host'] : null,
            'port' => $enabled ? (int) ($options['port'] ?? 443) : null,
            'scheme' => $enabled ? ($options['scheme'] ?? 'https') : null,
            'channel' => 'tenant.'.$this->tenantId().'.translations',
            'event' => 'translations.updated',
            'auth_endpoint' => '/api/v1/broadcasting/auth',
        ]]);
    }

    private function rejection(OverrideBatchRejectedException $exception): JsonResponse
    {
        $fiscal = $exception->isFiscalBlock();

        return $this->problem(
            $fiscal ? 403 : 422,
            $fiscal ? __('i18n_customizer.errors.fiscal_protected_title') : __('i18n_customizer.errors.rejected_title'),
            $fiscal ? __('i18n_customizer.errors.fiscal_protected') : __('i18n_customizer.errors.rejected', ['count' => count($exception->rejected)]),
            ['rejected' => $exception->rejected],
        );
    }

    private function userId(Request $request): ?string
    {
        $id = $request->user()?->getAuthIdentifier();

        return $id === null ? null : (string) $id;
    }
}
