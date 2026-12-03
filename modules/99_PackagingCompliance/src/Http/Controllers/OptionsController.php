<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\PackagingCompliance\Application\Services\OptionsService;
use Modules\PackagingCompliance\Http\Controllers\Concerns\InteractsWithPackaging;
use Modules\PackagingCompliance\Models\ProductPackagingSpec;
use OpenApi\Attributes as OA;

/**
 * Option lists of the packaging screens.
 */
final class OptionsController extends Controller
{
    use ApiResponse;
    use InteractsWithPackaging;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/packaging/options', operationId: 'packagingOptions', summary: 'Enumeration values, tariff codes in force and container master of the packaging screens', security: self::SECURITY, tags: ['Packaging compliance'], responses: [new OA\Response(response: 200, description: 'Options')])]
    public function show(OptionsService $options): JsonResponse
    {
        Gate::authorize('viewAny', ProductPackagingSpec::class);

        return $this->successResponse($options->all(), $this->message('loaded'));
    }
}
