<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\UniversitySis\Application\Commands\CloseExamMinutesWithTeacherSignatureAndRecomputeGpaCommand;
use Modules\UniversitySis\Application\Handlers\CloseExamMinutesHandler;
use Modules\UniversitySis\Application\Handlers\ExamHandler;
use Modules\UniversitySis\Application\Queries\UniversityQueries;
use Modules\UniversitySis\Application\Queries\ValidateExamBookingEligibilityQuery;
use Modules\UniversitySis\Application\Queries\ValidateExamBookingEligibilityQueryHandler;
use Modules\UniversitySis\Domain\Enums\StudentDecision;
use Modules\UniversitySis\Http\Controllers\Concerns\InteractsWithUniversity;
use Modules\UniversitySis\Http\Requests\BookExamRequest;
use Modules\UniversitySis\Http\Requests\CloseMinutesRequest;
use Modules\UniversitySis\Http\Requests\CompleteSurveyRequest;
use Modules\UniversitySis\Http\Requests\DecisionRequest;
use Modules\UniversitySis\Http\Requests\EnterGradesRequest;
use Modules\UniversitySis\Http\Requests\SaveSessionRequest;
use Modules\UniversitySis\Http\Resources\ExamBookingResource;
use Modules\UniversitySis\Http\Resources\ExamSessionResource;
use OpenApi\Attributes as OA;

/**
 * Exam sessions, the teacher grading console with the FEQ sealed minutes, and the student booking board with the live eligibility checks, the ANVUR
 * survey and the accept or reject decision on a published grade.
 */
final class ExamController extends Controller
{
    use ApiResponse;
    use InteractsWithUniversity;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/university/exam-sessions', operationId: 'universityExamSessionsIndex', summary: 'Exam sessions (filter course_module_id, status, academic_year, upcoming); a teacher sees the sessions of the own courses', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Sessions')])]
    public function index(UniversityQueries $queries): JsonResponse
    {
        Gate::authorize('university.teacher');
        $filters = $this->filters();

        if (! Gate::allows('university.registrar')) {
            $filters['teacher_id'] = $this->userId();
        }

        return $this->paged($queries->sessions($filters, $this->perPage()), ExamSessionResource::class);
    }

    #[OA\Post(path: '/api/v1/university/exam-sessions', operationId: 'universityExamSessionsStore', summary: 'Create an exam session', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 201, description: 'Session')])]
    public function store(SaveSessionRequest $request, ExamHandler $handler, UniversityQueries $queries): JsonResponse
    {
        Gate::authorize('university.teacher');
        $course = $queries->course((string) $request->validated('course_module_id'));

        if (! Gate::allows('university.registrar') && (string) $course->teacher_id !== (string) $this->userId()) {
            abort(403);
        }

        return $this->createdResponse(new ExamSessionResource($handler->createSession($request->validated(), $this->userId())->load('course')), $this->message('session_saved'));
    }

    #[OA\Put(path: '/api/v1/university/exam-sessions/{id}', operationId: 'universityExamSessionsUpdate', summary: 'Change an exam session before the grades are published', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Session')])]
    public function update(SaveSessionRequest $request, string $id, ExamHandler $handler, UniversityQueries $queries): JsonResponse
    {
        Gate::authorize('university.session', $queries->session($id));

        return $this->successResponse(new ExamSessionResource($handler->updateSession($id, $request->validated(), $this->userId())->load('course')), $this->message('session_saved'));
    }

    #[OA\Delete(path: '/api/v1/university/exam-sessions/{id}', operationId: 'universityExamSessionsDestroy', summary: 'Delete a session without bookings', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, ExamHandler $handler, UniversityQueries $queries): JsonResponse
    {
        Gate::authorize('university.session', $queries->session($id));
        $handler->deleteSession($id);

        return $this->successResponse(null, $this->message('session_deleted'));
    }

    #[OA\Post(path: '/api/v1/university/exam-sessions/{id}/close-booking', operationId: 'universityExamSessionsCloseBooking', summary: 'Close the bookings of a session', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Session')])]
    public function closeBooking(string $id, ExamHandler $handler, UniversityQueries $queries): JsonResponse
    {
        Gate::authorize('university.session', $queries->session($id));

        return $this->successResponse(new ExamSessionResource($handler->closeBooking($id)->load('course')), $this->message('booking_closed'));
    }

    #[OA\Get(path: '/api/v1/university/exam-sessions/{id}/bookings', operationId: 'universityExamSessionsBookings', summary: 'Bookings of a session with the grades and the student decisions', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Bookings')])]
    public function bookings(string $id, ExamHandler $handler, UniversityQueries $queries): JsonResponse
    {
        Gate::authorize('university.session', $queries->session($id));

        return $this->successResponse(ExamBookingResource::collection($handler->bookings($id)), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/university/exam-sessions/{id}/grades', operationId: 'universityExamSessionsGrades', summary: 'Enter the grades (18-30L or 1.0-6.0; null = absent)', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Bookings')])]
    public function grades(EnterGradesRequest $request, string $id, ExamHandler $handler, UniversityQueries $queries): JsonResponse
    {
        Gate::authorize('university.session', $queries->session($id));

        return $this->successResponse(ExamBookingResource::collection($handler->enterGrades($id, (array) $request->validated('grades'))), $this->message('grades_saved'));
    }

    #[OA\Post(path: '/api/v1/university/exam-sessions/{id}/publish-grades', operationId: 'universityExamSessionsPublish', summary: 'Publish the grades and open the decision window of the students', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Session')])]
    public function publish(string $id, ExamHandler $handler, UniversityQueries $queries): JsonResponse
    {
        Gate::authorize('university.session', $queries->session($id));

        return $this->successResponse(new ExamSessionResource($handler->publishGrades($id)->load('course')), $this->message('grades_published'));
    }

    #[OA\Post(path: '/api/v1/university/exam-sessions/{id}/apply-silent-consent', operationId: 'universityExamSessionsSilentConsent', summary: 'Accept the grades whose decision window is over (silent consent)', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Count')])]
    public function silentConsent(string $id, ExamHandler $handler, UniversityQueries $queries): JsonResponse
    {
        Gate::authorize('university.session', $queries->session($id));

        return $this->successResponse(['accepted' => $handler->applySilentConsent($id)], $this->message('silent_consent_applied'));
    }

    #[OA\Post(path: '/api/v1/university/exam-sessions/{id}/close-minutes', operationId: 'universityExamSessionsCloseMinutes', summary: 'Sign (FEQ) and seal the minutes, record the passed exams and recompute the averages', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Session')])]
    public function closeMinutes(CloseMinutesRequest $request, string $id, CloseExamMinutesHandler $handler, UniversityQueries $queries): JsonResponse
    {
        Gate::authorize('university.session', $queries->session($id));
        $session = $handler->handle(new CloseExamMinutesWithTeacherSignatureAndRecomputeGpaCommand(
            $id,
            (string) $this->userId(),
            (string) $request->validated('signer_name'),
            (string) $request->validated('certificate_serial'),
            (string) $request->validated('certificate_issuer'),
            Gate::allows('university.registrar'),
        ));

        return $this->successResponse(new ExamSessionResource($session->load('course')), $this->message('minutes_closed'));
    }

    #[OA\Get(path: '/api/v1/university/exam-sessions/{id}/verify-seal', operationId: 'universityExamSessionsVerifySeal', summary: 'Verify that the sealed minutes were not altered', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Verification')])]
    public function verifySeal(string $id, CloseExamMinutesHandler $handler, UniversityQueries $queries): JsonResponse
    {
        Gate::authorize('university.session', $queries->session($id));

        return $this->successResponse(['valid' => $handler->verify($id)], $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/university/careers/{id}/exam-board', operationId: 'universityCareersExamBoard', summary: 'Open exam sessions of the program with the four live eligibility checks', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Board')])]
    public function board(string $id, ExamHandler $handler, UniversityQueries $queries): JsonResponse
    {
        Gate::authorize('university.career', $queries->career($id));
        $board = array_map(static fn (array $row): array => [
            'session' => new ExamSessionResource($row['session']),
            'eligibility' => $row['eligibility'],
            'booking' => $row['booking'] === null ? null : new ExamBookingResource($row['booking']),
        ], $handler->board($id));

        return $this->successResponse($board, $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/university/careers/{id}/bookings', operationId: 'universityCareersBookings', summary: 'Exam bookings of a career', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Bookings')])]
    public function careerBookings(string $id, ExamHandler $handler, UniversityQueries $queries): JsonResponse
    {
        Gate::authorize('university.career', $queries->career($id));

        return $this->successResponse(ExamBookingResource::collection($handler->bookingsOfCareer($id)), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/university/exam-sessions/{id}/eligibility', operationId: 'universityExamSessionsEligibility', summary: 'Eligibility checks of a career for a session (query career_id)', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Checks')])]
    public function eligibility(string $id, ValidateExamBookingEligibilityQueryHandler $handler, UniversityQueries $queries): JsonResponse
    {
        $career = $queries->career((string) request()->query('career_id'));
        Gate::authorize('university.career', $career);

        return $this->successResponse($handler->handle(new ValidateExamBookingEligibilityQuery($career->id, $id)), $this->message('eligibility_checked'));
    }

    #[OA\Post(path: '/api/v1/university/exam-sessions/{id}/bookings', operationId: 'universityExamSessionsBook', summary: 'Book a session (the four eligibility conditions must hold)', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 201, description: 'Booking')])]
    public function book(BookExamRequest $request, string $id, ExamHandler $handler, UniversityQueries $queries): JsonResponse
    {
        Gate::authorize('university.career', $queries->career((string) $request->validated('career_id')));

        return $this->createdResponse(new ExamBookingResource($handler->book($id, (string) $request->validated('career_id'), $this->userId())), $this->message('booked'));
    }

    #[OA\Delete(path: '/api/v1/university/bookings/{id}', operationId: 'universityBookingsCancel', summary: 'Cancel a booking before the session is graded', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Booking')])]
    public function cancel(string $id, ExamHandler $handler, UniversityQueries $queries): JsonResponse
    {
        Gate::authorize('university.career', $queries->career($queries->booking($id)->student_career_id));

        return $this->successResponse(new ExamBookingResource($handler->cancel($id)), $this->message('booking_cancelled'));
    }

    #[OA\Post(path: '/api/v1/university/bookings/{id}/decision', operationId: 'universityBookingsDecision', summary: 'Accept or reject a published passing grade within the window', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 200, description: 'Booking')])]
    public function decide(DecisionRequest $request, string $id, ExamHandler $handler, UniversityQueries $queries): JsonResponse
    {
        Gate::authorize('university.career', $queries->career($queries->booking($id)->student_career_id));

        return $this->successResponse(new ExamBookingResource($handler->decide($id, StudentDecision::from((string) $request->validated('decision')))), $this->message('decision_saved'));
    }

    #[OA\Post(path: '/api/v1/university/careers/{id}/anvur-surveys', operationId: 'universityCareersAnvurSurvey', summary: 'Complete the anonymous ANVUR teaching evaluation of a course', security: self::SECURITY, tags: ['University SIS'], responses: [new OA\Response(response: 201, description: 'Completion')])]
    public function survey(CompleteSurveyRequest $request, string $id, ExamHandler $handler, UniversityQueries $queries): JsonResponse
    {
        Gate::authorize('university.career', $queries->career($id));
        $survey = $handler->completeSurvey($id, (string) $request->validated('course_module_id'), (string) $request->validated('academic_year'), (array) $request->validated('answers'));

        return $this->createdResponse(['id' => $survey->id, 'course_module_id' => $survey->course_module_id, 'academic_year' => $survey->academic_year, 'completed_at' => $survey->completed_at->toIso8601String()], $this->message('survey_completed'));
    }
}
