<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\UniversitySis\Application\Handlers\CareerHandler;
use Modules\UniversitySis\Application\Queries\UniversityQueries;
use Modules\UniversitySis\Application\Services\SimulatorService;
use Modules\UniversitySis\Application\Services\TranscriptService;
use Modules\UniversitySis\Domain\Enums\EnrollmentStatus;
use Modules\UniversitySis\Http\Controllers\Concerns\InteractsWithUniversity;
use Modules\UniversitySis\Http\Requests\ChangeStatusRequest;
use Modules\UniversitySis\Http\Requests\RankAdmissionsRequest;
use Modules\UniversitySis\Http\Requests\RenewCareerRequest;
use Modules\UniversitySis\Http\Requests\SaveCareerRequest;
use Modules\UniversitySis\Http\Requests\SimulateGpaRequest;
use Modules\UniversitySis\Http\Requests\SwitchProgramRequest;
use Modules\UniversitySis\Http\Requests\TransferInRequest;
use Modules\UniversitySis\Http\Requests\TransferOutRequest;
use Modules\UniversitySis\Http\Resources\CareerEventResource;
use Modules\UniversitySis\Http\Resources\CareerResource;
use Modules\UniversitySis\Http\Resources\CourseResource;
use Modules\UniversitySis\Http\Resources\PrerequisiteResource;
use Modules\UniversitySis\Http\Resources\ProgramResource;
use Modules\UniversitySis\Http\Resources\TranscriptRecordResource;
use Modules\UniversitySis\Models\CourseModule;
use Modules\UniversitySis\Models\ExamPrerequisite;
use Modules\UniversitySis\Models\StudentCareer;
use OpenApi\Attributes as OA;

/**
 * Admission, careers and their life cycle, the electronic booklet and the what-if simulator. The registrar office works every career; a student reads and
 * simulates only the career linked to the own user.
 */
final class CareerController extends Controller
{
    use ApiResponse;
    use InteractsWithUniversity;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/university/me', operationId: 'universityMe', summary: 'Persona of the signed in user (registrar, teacher, student) and the own careers', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Persona')])]
    public function me(UniversityQueries $queries): JsonResponse
    {
        $user = request()->user();
        $careers = StudentCareer::query()->where('user_id', (string) $user?->getKey())->get();

        return $this->successResponse([
            'user_id' => $this->userId(),
            'is_registrar' => $user !== null && Gate::forUser($user)->allows('university.registrar'),
            'is_teacher' => $user !== null && Gate::forUser($user)->allows('university.teacher'),
            'careers' => CareerResource::collection($careers),
        ], $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/university/dashboard', operationId: 'universityDashboard', summary: 'Counters of the registrar dashboard', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Counters')])]
    public function dashboard(UniversityQueries $queries): JsonResponse
    {
        Gate::authorize('university.teacher');

        return $this->successResponse($queries->dashboard(), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/university/careers', operationId: 'universityCareersIndex', summary: 'Careers (filter degree_program_id, enrollment_status, cohort_year, q, order=admission)', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Careers')])]
    public function index(UniversityQueries $queries): JsonResponse
    {
        Gate::authorize('university.teacher');

        return $this->paged($queries->careers($this->filters(), $this->perPage()), CareerResource::class);
    }

    #[OA\Post(path: '/api/v1/university/careers', operationId: 'universityCareersStore', summary: 'Pre-enroll a student', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 201, description: 'Career')])]
    public function store(SaveCareerRequest $request, CareerHandler $handler): JsonResponse
    {
        Gate::authorize('university.registrar');

        return $this->createdResponse(new CareerResource($handler->preEnroll($request->validated(), $this->userId())), $this->message('career_saved'));
    }

    #[OA\Get(path: '/api/v1/university/careers/{id}', operationId: 'universityCareersShow', summary: 'One career with the averages and the program', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Career')])]
    public function show(string $id, UniversityQueries $queries): JsonResponse
    {
        $career = $queries->career($id);
        Gate::authorize('university.career', $career);

        return $this->successResponse(['career' => new CareerResource($career), 'program' => new ProgramResource($queries->program($career->degree_program_id))], $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/university/careers/{id}', operationId: 'universityCareersUpdate', summary: 'Change the personal and tax data of a career', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Career')])]
    public function update(SaveCareerRequest $request, string $id, CareerHandler $handler): JsonResponse
    {
        Gate::authorize('university.registrar');

        return $this->successResponse(new CareerResource($handler->update($id, $request->validated(), $this->userId())), $this->message('career_saved'));
    }

    #[OA\Post(path: '/api/v1/university/careers/rank-admissions', operationId: 'universityCareersRankAdmissions', summary: 'Rank the applicants of a cohort and admit them within the free seats (sliding list)', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Ranking')])]
    public function rankAdmissions(RankAdmissionsRequest $request, CareerHandler $handler): JsonResponse
    {
        Gate::authorize('university.registrar');
        $ranked = $handler->rankAdmissions((string) $request->validated('degree_program_id'), (int) $request->validated('cohort_year'), (int) $request->validated('seats'));

        return $this->successResponse(CareerResource::collection($ranked), $this->message('admission_ranked'));
    }

    #[OA\Post(path: '/api/v1/university/careers/{id}/matriculate', operationId: 'universityCareersMatriculate', summary: 'Matriculate an admitted student (assigns the matricola)', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Career')])]
    public function matriculate(string $id, CareerHandler $handler): JsonResponse
    {
        Gate::authorize('university.registrar');

        return $this->successResponse(new CareerResource($handler->matriculate($id, CarbonImmutable::today())), $this->message('matriculated'));
    }

    #[OA\Post(path: '/api/v1/university/careers/{id}/status', operationId: 'universityCareersStatus', summary: 'Change the enrollment status (suspension, withdrawal, repeating...)', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Career')])]
    public function status(ChangeStatusRequest $request, string $id, CareerHandler $handler): JsonResponse
    {
        Gate::authorize('university.registrar');

        return $this->successResponse(new CareerResource($handler->transition($id, EnrollmentStatus::from((string) $request->validated('status')), $request->validated('notes'))), $this->message('status_changed'));
    }

    #[OA\Post(path: '/api/v1/university/careers/{id}/renew', operationId: 'universityCareersRenew', summary: 'Annual renewal of the career', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Career')])]
    public function renew(RenewCareerRequest $request, string $id, CareerHandler $handler): JsonResponse
    {
        Gate::authorize('university.registrar');

        return $this->successResponse(new CareerResource($handler->renew($id, (string) $request->validated('academic_year'))), $this->message('renewed'));
    }

    #[OA\Post(path: '/api/v1/university/careers/{id}/switch-program', operationId: 'universityCareersSwitchProgram', summary: 'Switch to another degree program recognizing the passed exams', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Career')])]
    public function switchProgram(SwitchProgramRequest $request, string $id, CareerHandler $handler): JsonResponse
    {
        Gate::authorize('university.registrar');

        return $this->successResponse(new CareerResource($handler->switchProgram($id, (string) $request->validated('degree_program_id'), (array) $request->validated('recognitions', []))), $this->message('program_switched'));
    }

    #[OA\Post(path: '/api/v1/university/careers/{id}/transfer-in', operationId: 'universityCareersTransferIn', summary: 'Validate the credits of a student coming from another university', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Career')])]
    public function transferIn(TransferInRequest $request, string $id, CareerHandler $handler): JsonResponse
    {
        Gate::authorize('university.registrar');

        return $this->successResponse(new CareerResource($handler->incomingTransfer($id, (string) $request->validated('institution'), (array) $request->validated('items'), $request->validated('notes'))), $this->message('transfer_recorded'));
    }

    #[OA\Post(path: '/api/v1/university/careers/{id}/transfer-out', operationId: 'universityCareersTransferOut', summary: 'Record the transfer of a student to another university', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Career')])]
    public function transferOut(TransferOutRequest $request, string $id, CareerHandler $handler): JsonResponse
    {
        Gate::authorize('university.registrar');

        return $this->successResponse(new CareerResource($handler->outgoingTransfer($id, (string) $request->validated('institution'), $request->validated('notes'))), $this->message('transfer_recorded'));
    }

    #[OA\Get(path: '/api/v1/university/careers/{id}/events', operationId: 'universityCareersEvents', summary: 'Audit trail of the career life cycle', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Events')])]
    public function events(string $id, UniversityQueries $queries, CareerHandler $handler): JsonResponse
    {
        Gate::authorize('university.career', $queries->career($id));

        return $this->successResponse(CareerEventResource::collection($handler->events($id)), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/university/careers/{id}/transcript', operationId: 'universityCareersTranscript', summary: 'Electronic booklet with the averages', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Booklet')])]
    public function transcript(string $id, UniversityQueries $queries, TranscriptService $transcript): JsonResponse
    {
        $career = $queries->career($id);
        Gate::authorize('university.career', $career);

        return $this->successResponse([
            'career' => new CareerResource($career),
            'records' => TranscriptRecordResource::collection($transcript->records($id)),
            'courses' => CourseResource::collection(CourseModule::query()->whereIn('id', $transcript->records($id)->pluck('course_module_id'))->get()),
        ], $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/university/careers/{id}/catalog', operationId: 'universityCareersCatalog', summary: 'Catalog of the program of the career with the passed course ids', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Catalog')])]
    public function catalog(string $id, UniversityQueries $queries, TranscriptService $transcript): JsonResponse
    {
        $career = $queries->career($id);
        Gate::authorize('university.career', $career);
        $program = $queries->program($career->degree_program_id);

        return $this->successResponse([
            'program' => new ProgramResource($program),
            'courses' => CourseResource::collection(CourseModule::query()->where('degree_program_id', $program->id)->where('is_active', true)->orderBy('academic_year')->orderBy('semester')->orderBy('code')->get()),
            'prerequisites' => PrerequisiteResource::collection(ExamPrerequisite::query()->where('degree_program_id', $program->id)->get()),
            'passed_course_ids' => array_keys($transcript->passedCourseIds($career->id)),
        ], $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/university/careers/{id}/simulate-gpa', operationId: 'universityCareersSimulateGpa', summary: 'Stateless what-if: averages and graduation score with hypothetical exams', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Simulation')])]
    public function simulate(SimulateGpaRequest $request, string $id, UniversityQueries $queries, SimulatorService $simulator): JsonResponse
    {
        Gate::authorize('university.career', $queries->career($id));

        return $this->successResponse($simulator->simulate($id, (array) $request->validated('exams')), $this->message('simulated'));
    }
}
