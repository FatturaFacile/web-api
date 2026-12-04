<?php

declare(strict_types=1);

namespace Modules\PrivateSchoolManagement\Http\Controllers;

use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Routing\Controller;
use Modules\PrivateSchoolManagement\Events\StudentAttendanceRecorded;
use Modules\PrivateSchoolManagement\Models\ClassAttendanceLog;
use Modules\PrivateSchoolManagement\Models\ConferenceBooking;
use Modules\PrivateSchoolManagement\Models\ConferenceSlot;
use Modules\PrivateSchoolManagement\Models\SchoolClassLesson;
use Modules\PrivateSchoolManagement\Models\StudentGrade;
use Modules\PrivateSchoolManagement\Policies\ClassRegisterPolicy;
use Modules\PrivateSchoolManagement\Services\GradingScaleService;

class ClassRegisterController extends Controller
{
    public function __construct(
        private readonly GradingScaleService $gradingService,
        private readonly ClassRegisterPolicy $registerPolicy,
    ) {}

    public function signInLesson(Request $request): JsonResponse
    {
        $validated = $request->validate([
            'academic_year_id' => ['required', 'uuid'],
            'class_id' => ['required', 'uuid'],
            'subject_id' => ['required', 'uuid'],
            'lesson_date' => ['required', 'date'],
            'hour_slot' => ['required', 'integer', 'min:1', 'max:12'],
            'topic_covered' => ['required', 'string'],
            'homework_assigned' => ['nullable', 'string'],
            'disciplinary_notes' => ['nullable', 'string'],
        ]);

        $user = $request->user();
        if ($user === null || ! $this->registerPolicy->accessClassDidactics($user, $validated['class_id'], $validated['subject_id'])) {
            return response()->json(['message' => 'Forbidden'], 403);
        }

        $lesson = SchoolClassLesson::create([
            ...$validated,
            'tenant_id' => (string) $user->tenant_id,
            'teacher_id' => (string) $user->id,
            'signed_at' => CarbonImmutable::now(),
        ]);

        return response()->json(['data' => $lesson], 201);
    }

    public function recordAttendance(Request $request): JsonResponse
    {
        $validated = $request->validate([
            'lesson_id' => ['nullable', 'uuid'],
            'student_id' => ['required', 'uuid'],
            'class_id' => ['required', 'uuid'],
            'attendance_date' => ['required', 'date'],
            'status' => ['required', 'string', 'in:present,absent,late_entry,early_exit'],
        ]);

        $user = $request->user();
        if ($user === null || ! $this->registerPolicy->accessClassDidactics($user, $validated['class_id'])) {
            return response()->json(['message' => 'Forbidden'], 403);
        }

        $now = CarbonImmutable::now();
        $log = ClassAttendanceLog::create([
            ...$validated,
            'tenant_id' => (string) $user->tenant_id,
            'recorded_at' => $now,
            'parent_notified_at' => $validated['status'] !== 'present' ? $now : null,
        ]);

        if ($validated['status'] !== 'present') {
            StudentAttendanceRecorded::dispatch($log);
        }

        return response()->json(['data' => $log], 201);
    }

    public function justifyAttendance(Request $request, ClassAttendanceLog $attendanceLog): JsonResponse
    {
        $validated = $request->validate([
            'justification_reason' => ['required', 'string', 'max:64'],
            'justification_notes' => ['nullable', 'string'],
            'guardian_id' => ['required', 'uuid'],
        ]);

        $attendanceLog->update([
            'justification_reason' => $validated['justification_reason'],
            'justification_notes' => $validated['justification_notes'] ?? null,
            'justification_status' => 'pending',
            'justified_by_guardian_id' => $validated['guardian_id'],
        ]);

        return response()->json(['data' => $attendanceLog]);
    }

    public function reviewJustification(Request $request, ClassAttendanceLog $attendanceLog): JsonResponse
    {
        $validated = $request->validate([
            'decision' => ['required', 'string', 'in:approved,rejected'],
        ]);

        $user = $request->user();
        if ($user === null || ! $this->registerPolicy->accessClassDidactics($user, $attendanceLog->class_id)) {
            return response()->json(['message' => 'Forbidden'], 403);
        }

        $attendanceLog->update([
            'justification_status' => $validated['decision'],
            'reviewed_by_teacher_id' => (string) $user->id,
            'reviewed_at' => CarbonImmutable::now(),
        ]);

        return response()->json(['data' => $attendanceLog]);
    }

    public function storeGrade(Request $request): JsonResponse
    {
        $validated = $request->validate([
            'academic_year_id' => ['required', 'uuid'],
            'student_id' => ['required', 'uuid'],
            'class_id' => ['required', 'uuid'],
            'subject_id' => ['required', 'uuid'],
            'term_period' => ['required', 'string', 'max:32'],
            'grading_system' => ['required', 'string', 'in:it_decimal,ch_half_point,ib_diploma,a_level'],
            'raw_value' => ['required', 'string', 'max:16'],
            'weight' => ['sometimes', 'numeric', 'min:0.1'],
            'category' => ['sometimes', 'string', 'max:32'],
            'notes' => ['nullable', 'string'],
        ]);

        $user = $request->user();
        if ($user === null || ! $this->registerPolicy->accessClassDidactics($user, $validated['class_id'], $validated['subject_id'])) {
            return response()->json(['message' => 'Forbidden'], 403);
        }

        $numericScore = $this->gradingService->normalizeScore($validated['grading_system'], $validated['raw_value']);

        $grade = StudentGrade::create([
            ...$validated,
            'tenant_id' => (string) $user->tenant_id,
            'teacher_id' => (string) $user->id,
            'numeric_score' => $numericScore,
            'weight' => $validated['weight'] ?? 1.0,
            'category' => $validated['category'] ?? 'written',
            'graded_at' => CarbonImmutable::now(),
        ]);

        return response()->json(['data' => $grade], 201);
    }

    public function storeConferenceSlot(Request $request): JsonResponse
    {
        $validated = $request->validate([
            'academic_year_id' => ['required', 'uuid'],
            'slot_date' => ['required', 'date'],
            'start_time' => ['required', 'string', 'max:10'],
            'end_time' => ['required', 'string', 'max:10'],
            'max_bookings' => ['sometimes', 'integer', 'min:1'],
            'location_or_link' => ['nullable', 'string', 'max:255'],
        ]);

        $slot = ConferenceSlot::create([
            ...$validated,
            'tenant_id' => (string) $request->user()?->tenant_id,
            'teacher_id' => (string) $request->user()?->id,
            'status' => 'available',
        ]);

        return response()->json(['data' => $slot], 201);
    }

    public function bookConferenceSlot(Request $request, ConferenceSlot $slot): JsonResponse
    {
        $validated = $request->validate([
            'student_id' => ['required', 'uuid'],
            'guardian_id' => ['required', 'uuid'],
            'notes' => ['nullable', 'string'],
        ]);

        $currentCount = $slot->bookings()->where('status', 'confirmed')->count();
        if ($currentCount >= $slot->max_bookings) {
            return response()->json(['message' => 'Slot is fully booked'], 422);
        }

        $booking = ConferenceBooking::create([
            ...$validated,
            'tenant_id' => $slot->tenant_id,
            'slot_id' => $slot->id,
            'status' => 'confirmed',
            'booked_at' => CarbonImmutable::now(),
        ]);

        return response()->json(['data' => $booking], 201);
    }
}
