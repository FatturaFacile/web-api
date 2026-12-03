<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\BulkOperations\Domain\Enums\BulkUpdateMode;
use Modules\BulkOperations\Domain\Enums\DedupeStrategy;
use Modules\BulkOperations\Domain\Enums\UpdateMode;
use Modules\BulkOperations\Domain\Registry\BulkEntityDefinition;
use Modules\BulkOperations\Http\Requests\TemplateRequest;
use Modules\BulkOperations\Policies\BulkOperationsPolicy;
use Modules\BulkOperations\Services\Io\BulkTemplateGenerator;
use Modules\BulkOperations\Services\Io\SpreadsheetReader;
use Modules\BulkOperations\Services\Quality\QualityCatalog;
use Modules\BulkOperations\Services\Registry\BulkEntityRegistry;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\BinaryFileResponse;

/**
 * Entity registry of the bulk engine and the downloadable import templates.
 */
final class BulkEntityController extends Controller
{
    use ApiResponse;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(
        path: '/api/v1/bulk-operations/entities',
        operationId: 'bulkOperationsEntitiesIndex',
        summary: 'List the entities the bulk engine can import, export and update, with their fields and dedupe keys',
        security: self::SECURITY,
        tags: ['Bulk Operations'],
        responses: [new OA\Response(response: 200, description: 'Entity registry')]
    )]
    public function index(BulkEntityRegistry $registry): JsonResponse
    {
        Gate::authorize(BulkOperationsPolicy::ABILITY_ACCESS);

        return $this->successResponse([
            'entities' => array_values(array_map(static fn (BulkEntityDefinition $entity): array => $entity->toArray(), $registry->all())),
            'dedupe_strategies' => array_map(static fn (DedupeStrategy $strategy): string => $strategy->value, DedupeStrategy::cases()),
            'update_modes' => array_map(static fn (UpdateMode $mode): string => $mode->value, UpdateMode::cases()),
            'delimiters' => SpreadsheetReader::DELIMITERS,
            'encodings' => SpreadsheetReader::ENCODINGS,
            'normalizers' => array_map(static fn (string $code, array $types): array => ['code' => $code, 'applies_to' => $types], array_keys(QualityCatalog::Normalizers), array_values(QualityCatalog::Normalizers)),
            'bulk_update_modes' => array_map(static fn (BulkUpdateMode $mode): string => $mode->value, BulkUpdateMode::cases()),
        ], __('bulk_operations.entities_loaded'));
    }

    #[OA\Get(
        path: '/api/v1/bulk-operations/entities/{entity}/template',
        operationId: 'bulkOperationsTemplateDownload',
        summary: 'Download the CSV or XLSX import template of an entity (localized headers, hints and an example row)',
        security: self::SECURITY,
        tags: ['Bulk Operations'],
        responses: [new OA\Response(response: 200, description: 'Template file')]
    )]
    public function template(string $entity, TemplateRequest $request, BulkEntityRegistry $registry, BulkTemplateGenerator $generator): BinaryFileResponse
    {
        Gate::authorize(BulkOperationsPolicy::ABILITY_ACCESS);
        abort_unless($registry->has($entity) && $registry->get($entity)->importable, 404);

        $format = (string) $request->query('format', 'csv');
        $file = $generator->generate(
            $registry->get($entity),
            $format,
            (string) $request->query('delimiter', $format === 'csv' ? ';' : ','),
            $request->boolean('bom', true),
            $request->query('locale') !== null ? (string) $request->query('locale') : null,
        );

        return response()->download($file['path'], $file['file_name'], ['Content-Type' => $file['mime']])->deleteFileAfterSend(true);
    }
}
