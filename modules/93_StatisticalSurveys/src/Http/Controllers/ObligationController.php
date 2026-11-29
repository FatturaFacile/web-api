<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\StatisticalSurveys\Application\Commands\CompileIstatEnterpriseSurveyCommand;
use Modules\StatisticalSurveys\Application\Commands\CompileUstBfsStatisticalSurveyCommand;
use Modules\StatisticalSurveys\Application\Handlers\CompileIstatEnterpriseSurveyHandler;
use Modules\StatisticalSurveys\Application\Handlers\CompileUstBfsStatisticalSurveyHandler;
use Modules\StatisticalSurveys\Application\Handlers\ObligationHandler;
use Modules\StatisticalSurveys\Application\Queries\ObligationQueries;
use Modules\StatisticalSurveys\Application\Queries\RunQueries;
use Modules\StatisticalSurveys\Domain\Enums\Authority;
use Modules\StatisticalSurveys\Domain\Enums\ExportFormat;
use Modules\StatisticalSurveys\Http\Controllers\Concerns\InteractsWithSurveys;
use Modules\StatisticalSurveys\Http\Requests\CompileSurveyRequest;
use Modules\StatisticalSurveys\Http\Requests\SaveObligationRequest;
use Modules\StatisticalSurveys\Http\Requests\SeedCalendarRequest;
use Modules\StatisticalSurveys\Http\Resources\ObligationResource;
use Modules\StatisticalSurveys\Http\Resources\RunResource;
use Modules\StatisticalSurveys\Models\Obligation;
use OpenApi\Attributes as OA;

/**
 * Survey obligations with their statutory deadlines, the calendar generator and the compilation of an obligation into a declaration run.
 */
final class ObligationController extends Controller
{
    use ApiResponse;
    use InteractsWithSurveys;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/statistical-surveys/obligations', operationId: 'statSurveyObligationsIndex', summary: 'Obligations (filter authority, survey_code, reference_year, status, alert = overdue|upcoming)', security: self::SECURITY, tags: ['Statistical surveys'], responses: [new OA\Response(response: 200, description: 'Obligations')])]
    public function index(ObligationQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', Obligation::class);
        $page = $queries->paginate($this->filters(), $this->perPage());
        $latest = $queries->latestRuns(array_map(static fn (Obligation $o): string => (string) $o->getKey(), $page->items()));
        $data = array_map(static fn (Obligation $o): ObligationResource => (new ObligationResource($o))->withLatestRun($latest[$o->getKey()] ?? null), $page->items());

        return $this->paged($data, $page);
    }

    #[OA\Post(path: '/api/v1/statistical-surveys/obligations', operationId: 'statSurveyObligationsStore', summary: 'Schedule a survey obligation', security: self::SECURITY, tags: ['Statistical surveys'], responses: [new OA\Response(response: 201, description: 'Obligation')])]
    public function store(SaveObligationRequest $request, ObligationHandler $handler): JsonResponse
    {
        Gate::authorize('create', Obligation::class);

        return $this->createdResponse(new ObligationResource($handler->create($request->validated(), $this->userId())), $this->message('obligation_saved'));
    }

    #[OA\Get(path: '/api/v1/statistical-surveys/obligations/{id}', operationId: 'statSurveyObligationsShow', summary: 'One obligation with its latest run', security: self::SECURITY, tags: ['Statistical surveys'], responses: [new OA\Response(response: 200, description: 'Obligation')])]
    public function show(string $id, ObligationQueries $queries): JsonResponse
    {
        $obligation = $queries->find($id);
        Gate::authorize('view', $obligation);

        return $this->successResponse((new ObligationResource($obligation))->withLatestRun($queries->latestRuns([$id])[$id] ?? null), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/statistical-surveys/obligations/{id}', operationId: 'statSurveyObligationsUpdate', summary: 'Change an obligation or its deadline', security: self::SECURITY, tags: ['Statistical surveys'], responses: [new OA\Response(response: 200, description: 'Obligation')])]
    public function update(SaveObligationRequest $request, string $id, ObligationQueries $queries, ObligationHandler $handler): JsonResponse
    {
        Gate::authorize('update', $queries->find($id));

        return $this->successResponse(new ObligationResource($handler->update($id, $request->validated(), $this->userId())), $this->message('obligation_saved'));
    }

    #[OA\Delete(path: '/api/v1/statistical-surveys/obligations/{id}', operationId: 'statSurveyObligationsDestroy', summary: 'Delete an obligation that is not submitted', security: self::SECURITY, tags: ['Statistical surveys'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, ObligationQueries $queries, ObligationHandler $handler): JsonResponse
    {
        Gate::authorize('delete', $queries->find($id));
        $handler->delete($id);

        return $this->successResponse(null, $this->message('obligation_deleted'));
    }

    #[OA\Post(path: '/api/v1/statistical-surveys/obligations/seed-calendar', operationId: 'statSurveyObligationsSeedCalendar', summary: 'Generate the statutory obligations of a year for CH and/or IT', security: self::SECURITY, tags: ['Statistical surveys'], responses: [new OA\Response(response: 201, description: 'Created obligations')])]
    public function seedCalendar(SeedCalendarRequest $request, ObligationHandler $handler): JsonResponse
    {
        Gate::authorize('create', Obligation::class);
        $authorities = $request->has('authorities') ? array_map(static fn (string $a): Authority => Authority::from($a), (array) $request->validated('authorities')) : null;
        $result = $handler->seedCalendar((int) $request->validated('year'), $authorities, $request->validated('legal_entity_id'), (bool) $request->validated('include_all', false), $this->userId());

        return $this->createdResponse([
            'created' => array_map(static fn (Obligation $o): ObligationResource => new ObligationResource($o), $result['created']),
            'skipped' => $result['skipped'],
        ], $this->message('calendar_seeded'));
    }

    #[OA\Post(path: '/api/v1/statistical-surveys/obligations/{id}/compile', operationId: 'statSurveyObligationsCompile', summary: 'Compile the survey from the ledgers, payroll, assets and sales into a new run', security: self::SECURITY, tags: ['Statistical surveys'], responses: [new OA\Response(response: 201, description: 'Declaration run')])]
    public function compile(
        CompileSurveyRequest $request,
        string $id,
        ObligationQueries $queries,
        CompileUstBfsStatisticalSurveyHandler $ust,
        CompileIstatEnterpriseSurveyHandler $istat,
    ): JsonResponse {
        $obligation = $queries->find($id);
        Gate::authorize('update', $obligation);
        $format = $request->validated('export_format');
        $format = $format === null ? null : ExportFormat::from((string) $format);

        $run = $obligation->authority === Authority::UST_BFS_CH
            ? $ust->handle(new CompileUstBfsStatisticalSurveyCommand($id, $format, $this->userId()))
            : $istat->handle(new CompileIstatEnterpriseSurveyCommand($id, $format, $this->userId()));

        return $this->createdResponse(new RunResource(app(RunQueries::class)->run((string) $run->getKey())), $this->message('run_compiled'));
    }

    #[OA\Get(path: '/api/v1/statistical-surveys/obligations/{id}/runs', operationId: 'statSurveyObligationsRuns', summary: 'Declaration runs of an obligation, newest first', security: self::SECURITY, tags: ['Statistical surveys'], responses: [new OA\Response(response: 200, description: 'Runs')])]
    public function runs(string $id, ObligationQueries $queries, RunQueries $runs): JsonResponse
    {
        Gate::authorize('view', $queries->find($id));

        return $this->successResponse(array_map(static fn ($run): RunResource => new RunResource($run, false), $runs->history($id)), $this->message('listed'));
    }
}
