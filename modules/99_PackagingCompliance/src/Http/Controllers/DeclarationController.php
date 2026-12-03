<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Response;
use Illuminate\Support\Facades\Gate;
use Modules\PackagingCompliance\Application\Commands\GeneratePeriodicEnvironmentalDeclarationCommand;
use Modules\PackagingCompliance\Application\Commands\GeneratePeriodicEnvironmentalDeclarationHandler;
use Modules\PackagingCompliance\Application\Services\DeclarationService;
use Modules\PackagingCompliance\Domain\Enums\DeclarationForm;
use Modules\PackagingCompliance\Domain\Enums\PeriodType;
use Modules\PackagingCompliance\Http\Controllers\Concerns\InteractsWithPackaging;
use Modules\PackagingCompliance\Http\Requests\DeclarationRequest;
use Modules\PackagingCompliance\Http\Requests\ExportDeclarationRequest;
use Modules\PackagingCompliance\Http\Resources\DeclarationResource;
use Modules\PackagingCompliance\Models\EnvironmentalDeclaration;
use OpenApi\Attributes as OA;

/**
 * Periodic declarations of the environmental contributions (CONAI Mod. 6.x, SWICO, SENS, INOBAT, VetroSwiss).
 */
final class DeclarationController extends Controller
{
    use ApiResponse;
    use InteractsWithPackaging;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/packaging/declarations', operationId: 'packagingDeclarationsIndex', summary: 'Stored periodic declarations', security: self::SECURITY, tags: ['Packaging compliance'], responses: [new OA\Response(response: 200, description: 'Declarations')])]
    public function index(Request $request, DeclarationService $service): JsonResponse
    {
        Gate::authorize('viewAny', EnvironmentalDeclaration::class);

        return $this->paged($service->paginate($request->only(['country_iso', 'form', 'status']), $this->perPage()), DeclarationResource::class);
    }

    #[OA\Post(path: '/api/v1/packaging/declarations/preview', operationId: 'packagingDeclarationsPreview', summary: 'Preview the declaration of a period without storing it', security: self::SECURITY, tags: ['Packaging compliance'], responses: [new OA\Response(response: 200, description: 'Declaration preview')])]
    public function preview(DeclarationRequest $request, GeneratePeriodicEnvironmentalDeclarationHandler $handler): JsonResponse
    {
        Gate::authorize('viewAny', EnvironmentalDeclaration::class);

        return $this->successResponse(new DeclarationResource($handler->handle($this->command($request, false))), $this->message('declaration_previewed'));
    }

    #[OA\Post(path: '/api/v1/packaging/declarations', operationId: 'packagingDeclarationsStore', summary: 'Generate and store the declaration of a period as a draft', security: self::SECURITY, tags: ['Packaging compliance'], responses: [new OA\Response(response: 201, description: 'Declaration')])]
    public function store(DeclarationRequest $request, GeneratePeriodicEnvironmentalDeclarationHandler $handler): JsonResponse
    {
        Gate::authorize('create', EnvironmentalDeclaration::class);

        return $this->createdResponse(new DeclarationResource($handler->handle($this->command($request, true))), $this->message('declaration_saved'));
    }

    #[OA\Get(path: '/api/v1/packaging/declarations/{id}', operationId: 'packagingDeclarationsShow', summary: 'A stored declaration with its lines', security: self::SECURITY, tags: ['Packaging compliance'], responses: [new OA\Response(response: 200, description: 'Declaration')])]
    public function show(string $id, DeclarationService $service): JsonResponse
    {
        Gate::authorize('viewAny', EnvironmentalDeclaration::class);

        return $this->successResponse(new DeclarationResource($service->find($id)), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/packaging/declarations/{id}/finalize', operationId: 'packagingDeclarationsFinalize', summary: 'Finalize a draft declaration', security: self::SECURITY, tags: ['Packaging compliance'], responses: [new OA\Response(response: 200, description: 'Declaration')])]
    public function finalize(string $id, DeclarationService $service): JsonResponse
    {
        Gate::authorize('create', EnvironmentalDeclaration::class);

        return $this->successResponse(new DeclarationResource($service->finalize($id, $this->userId())), $this->message('declaration_finalized'));
    }

    #[OA\Get(path: '/api/v1/packaging/declarations/{id}/export', operationId: 'packagingDeclarationsExport', summary: 'Download a declaration as CSV, PDF or XML', security: self::SECURITY, tags: ['Packaging compliance'], responses: [new OA\Response(response: 200, description: 'File')])]
    public function export(ExportDeclarationRequest $request, string $id, DeclarationService $service): Response
    {
        Gate::authorize('viewAny', EnvironmentalDeclaration::class);
        $file = $service->export($id, (string) $request->validated('format'));

        return response($file['content'], 200, [
            'Content-Type' => $file['mime'],
            'Content-Disposition' => 'attachment; filename="'.$file['filename'].'"',
        ]);
    }

    private function command(DeclarationRequest $request, bool $persist): GeneratePeriodicEnvironmentalDeclarationCommand
    {
        $data = $request->validated();

        return new GeneratePeriodicEnvironmentalDeclarationCommand(
            DeclarationForm::from((string) $data['consortium_or_form_code']),
            PeriodType::from((string) $data['period_type']),
            (string) $data['period_start'],
            $data['period_end'] ?? null,
            $persist,
            $this->userId(),
        );
    }
}
