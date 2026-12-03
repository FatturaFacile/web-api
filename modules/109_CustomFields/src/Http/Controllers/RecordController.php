<?php

declare(strict_types=1);

namespace Modules\CustomFields\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\CustomFields\Application\Services\CustomFieldPresenter;
use Modules\CustomFields\Application\Services\RecordExporter;
use Modules\CustomFields\Http\Controllers\Concerns\InteractsWithCustomFields;
use Modules\CustomFields\Http\Requests\ExportRecordsRequest;
use Modules\CustomFields\Http\Requests\SaveRecordCustomFieldsRequest;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\StreamedResponse;

/**
 * Custom field values of a record of any entity (customer, product, quote, invoice, delivery note) and the export of an entity with its custom fields.
 * The routes sit behind the module access rule of the entity (crm, inventory, invoicing), and the policy of the record decides on top.
 */
final class RecordController extends Controller
{
    use ApiResponse;
    use InteractsWithCustomFields;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/custom-fields/records/{entity}/{id}', operationId: 'customFieldRecordShow', summary: 'Custom field values (formulas computed, references resolved) of a record', security: self::SECURITY, tags: ['CustomFields'], responses: [new OA\Response(response: 200, description: 'Values')])]
    public function show(string $entity, string $id, CustomFieldPresenter $presenter): JsonResponse
    {
        $target = $this->entity($entity);
        $class = $target->modelClass();
        $record = $class::query()->findOrFail($id);
        $this->allow('view', $record);

        return $this->successResponse($presenter->present($target, $record), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/custom-fields/records/{entity}/{id}', operationId: 'customFieldRecordUpdate', summary: 'Set the custom field values of a record', security: self::SECURITY, tags: ['CustomFields'], responses: [new OA\Response(response: 200, description: 'Saved')])]
    public function update(SaveRecordCustomFieldsRequest $request, string $entity, string $id, CustomFieldPresenter $presenter): JsonResponse
    {
        $target = $this->entity($entity);
        $class = $target->modelClass();
        $record = $class::query()->findOrFail($id);
        $this->allow('update', $record);

        $record->setAttribute('custom_fields', (array) $request->validated('custom_fields'));
        $record->save();

        return $this->successResponse($presenter->present($target, $record->refresh()), $this->message('record_saved'));
    }

    #[OA\Get(path: '/api/v1/custom-fields/export/{entity}', operationId: 'customFieldRecordsExport', summary: 'CSV or Excel export of an entity with the selected columns and custom field filters', security: self::SECURITY, tags: ['CustomFields'], responses: [new OA\Response(response: 200, description: 'File')])]
    public function export(ExportRecordsRequest $request, string $entity, RecordExporter $exporter): StreamedResponse
    {
        $target = $this->entity($entity);
        $this->allow('viewAny', $target->modelClass());

        return $exporter->stream($target, $request->validated(), (array) ($request->validated('columns') ?? []), (string) ($request->validated('format') ?? 'csv'));
    }

    /**
     * The policy of the entity decides when it has one; the entities guarded only by their module access rule (the route) are not blocked here.
     */
    private function allow(string $ability, mixed $subject): void
    {
        if (Gate::getPolicyFor($subject) !== null) {
            Gate::authorize($ability, $subject);
        }
    }
}
