<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\UniversitySis\Application\Handlers\CurriculumHandler;
use Modules\UniversitySis\Application\Queries\UniversityQueries;
use Modules\UniversitySis\Http\Controllers\Concerns\InteractsWithUniversity;
use Modules\UniversitySis\Http\Requests\SaveCourseRequest;
use Modules\UniversitySis\Http\Requests\SavePrerequisiteRequest;
use Modules\UniversitySis\Http\Requests\SaveProgramRequest;
use Modules\UniversitySis\Http\Resources\CourseResource;
use Modules\UniversitySis\Http\Resources\PrerequisiteResource;
use Modules\UniversitySis\Http\Resources\ProgramResource;
use Modules\UniversitySis\Models\CourseModule;
use Modules\UniversitySis\Models\ExamPrerequisite;
use OpenApi\Attributes as OA;

/**
 * Degree programs, the course catalog and the prerequisite matrix.
 */
final class ProgramController extends Controller
{
    use ApiResponse;
    use InteractsWithUniversity;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/university/programs', operationId: 'universityProgramsIndex', summary: 'Degree programs (filter jurisdiction, level, is_active, q)', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Degree programs')])]
    public function index(UniversityQueries $queries): JsonResponse
    {
        return $this->paged($queries->programs($this->filters(), $this->perPage()), ProgramResource::class);
    }

    #[OA\Post(path: '/api/v1/university/programs', operationId: 'universityProgramsStore', summary: 'Create a degree program of a cohort', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 201, description: 'Degree program')])]
    public function store(SaveProgramRequest $request, CurriculumHandler $handler): JsonResponse
    {
        Gate::authorize('university.registrar');

        return $this->createdResponse(new ProgramResource($handler->createProgram($request->validated(), $this->userId())), $this->message('program_saved'));
    }

    #[OA\Get(path: '/api/v1/university/programs/{id}', operationId: 'universityProgramsShow', summary: 'One degree program', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Degree program')])]
    public function show(string $id, UniversityQueries $queries): JsonResponse
    {
        return $this->successResponse(new ProgramResource($queries->program($id)), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/university/programs/{id}', operationId: 'universityProgramsUpdate', summary: 'Change a degree program', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Degree program')])]
    public function update(SaveProgramRequest $request, string $id, CurriculumHandler $handler): JsonResponse
    {
        Gate::authorize('university.registrar');

        return $this->successResponse(new ProgramResource($handler->updateProgram($id, $request->validated(), $this->userId())), $this->message('program_saved'));
    }

    #[OA\Delete(path: '/api/v1/university/programs/{id}', operationId: 'universityProgramsDestroy', summary: 'Delete a degree program without students', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, CurriculumHandler $handler): JsonResponse
    {
        Gate::authorize('university.registrar');
        $handler->deleteProgram($id);

        return $this->successResponse(null, $this->message('program_deleted'));
    }

    #[OA\Get(path: '/api/v1/university/programs/{id}/catalog', operationId: 'universityProgramsCatalog', summary: 'Program with its courses and the prerequisite matrix', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Catalog')])]
    public function catalog(string $id, UniversityQueries $queries): JsonResponse
    {
        $program = $queries->program($id);

        return $this->successResponse([
            'program' => new ProgramResource($program),
            'courses' => CourseResource::collection(CourseModule::query()->where('degree_program_id', $program->id)->orderBy('academic_year')->orderBy('semester')->orderBy('code')->get()),
            'prerequisites' => PrerequisiteResource::collection(ExamPrerequisite::query()->where('degree_program_id', $program->id)->get()),
        ], $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/university/courses', operationId: 'universityCoursesIndex', summary: 'Courses (filter degree_program_id, academic_year, semester, taf_or_category, teacher_id, q)', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Courses')])]
    public function courses(UniversityQueries $queries): JsonResponse
    {
        return $this->paged($queries->courses($this->filters(), $this->perPage(100)), CourseResource::class);
    }

    #[OA\Post(path: '/api/v1/university/courses', operationId: 'universityCoursesStore', summary: 'Add a course to the catalog', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 201, description: 'Course')])]
    public function storeCourse(SaveCourseRequest $request, CurriculumHandler $handler): JsonResponse
    {
        Gate::authorize('university.registrar');

        return $this->createdResponse(new CourseResource($handler->createCourse($request->validated(), $this->userId())), $this->message('course_saved'));
    }

    #[OA\Put(path: '/api/v1/university/courses/{id}', operationId: 'universityCoursesUpdate', summary: 'Change a course', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Course')])]
    public function updateCourse(SaveCourseRequest $request, string $id, CurriculumHandler $handler): JsonResponse
    {
        Gate::authorize('university.registrar');

        return $this->successResponse(new CourseResource($handler->updateCourse($id, $request->validated(), $this->userId())), $this->message('course_saved'));
    }

    #[OA\Delete(path: '/api/v1/university/courses/{id}', operationId: 'universityCoursesDestroy', summary: 'Delete a course that is not in any booklet', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroyCourse(string $id, CurriculumHandler $handler): JsonResponse
    {
        Gate::authorize('university.registrar');
        $handler->deleteCourse($id);

        return $this->successResponse(null, $this->message('course_deleted'));
    }

    #[OA\Post(path: '/api/v1/university/prerequisites', operationId: 'universityPrerequisitesStore', summary: 'Add or change an edge of the prerequisite matrix (cycles are refused)', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 201, description: 'Prerequisite')])]
    public function storePrerequisite(SavePrerequisiteRequest $request, CurriculumHandler $handler): JsonResponse
    {
        Gate::authorize('university.registrar');

        return $this->createdResponse(new PrerequisiteResource($handler->savePrerequisite($request->validated(), $this->userId())), $this->message('prerequisite_saved'));
    }

    #[OA\Delete(path: '/api/v1/university/prerequisites/{id}', operationId: 'universityPrerequisitesDestroy', summary: 'Remove an edge of the prerequisite matrix', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroyPrerequisite(string $id, CurriculumHandler $handler): JsonResponse
    {
        Gate::authorize('university.registrar');
        $handler->deletePrerequisite($id);

        return $this->successResponse(null, $this->message('prerequisite_deleted'));
    }
}
