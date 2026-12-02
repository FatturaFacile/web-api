<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\UniversitySis\Application\Handlers\TuitionHandler;
use Modules\UniversitySis\Application\Queries\UniversityQueries;
use Modules\UniversitySis\Application\Services\ExportService;
use Modules\UniversitySis\Domain\Enums\ExportKind;
use Modules\UniversitySis\Domain\Exceptions\UniversitySisException;
use Modules\UniversitySis\Http\Controllers\Concerns\InteractsWithUniversity;
use Modules\UniversitySis\Http\Requests\AssessTuitionRequest;
use Modules\UniversitySis\Http\Requests\ExportRequest;
use Modules\UniversitySis\Http\Requests\MarkPaidRequest;
use Modules\UniversitySis\Http\Resources\TuitionFeeResource;
use OpenApi\Attributes as OA;

/**
 * Tuition and fees (ISEE-U with PagoPA, CIU / FHV with QR-bill), the administrative hold and the institutional exports.
 */
final class TuitionController extends Controller
{
    use ApiResponse;
    use InteractsWithUniversity;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/university/tuition', operationId: 'universityTuitionIndex', summary: 'Fee installments (filter student_career_id, academic_year, payment_status, regime, component, overdue)', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Installments')])]
    public function index(UniversityQueries $queries): JsonResponse
    {
        Gate::authorize('university.registrar');

        return $this->paged($queries->fees($this->filters(), $this->perPage(50)), TuitionFeeResource::class);
    }

    #[OA\Get(path: '/api/v1/university/careers/{id}/tuition', operationId: 'universityCareersTuition', summary: 'Fee installments of a career with the overdue block indicator', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Installments')])]
    public function forCareer(string $id, UniversityQueries $queries, TuitionHandler $handler): JsonResponse
    {
        Gate::authorize('university.career', $queries->career($id));

        return $this->successResponse(['fees' => TuitionFeeResource::collection($handler->forCareer($id)), 'overdue_installments' => $handler->overdueCount($id)], $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/university/careers/{id}/tuition/assess', operationId: 'universityCareersTuitionAssess', summary: 'Assess the fees of an academic year and issue the PagoPA notices / QR references', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 201, description: 'Installments')])]
    public function assess(AssessTuitionRequest $request, string $id, TuitionHandler $handler): JsonResponse
    {
        Gate::authorize('university.registrar');

        return $this->createdResponse(TuitionFeeResource::collection($handler->assess($id, $request->validated(), $this->userId())), $this->message('fees_assessed'));
    }

    #[OA\Post(path: '/api/v1/university/tuition/{id}/mark-paid', operationId: 'universityTuitionMarkPaid', summary: 'Record the payment of an installment', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Installment')])]
    public function markPaid(MarkPaidRequest $request, string $id, TuitionHandler $handler): JsonResponse
    {
        Gate::authorize('university.registrar');
        $paidAt = $request->validated('paid_at');

        return $this->successResponse(new TuitionFeeResource($handler->markPaid($id, $paidAt === null ? null : CarbonImmutable::parse((string) $paidAt))), $this->message('fee_paid'));
    }

    #[OA\Post(path: '/api/v1/university/tuition/sweep-overdue', operationId: 'universityTuitionSweepOverdue', summary: 'Flag the installments past their due date as overdue (administrative hold)', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Count')])]
    public function sweepOverdue(TuitionHandler $handler): JsonResponse
    {
        Gate::authorize('university.registrar');

        return $this->successResponse(['flagged' => $handler->sweepOverdue()], $this->message('overdue_swept'));
    }

    #[OA\Post(path: '/api/v1/university/exports/{kind}', operationId: 'universityExports', summary: 'Institutional export: ans_mur, precompilato_730, sius_shis or ciu_invoice', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Files')])]
    public function export(ExportRequest $request, string $kind, ExportService $service): JsonResponse
    {
        Gate::authorize('university.registrar');
        $exportKind = ExportKind::tryFrom($kind) ?? throw UniversitySisException::because('export_kind_invalid', ['kind' => $kind], 404);

        return $this->successResponse($service->export($exportKind, $request->validated()), $this->message('export_ready'));
    }
}
