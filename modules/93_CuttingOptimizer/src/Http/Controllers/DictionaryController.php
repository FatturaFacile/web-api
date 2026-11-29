<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Services\Tenancy\TenantContext;
use Database\Seeders\TranslationSeeder;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Gate;
use Modules\CuttingOptimizer\Domain\Enums\ExecutionStatus;
use Modules\CuttingOptimizer\Domain\Enums\GrainDirection;
use Modules\CuttingOptimizer\Domain\Enums\JobStatus;
use Modules\CuttingOptimizer\Domain\Enums\OptimizationType;
use Modules\CuttingOptimizer\Domain\Enums\RemnantStatus;
use Modules\CuttingOptimizer\Domain\Enums\SourceType;
use Modules\CuttingOptimizer\Domain\Enums\StockKind;
use Modules\CuttingOptimizer\Http\Controllers\Concerns\InteractsWithCutting;
use Modules\CuttingOptimizer\Models\OptimizationJob;
use OpenApi\Attributes as OA;

/**
 * The dictionary of the module: every text of the CUTTING group of the translation store in the language of the request plus the enumeration codes.
 * The frontend keeps no text of its own.
 */
final class DictionaryController extends Controller
{
    use ApiResponse;
    use InteractsWithCutting;

    public function __construct(private readonly TenantContext $tenantContext) {}

    #[OA\Get(path: '/api/v1/manufacturing/cutting-dictionary', operationId: 'cuttingDictionary', summary: 'Texts (it, de, fr, en) and catalogues of the cutting optimizer', security: self::SECURITY, tags: ['Cutting Optimizer'], responses: [new OA\Response(response: 200, description: 'Dictionary')])]
    public function dictionary(): JsonResponse
    {
        Gate::authorize('viewAny', OptimizationJob::class);

        $locale = strtolower(substr((string) app()->getLocale(), 0, 2));
        $locale = in_array($locale, TranslationSeeder::LOCALES, true) ? $locale : 'en';
        $tenantId = $this->tenantContext->getTenantId();

        $rows = DB::table('translations')
            ->where('locale', $locale)
            ->where('group', 'CUTTING')
            ->where(static fn ($query) => $query->whereNull('tenant_id')->orWhere('tenant_id', $tenantId))
            ->orderByRaw('CASE WHEN tenant_id IS NULL THEN 0 ELSE 1 END')
            ->get(['key', 'value']);

        $texts = [];

        foreach ($rows as $row) {
            $texts[(string) $row->key] = (string) $row->value;
        }

        return $this->successResponse([
            'locale' => $locale,
            'texts' => $texts,
            'catalogs' => [
                'optimization_types' => OptimizationType::values(), 'job_statuses' => JobStatus::values(), 'source_types' => SourceType::values(),
                'grain_directions' => GrainDirection::values(), 'remnant_statuses' => RemnantStatus::values(), 'execution_statuses' => ExecutionStatus::values(),
                'stock_kinds' => StockKind::values(),
            ],
        ], $this->message('loaded'));
    }
}
