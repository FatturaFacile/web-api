<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\EyewearManufacturing\Application\Commands\GenerateEyewearVariantMatrixCommand;
use Modules\EyewearManufacturing\Application\Handlers\CatalogHandler;
use Modules\EyewearManufacturing\Application\Handlers\VariantMatrixHandler;
use Modules\EyewearManufacturing\Application\Queries\EyewearQueries;
use Modules\EyewearManufacturing\Http\Controllers\Concerns\InteractsWithEyewear;
use Modules\EyewearManufacturing\Http\Requests\GenerateVariantMatrixRequest;
use Modules\EyewearManufacturing\Http\Requests\LaserPreviewRequest;
use Modules\EyewearManufacturing\Http\Requests\UpdateVariantRequest;
use Modules\EyewearManufacturing\Http\Resources\VariantResource;
use Modules\EyewearManufacturing\Models\Variant;
use OpenApi\Attributes as OA;

/**
 * The four dimensional variant matrix (Model x Colorway x Caliber x Lens): generation, listing and stock.
 */
final class VariantController extends Controller
{
    use ApiResponse;
    use InteractsWithEyewear;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/eyewear/variants', operationId: 'eyewearVariantsIndex', summary: 'Variants (filter by model, colorway, caliber, lens, availability, search)', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 200, description: 'Variants')])]
    public function index(EyewearQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', Variant::class);

        return $this->paged($queries->variants($this->filters(), $this->perPage(50)), VariantResource::class);
    }

    #[OA\Post(path: '/api/v1/eyewear/models/{id}/variants/generate', operationId: 'eyewearVariantsGenerate', summary: 'Generate the variant matrix of a model: SKU, EAN-13, UDI, hang tag barcode and laser strings', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 201, description: 'Variants')])]
    public function generate(GenerateVariantMatrixRequest $request, string $id, VariantMatrixHandler $handler, EyewearQueries $queries): JsonResponse
    {
        Gate::authorize('update', $queries->model($id));
        $result = $handler->generate(GenerateEyewearVariantMatrixCommand::fromArray(['model_id' => $id] + $request->validated(), $this->userId()));

        return $this->createdResponse(['created' => $result['created'], 'existing' => $result['existing'], 'variants' => VariantResource::collection($result['variants'])], $this->message('variants_generated'));
    }

    #[OA\Post(path: '/api/v1/eyewear/models/{id}/laser-preview', operationId: 'eyewearLaserPreview', summary: 'Exact strings engraved on the left and right temple of a combination', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 200, description: 'Preview')])]
    public function laserPreview(LaserPreviewRequest $request, string $id, VariantMatrixHandler $handler, EyewearQueries $queries): JsonResponse
    {
        Gate::authorize('view', $queries->model($id));

        return $this->successResponse($handler->laserPreview($id, (string) $request->validated('colorway_id'), (string) $request->validated('caliber_id'), $request->validated('lens_type')), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/eyewear/variants/{id}', operationId: 'eyewearVariantsUpdate', summary: 'Change the stock, price, next lot ETA or images of a variant', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 200, description: 'Variant')])]
    public function update(UpdateVariantRequest $request, string $id, CatalogHandler $handler): JsonResponse
    {
        Gate::authorize('update', Variant::query()->findOrFail($id));

        return $this->successResponse(new VariantResource($handler->updateVariant($id, $request->validated())), $this->message('variant_saved'));
    }
}
