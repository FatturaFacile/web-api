<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\UniversitySis\Application\Handlers\StudyPlanHandler;
use Modules\UniversitySis\Application\Queries\UniversityQueries;
use Modules\UniversitySis\Http\Controllers\Concerns\InteractsWithUniversity;
use Modules\UniversitySis\Http\Requests\PreviewStudyPlanRequest;
use Modules\UniversitySis\Http\Requests\RejectRequest;
use Modules\UniversitySis\Http\Requests\SaveStudyPlanRequest;
use Modules\UniversitySis\Http\Resources\StudyPlanResource;
use Modules\UniversitySis\Models\StudyPlan;
use OpenApi\Attributes as OA;

/**
 * Individual study plans: the student builds and submits, the registrar office approves or rejects.
 */
final class StudyPlanController extends Controller
{
    use ApiResponse;
    use InteractsWithUniversity;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/university/study-plans', operationId: 'universityStudyPlansIndex', summary: 'Study plans of every student (filter student_career_id, status, academic_year)', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Study plans')])]
    public function index(UniversityQueries $queries): JsonResponse
    {
        Gate::authorize('university.registrar');

        return $this->paged($queries->plans($this->filters(), $this->perPage()), StudyPlanResource::class);
    }

    #[OA\Get(path: '/api/v1/university/careers/{id}/study-plans', operationId: 'universityCareersStudyPlans', summary: 'Study plans of a career', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Study plans')])]
    public function forCareer(string $id, UniversityQueries $queries): JsonResponse
    {
        Gate::authorize('university.career', $queries->career($id));

        return $this->successResponse(StudyPlanResource::collection(StudyPlan::query()->where('student_career_id', $id)->orderByDesc('academic_year')->orderByDesc('created_at')->get()), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/university/careers/{id}/study-plans/preview', operationId: 'universityStudyPlansPreview', summary: 'Validate a selection of courses without saving: progress per rule group, diagnostics and prerequisite locks', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Preview')])]
    public function preview(PreviewStudyPlanRequest $request, string $id, UniversityQueries $queries, StudyPlanHandler $handler): JsonResponse
    {
        Gate::authorize('university.career', $queries->career($id));

        return $this->successResponse($handler->preview($id, array_map('strval', (array) $request->validated('course_ids'))), $this->message('plan_previewed'));
    }

    #[OA\Post(path: '/api/v1/university/careers/{id}/study-plans', operationId: 'universityStudyPlansStore', summary: 'Create the draft study plan of an academic year', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 201, description: 'Study plan')])]
    public function store(SaveStudyPlanRequest $request, string $id, UniversityQueries $queries, StudyPlanHandler $handler): JsonResponse
    {
        Gate::authorize('university.career', $queries->career($id));

        return $this->createdResponse(new StudyPlanResource($handler->save($id, $request->validated(), null, $this->userId())), $this->message('plan_saved'));
    }

    #[OA\Put(path: '/api/v1/university/study-plans/{id}', operationId: 'universityStudyPlansUpdate', summary: 'Change a draft or rejected study plan', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Study plan')])]
    public function update(SaveStudyPlanRequest $request, string $id, UniversityQueries $queries, StudyPlanHandler $handler): JsonResponse
    {
        $plan = $queries->plan($id);
        Gate::authorize('university.career', $queries->career($plan->student_career_id));

        return $this->successResponse(new StudyPlanResource($handler->save($plan->student_career_id, $request->validated() + ['academic_year' => $plan->academic_year], $plan->id, $this->userId())), $this->message('plan_saved'));
    }

    #[OA\Post(path: '/api/v1/university/study-plans/{id}/submit', operationId: 'universityStudyPlansSubmit', summary: 'Submit the plan for approval (it must be valid)', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Study plan')])]
    public function submit(string $id, UniversityQueries $queries, StudyPlanHandler $handler): JsonResponse
    {
        Gate::authorize('university.career', $queries->career($queries->plan($id)->student_career_id));

        return $this->successResponse(new StudyPlanResource($handler->submit($id)), $this->message('plan_submitted'));
    }

    #[OA\Post(path: '/api/v1/university/study-plans/{id}/approve', operationId: 'universityStudyPlansApprove', summary: 'Approve a submitted study plan', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Study plan')])]
    public function approve(string $id, StudyPlanHandler $handler): JsonResponse
    {
        Gate::authorize('university.registrar');

        return $this->successResponse(new StudyPlanResource($handler->approve($id, $this->userId())), $this->message('plan_approved'));
    }

    #[OA\Post(path: '/api/v1/university/study-plans/{id}/reject', operationId: 'universityStudyPlansReject', summary: 'Reject a submitted study plan with a reason', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Study plan')])]
    public function reject(RejectRequest $request, string $id, StudyPlanHandler $handler): JsonResponse
    {
        Gate::authorize('university.registrar');

        return $this->successResponse(new StudyPlanResource($handler->reject($id, $this->userId(), (string) $request->validated('reason'))), $this->message('plan_rejected'));
    }
}
