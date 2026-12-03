<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response;
use Illuminate\Support\Facades\Gate;
use Modules\UniversitySis\Application\Commands\IssueGraduationDegreeAndBilingualDiplomaSupplementCommand;
use Modules\UniversitySis\Application\Handlers\GraduationHandler;
use Modules\UniversitySis\Application\Queries\UniversityQueries;
use Modules\UniversitySis\Application\Services\DiplomaSupplementComposer;
use Modules\UniversitySis\Http\Controllers\Concerns\InteractsWithUniversity;
use Modules\UniversitySis\Http\Requests\DepositThesisRequest;
use Modules\UniversitySis\Http\Requests\IssueDegreeRequest;
use Modules\UniversitySis\Http\Requests\PlagiarismRequest;
use Modules\UniversitySis\Http\Requests\RequestThesisRequest;
use Modules\UniversitySis\Http\Requests\ScheduleGraduationRequest;
use Modules\UniversitySis\Http\Resources\DiplomaSupplementResource;
use Modules\UniversitySis\Http\Resources\ThesisResource;
use OpenApi\Attributes as OA;

/**
 * Thesis workflow, graduation sessions, the degree with its bilingual Diploma Supplement and the verifiable Open Badge.
 */
final class GraduationController extends Controller
{
    use ApiResponse;
    use InteractsWithUniversity;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/university/thesis', operationId: 'universityThesisIndex', summary: 'Theses and graduation sessions (filter status, student_career_id)', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Theses')])]
    public function index(UniversityQueries $queries): JsonResponse
    {
        Gate::authorize('university.teacher');

        return $this->paged($queries->theses($this->filters(), $this->perPage()), ThesisResource::class);
    }

    #[OA\Get(path: '/api/v1/university/careers/{id}/graduation', operationId: 'universityCareersGraduation', summary: 'Theses of a career with the issued Diploma Supplements', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Graduation')])]
    public function forCareer(string $id, UniversityQueries $queries, GraduationHandler $handler): JsonResponse
    {
        Gate::authorize('university.career', $queries->career($id));
        $theses = $handler->ofCareer($id);

        return $this->successResponse([
            'theses' => ThesisResource::collection($theses),
            'supplement_thesis_ids' => array_values(array_map(static fn ($t): string => $t->id, array_filter($theses, static fn ($t): bool => $t->status->value === 'graduated'))),
        ], $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/university/careers/{id}/thesis', operationId: 'universityCareersThesisStore', summary: 'Request the assignment of a thesis', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 201, description: 'Thesis')])]
    public function store(RequestThesisRequest $request, string $id, GraduationHandler $handler, UniversityQueries $queries): JsonResponse
    {
        Gate::authorize('university.career', $queries->career($id));

        return $this->createdResponse(new ThesisResource($handler->requestThesis($id, $request->validated(), $this->userId())), $this->message('thesis_requested'));
    }

    #[OA\Post(path: '/api/v1/university/thesis/{id}/approve-supervisor', operationId: 'universityThesisApprove', summary: 'Supervisor approval of the thesis', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Thesis')])]
    public function approve(string $id, GraduationHandler $handler): JsonResponse
    {
        Gate::authorize('university.teacher');

        return $this->successResponse(new ThesisResource($handler->approveSupervisor($id)), $this->message('thesis_approved'));
    }

    #[OA\Post(path: '/api/v1/university/thesis/{id}/plagiarism', operationId: 'universityThesisPlagiarism', summary: 'Record the similarity score of the plagiarism check', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Thesis')])]
    public function plagiarism(PlagiarismRequest $request, string $id, GraduationHandler $handler): JsonResponse
    {
        Gate::authorize('university.teacher');

        return $this->successResponse(new ThesisResource($handler->recordPlagiarism($id, (float) $request->validated('similarity_score'))), $this->message('plagiarism_recorded'));
    }

    #[OA\Post(path: '/api/v1/university/thesis/{id}/deposit', operationId: 'universityThesisDeposit', summary: 'Deposit the PDF/A file of the thesis', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Thesis')])]
    public function deposit(DepositThesisRequest $request, string $id, GraduationHandler $handler, UniversityQueries $queries): JsonResponse
    {
        Gate::authorize('university.career', $queries->career($queries->thesis($id)->student_career_id));

        return $this->successResponse(new ThesisResource($handler->deposit($id, $request->file('file'))), $this->message('thesis_deposited'));
    }

    #[OA\Post(path: '/api/v1/university/thesis/{id}/schedule', operationId: 'universityThesisSchedule', summary: 'Fix the date of the graduation session', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Thesis')])]
    public function schedule(ScheduleGraduationRequest $request, string $id, GraduationHandler $handler): JsonResponse
    {
        Gate::authorize('university.registrar');

        return $this->successResponse(new ThesisResource($handler->schedule($id, CarbonImmutable::parse((string) $request->validated('graduation_session_date')))), $this->message('graduation_scheduled'));
    }

    #[OA\Post(path: '/api/v1/university/thesis/{id}/graduate', operationId: 'universityThesisGraduate', summary: 'Issue the degree: commission grade, Diploma Supplement and Open Badge', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Thesis and supplement')])]
    public function graduate(IssueDegreeRequest $request, string $id, GraduationHandler $handler): JsonResponse
    {
        Gate::authorize('university.registrar');
        $result = $handler->issue(new IssueGraduationDegreeAndBilingualDiplomaSupplementCommand(
            $id,
            CarbonImmutable::parse((string) $request->validated('graduation_date')),
            (float) $request->validated('commission_bonus_points', 0),
            (bool) $request->validated('commission_laude', false),
            (string) $request->validated('primary_language'),
            $request->validated('virtual_stamp_duty_auth'),
            $request->validated('thesis_grade') === null ? null : (float) $request->validated('thesis_grade'),
        ));

        return $this->successResponse(['thesis' => new ThesisResource($result['thesis']), 'supplement' => new DiplomaSupplementResource($result['supplement'])], $this->message('degree_issued'));
    }

    #[OA\Get(path: '/api/v1/university/thesis/{id}/diploma-supplement', operationId: 'universityThesisDiplomaSupplement', summary: 'Bilingual Diploma Supplement (JSON, or printable HTML with format=html)', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Diploma Supplement')])]
    public function supplement(string $id, GraduationHandler $handler, UniversityQueries $queries, DiplomaSupplementComposer $composer): JsonResponse|Response
    {
        $thesis = $queries->thesis($id);
        Gate::authorize('university.career', $queries->career($thesis->student_career_id));
        $supplement = $handler->supplementOf($id);

        if (request()->query('format') === 'html') {
            $html = $composer->toHtml($supplement->structured_sections_1_to_8_json, $supplement->primary_language, $supplement->secondary_language, (string) __('university_sis.diploma.title', [], $supplement->primary_language).' / '.(string) __('university_sis.diploma.title', [], $supplement->secondary_language));

            return response($html, 200, ['Content-Type' => 'text/html; charset=utf-8']);
        }

        return $this->successResponse(new DiplomaSupplementResource($supplement), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/university/thesis/{id}/open-badge', operationId: 'universityThesisOpenBadge', summary: 'W3C Open Badge / Verifiable Credential (JSON-LD) of the degree', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'JSON-LD')])]
    public function openBadge(string $id, GraduationHandler $handler, UniversityQueries $queries): Response
    {
        $thesis = $queries->thesis($id);
        Gate::authorize('university.career', $queries->career($thesis->student_career_id));
        $supplement = $handler->supplementOf($id);

        return response((string) json_encode($supplement->open_badge_jsonld, JSON_UNESCAPED_UNICODE | JSON_UNESCAPED_SLASHES), 200, ['Content-Type' => 'application/ld+json', 'X-Credential-Hash' => $supplement->verifiable_credential_hash]);
    }
}
