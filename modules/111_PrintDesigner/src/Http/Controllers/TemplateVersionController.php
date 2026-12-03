<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\PrintDesigner\Application\Commands\RollbackPrintTemplateVersionCommand;
use Modules\PrintDesigner\Application\Handlers\RollbackPrintTemplateVersionHandler;
use Modules\PrintDesigner\Application\Services\TemplateLifecycleService;
use Modules\PrintDesigner\Application\Services\TemplateValidationService;
use Modules\PrintDesigner\Application\Support\TemplateDraft;
use Modules\PrintDesigner\Http\Controllers\Concerns\InteractsWithPrintDesigner;
use Modules\PrintDesigner\Http\Requests\RollbackTemplateRequest;
use Modules\PrintDesigner\Http\Resources\TemplateDetailResource;
use Modules\PrintDesigner\Http\Resources\VersionResource;
use OpenApi\Attributes as OA;

/**
 * Immutable version history of a template and its one-click rollback.
 */
final class TemplateVersionController extends Controller
{
    use ApiResponse;
    use InteractsWithPrintDesigner;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/print-templates/{id}/versions', operationId: 'printTemplateVersionsIndex', summary: 'Version history of a template with the element level differences', security: self::SECURITY, tags: ['PrintDesigner'], responses: [new OA\Response(response: 200, description: 'Versions')])]
    public function index(string $id, TemplateLifecycleService $lifecycle): JsonResponse
    {
        $template = $lifecycle->find($id);
        Gate::authorize('view', $template);
        $versions = $template->versions()->get()->values();
        $history = [];

        foreach ($versions as $index => $version) {
            $history[] = new VersionResource($version, $versions[$index + 1]->layout_schema_json ?? null);
        }

        return $this->successResponse($history, $this->message('listed'));
    }

    #[OA\Get(path: '/api/v1/print-templates/{id}/versions/{versionNumber}', operationId: 'printTemplateVersionsShow', summary: 'A version with its layout snapshot', security: self::SECURITY, tags: ['PrintDesigner'], responses: [new OA\Response(response: 200, description: 'Version')])]
    public function show(string $id, int $versionNumber, TemplateLifecycleService $lifecycle): JsonResponse
    {
        $template = $lifecycle->find($id);
        Gate::authorize('view', $template);
        $versions = $template->versions()->get()->values();
        $position = $versions->search(static fn ($version): bool => $version->version_number === $versionNumber);
        abort_if($position === false, 404);

        return $this->successResponse(new VersionResource($versions[$position], $versions[$position + 1]->layout_schema_json ?? null, true), $this->message('shown'));
    }

    #[OA\Post(path: '/api/v1/print-templates/{id}/versions/{versionNumber}/rollback', operationId: 'printTemplateVersionsRollback', summary: 'Restore a historical version as a new version (one click)', security: self::SECURITY, tags: ['PrintDesigner'], responses: [new OA\Response(response: 200, description: 'Template'), new OA\Response(response: 422, description: 'Restored layout no longer compliant')])]
    public function rollback(RollbackTemplateRequest $request, string $id, int $versionNumber, TemplateLifecycleService $lifecycle, RollbackPrintTemplateVersionHandler $handler, TemplateValidationService $validation): JsonResponse
    {
        Gate::authorize('update', $lifecycle->find($id));

        $template = $handler->handle(new RollbackPrintTemplateVersionCommand($id, $versionNumber, $request->validated('change_summary'), $this->userId()));
        $compliance = $validation->inspect(TemplateDraft::fromTemplate($template))['compliance'];

        return $this->successResponse(new TemplateDetailResource($template, $compliance), $this->message('rolled_back'));
    }
}
