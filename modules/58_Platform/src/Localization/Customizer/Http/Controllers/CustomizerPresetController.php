<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\Platform\Localization\Customizer\Application\Commands\ApplyVerticalTerminologyPresetCommand;
use Modules\Platform\Localization\Customizer\Application\Commands\ApplyVerticalTerminologyPresetHandler;
use Modules\Platform\Localization\Customizer\Application\Commands\RollbackVerticalTerminologyPresetCommand;
use Modules\Platform\Localization\Customizer\Application\Commands\RollbackVerticalTerminologyPresetHandler;
use Modules\Platform\Localization\Customizer\Application\Queries\PresetCatalogHandler;
use Modules\Platform\Localization\Customizer\Domain\Enums\CustomizerLocale;
use Modules\Platform\Localization\Customizer\Domain\Exceptions\UnknownPresetException;
use Modules\Platform\Localization\Customizer\Http\Requests\PresetActionRequest;
use Modules\Platform\Localization\Customizer\Http\Resources\PresetResource;
use Modules\Platform\Localization\Http\Controllers\RespondsWithEnvelope;
use OpenApi\Attributes as OA;

/**
 * Vertical terminology presets (funeral, legal, real estate, construction): list, preview the diff, apply with or without
 * overwriting the manual customisations, and selective rollback.
 */
final class CustomizerPresetController extends Controller
{
    use RespondsWithEnvelope;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(
        path: '/api/v1/i18n/admin/presets',
        operationId: 'listI18nPresets',
        description: 'The vertical terminology presets with their state for the company: applied or not, the keys applied and skipped, and whether the preset changed since it was applied.',
        summary: 'List vertical terminology presets',
        security: self::SECURITY,
        tags: ['Localization'],
        responses: [
            new OA\Response(response: 200, description: 'The presets'),
            new OA\Response(ref: '#/components/responses/LocalizationUnauthenticated', response: 401),
            new OA\Response(ref: '#/components/responses/LocalizationForbidden', response: 403),
        ]
    )]
    public function index(PresetActionRequest $request, PresetCatalogHandler $catalog): JsonResponse
    {
        return $this->envelope(
            array_map(static fn (array $preset): array => (new PresetResource($preset))->resolve($request), $catalog->list($this->tenantId())),
            __('i18n_customizer.messages.presets'),
        );
    }

    #[OA\Get(
        path: '/api/v1/i18n/admin/presets/{presetCode}/preview',
        operationId: 'previewI18nPreset',
        description: 'The diff of applying a preset: per key the current text, the preset text and the status (will_apply, manual_override, unchanged, fiscal_protected, invalid_placeholders, unknown_key).',
        summary: 'Preview a terminology preset',
        security: self::SECURITY,
        tags: ['Localization'],
        parameters: [new OA\Parameter(name: 'presetCode', in: 'path', required: true, schema: new OA\Schema(type: 'string', example: 'FUNERAL_140'))],
        responses: [
            new OA\Response(response: 200, description: 'The diff'),
            new OA\Response(ref: '#/components/responses/LocalizationForbidden', response: 403),
            new OA\Response(response: 404, description: 'Unknown preset'),
        ]
    )]
    public function preview(PresetActionRequest $request, string $presetCode, PresetCatalogHandler $catalog): JsonResponse
    {
        try {
            $rows = $catalog->preview($this->tenantId(), $presetCode, CustomizerLocale::tryFromLoose($request->validated('locale')));
        } catch (UnknownPresetException $exception) {
            return $this->unknown($exception);
        }

        return $this->envelope($rows, __('i18n_customizer.messages.preset_preview'), ['count' => count($rows)]);
    }

    #[OA\Post(
        path: '/api/v1/i18n/admin/presets/{presetCode}/apply',
        operationId: 'applyI18nPreset',
        description: 'Applies a preset to the company. The texts customised by hand are kept unless overwrite_manual_overrides=true; statutory and fiscal-label texts are never changed by a preset. The applied keys are recorded for the selective rollback.',
        summary: 'Apply a terminology preset',
        security: self::SECURITY,
        tags: ['Localization'],
        parameters: [new OA\Parameter(name: 'presetCode', in: 'path', required: true, schema: new OA\Schema(type: 'string', example: 'LEGAL_157'))],
        requestBody: new OA\RequestBody(required: false, content: new OA\JsonContent(properties: [new OA\Property(property: 'overwrite_manual_overrides', type: 'boolean')])),
        responses: [
            new OA\Response(response: 200, description: 'Applied'),
            new OA\Response(ref: '#/components/responses/LocalizationForbidden', response: 403),
            new OA\Response(response: 404, description: 'Unknown preset'),
        ]
    )]
    public function apply(PresetActionRequest $request, string $presetCode, ApplyVerticalTerminologyPresetHandler $handler): JsonResponse
    {
        try {
            $result = $handler(new ApplyVerticalTerminologyPresetCommand($this->tenantId(), $this->userId($request), $presetCode, $request->flag('overwrite_manual_overrides')));
        } catch (UnknownPresetException $exception) {
            return $this->unknown($exception);
        }

        return $this->envelope($result, __('i18n_customizer.messages.preset_applied'), ['applied' => array_sum($result['applied']), 'skipped' => array_sum(array_map('count', $result['skipped']))]);
    }

    #[OA\Post(
        path: '/api/v1/i18n/admin/presets/{presetCode}/rollback',
        operationId: 'rollbackI18nPreset',
        description: 'Reverts the keys a preset supplied to the system text. The texts the company wrote by hand after applying the preset are kept; the texts an overwriting application removed come back unless the key was edited again.',
        summary: 'Roll back a terminology preset',
        security: self::SECURITY,
        tags: ['Localization'],
        parameters: [new OA\Parameter(name: 'presetCode', in: 'path', required: true, schema: new OA\Schema(type: 'string', example: 'LEGAL_157'))],
        responses: [
            new OA\Response(response: 200, description: 'Rolled back'),
            new OA\Response(ref: '#/components/responses/LocalizationForbidden', response: 403),
            new OA\Response(response: 404, description: 'Unknown preset, or not applied'),
        ]
    )]
    public function rollback(PresetActionRequest $request, string $presetCode, RollbackVerticalTerminologyPresetHandler $handler): JsonResponse
    {
        try {
            $result = $handler(new RollbackVerticalTerminologyPresetCommand($this->tenantId(), $this->userId($request), $presetCode));
        } catch (UnknownPresetException $exception) {
            return $this->unknown($exception);
        }

        return $this->envelope($result, __('i18n_customizer.messages.preset_rolled_back'), ['reverted' => array_sum($result['reverted']), 'restored' => array_sum($result['restored'])]);
    }

    private function unknown(UnknownPresetException $exception): JsonResponse
    {
        return $this->problem(404, __('i18n_customizer.errors.preset_not_found_title'), $exception->getMessage());
    }

    private function userId(Request $request): ?string
    {
        $id = $request->user()?->getAuthIdentifier();

        return $id === null ? null : (string) $id;
    }
}
