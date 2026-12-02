<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\UniversitySis\Application\Handlers\MobilityHandler;
use Modules\UniversitySis\Application\Queries\UniversityQueries;
use Modules\UniversitySis\Http\Controllers\Concerns\InteractsWithUniversity;
use Modules\UniversitySis\Http\Requests\ProposeMobilityRequest;
use Modules\UniversitySis\Http\Requests\RejectRequest;
use Modules\UniversitySis\Http\Requests\TranscriptOfRecordsRequest;
use Modules\UniversitySis\Http\Resources\MobilityResource;
use Modules\UniversitySis\Models\MobilityAgreement;
use OpenApi\Attributes as OA;

/**
 * Erasmus+ and SEMP mobility: the learning agreement workflow and the ECTS grade conversion of the host transcript of records.
 */
final class MobilityController extends Controller
{
    use ApiResponse;
    use InteractsWithUniversity;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/university/mobility', operationId: 'universityMobilityIndex', summary: 'Learning agreements (filter status, programme, student_career_id)', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Agreements')])]
    public function index(UniversityQueries $queries): JsonResponse
    {
        Gate::authorize('university.teacher');

        return $this->paged($queries->mobilityAgreements($this->filters(), $this->perPage()), MobilityResource::class);
    }

    #[OA\Get(path: '/api/v1/university/careers/{id}/mobility', operationId: 'universityCareersMobility', summary: 'Learning agreements of a career', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Agreements')])]
    public function forCareer(string $id, UniversityQueries $queries): JsonResponse
    {
        Gate::authorize('university.career', $queries->career($id));

        return $this->successResponse(MobilityResource::collection(MobilityAgreement::query()->where('student_career_id', $id)->orderByDesc('created_at')->get()), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/university/careers/{id}/mobility', operationId: 'universityCareersMobilityStore', summary: 'Propose an online learning agreement (OLA)', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 201, description: 'Agreement')])]
    public function store(ProposeMobilityRequest $request, string $id, MobilityHandler $handler, UniversityQueries $queries): JsonResponse
    {
        Gate::authorize('university.career', $queries->career($id));

        return $this->createdResponse(new MobilityResource($handler->propose($id, $request->validated(), $this->userId())), $this->message('mobility_saved'));
    }

    #[OA\Post(path: '/api/v1/university/mobility/{id}/submit', operationId: 'universityMobilitySubmit', summary: 'Submit the learning agreement for approval', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Agreement')])]
    public function submit(string $id, MobilityHandler $handler, UniversityQueries $queries): JsonResponse
    {
        Gate::authorize('university.career', $queries->career($queries->mobility($id)->student_career_id));

        return $this->successResponse(new MobilityResource($handler->submit($id)), $this->message('mobility_submitted'));
    }

    #[OA\Post(path: '/api/v1/university/mobility/{id}/approve', operationId: 'universityMobilityApprove', summary: 'Approve a learning agreement', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Agreement')])]
    public function approve(string $id, MobilityHandler $handler): JsonResponse
    {
        Gate::authorize('university.registrar');

        return $this->successResponse(new MobilityResource($handler->approve($id)), $this->message('mobility_approved'));
    }

    #[OA\Post(path: '/api/v1/university/mobility/{id}/reject', operationId: 'universityMobilityReject', summary: 'Reject a learning agreement with a reason', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Agreement')])]
    public function reject(RejectRequest $request, string $id, MobilityHandler $handler): JsonResponse
    {
        Gate::authorize('university.registrar');

        return $this->successResponse(new MobilityResource($handler->reject($id, (string) $request->validated('reason'))), $this->message('mobility_rejected'));
    }

    #[OA\Post(path: '/api/v1/university/mobility/{id}/tor', operationId: 'universityMobilityTor', summary: 'Ingest the transcript of records of the host institution', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Agreement')])]
    public function tor(TranscriptOfRecordsRequest $request, string $id, MobilityHandler $handler): JsonResponse
    {
        Gate::authorize('university.registrar');

        return $this->successResponse(new MobilityResource($handler->ingestTor($id, $request->validated())), $this->message('tor_saved'));
    }

    #[OA\Post(path: '/api/v1/university/mobility/{id}/recognize', operationId: 'universityMobilityRecognize', summary: 'Convert the ECTS grades and record the recognized exams in the booklet', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Recognition report')])]
    public function recognize(string $id, MobilityHandler $handler): JsonResponse
    {
        Gate::authorize('university.registrar');
        $result = $handler->recognize($id);

        return $this->successResponse([
            'agreement' => new MobilityResource($result['agreement']),
            'recognized' => $result['recognized'],
            'skipped' => $result['skipped'],
        ], $this->message('mobility_recognized'));
    }
}
