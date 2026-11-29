<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response;
use Illuminate\Support\Facades\Gate;
use Modules\NotaryVertical\Application\Queries\NotaryQueries;
use Modules\NotaryVertical\Application\Services\ArchiveReturnService;
use Modules\NotaryVertical\Http\Controllers\Concerns\InteractsWithNotary;
use Modules\NotaryVertical\Http\Requests\ArchiveReturnRequest;
use Modules\NotaryVertical\Http\Resources\ArchiveReturnResource;
use Modules\NotaryVertical\Http\Resources\RepertoryResource;
use Modules\NotaryVertical\Models\ArchiveReturn;
use Modules\NotaryVertical\Models\RepertoryEntry;
use OpenApi\Attributes as OA;

/**
 * The repertory register (read only: entries are written by the stipulation) and the monthly archive returns.
 */
final class RepertoryController extends Controller
{
    use ApiResponse;
    use InteractsWithNotary;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/notary/repertory', operationId: 'notaryRepertoryIndex', summary: 'Repertory entries (filter by series, year, notary_code, from, to, q)', security: self::SECURITY, tags: ['Notary'], responses: [new OA\Response(response: 200, description: 'Entries')])]
    public function index(NotaryQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', RepertoryEntry::class);

        return $this->paged($queries->repertory($this->filters(), $this->perPage()), RepertoryResource::class);
    }

    #[OA\Get(path: '/api/v1/notary/archive-returns', operationId: 'notaryArchiveReturnsIndex', summary: 'Monthly archive returns (filter by year)', security: self::SECURITY, tags: ['Notary'], responses: [new OA\Response(response: 200, description: 'Returns')])]
    public function returns(ArchiveReturnService $service): JsonResponse
    {
        Gate::authorize('viewAny', ArchiveReturn::class);
        $year = request()->query('year');

        return $this->paged($service->paginate($year === null ? null : (int) $year, $this->perPage()), ArchiveReturnResource::class);
    }

    #[OA\Post(path: '/api/v1/notary/archive-returns', operationId: 'notaryArchiveReturnsStore', summary: 'Generate (or regenerate) the archive return of a month', security: self::SECURITY, tags: ['Notary'], responses: [new OA\Response(response: 201, description: 'Return')])]
    public function generate(ArchiveReturnRequest $request, ArchiveReturnService $service): JsonResponse
    {
        Gate::authorize('create', ArchiveReturn::class);
        $data = $request->validated();

        return $this->createdResponse(new ArchiveReturnResource($service->generate((string) $data['notary_code'], (int) $data['year'], (int) $data['month'], $this->userId())), $this->message('archive_return_saved'));
    }

    #[OA\Get(path: '/api/v1/notary/archive-returns/{id}/export', operationId: 'notaryArchiveReturnsExport', summary: 'CSV export of the entries of the month', security: self::SECURITY, tags: ['Notary'], responses: [new OA\Response(response: 200, description: 'CSV')])]
    public function export(string $id, ArchiveReturnService $service): Response
    {
        $return = $service->find($id);
        Gate::authorize('view', $return);
        $name = sprintf('archive-return-%04d-%02d.csv', $return->year, $return->month);

        return response($service->export($id), 200, ['Content-Type' => 'text/csv; charset=UTF-8', 'Content-Disposition' => 'attachment; filename="'.$name.'"']);
    }
}
