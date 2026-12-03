<?php

declare(strict_types=1);

namespace Modules\PrivateSchoolManagement\Http\Controllers;

use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Routing\Controller;
use Modules\PrivateSchoolManagement\Models\AcademicYear;
use Modules\PrivateSchoolManagement\Models\SchoolClass;
use Modules\PrivateSchoolManagement\Models\SchoolSubject;
use Modules\PrivateSchoolManagement\Models\TeacherAssignment;

class AcademicSetupController extends Controller
{
    public function indexAcademicYears(Request $request): JsonResponse
    {
        $tenantId = (string) $request->user()?->tenant_id;
        $years = AcademicYear::query()->where('tenant_id', $tenantId)->orderByDesc('start_date')->get();

        return response()->json(['data' => $years]);
    }

    public function storeAcademicYear(Request $request): JsonResponse
    {
        $validated = $request->validate([
            'code' => ['required', 'string', 'max:32'],
            'name' => ['required', 'string', 'max:120'],
            'start_date' => ['required', 'date'],
            'end_date' => ['required', 'date', 'after:start_date'],
            'is_active' => ['sometimes', 'boolean'],
            'grading_system' => ['sometimes', 'string', 'in:it_decimal,ch_half_point,ib_diploma,a_level'],
        ]);

        $year = AcademicYear::create([
            ...$validated,
            'tenant_id' => (string) $request->user()?->tenant_id,
        ]);

        return response()->json(['data' => $year], 201);
    }

    public function indexClasses(Request $request): JsonResponse
    {
        $tenantId = (string) $request->user()?->tenant_id;
        $classes = SchoolClass::query()
            ->where('tenant_id', $tenantId)
            ->when($request->query('academic_year_id'), fn ($q, $yearId) => $q->where('academic_year_id', $yearId))
            ->orderBy('code')
            ->get();

        return response()->json(['data' => $classes]);
    }

    public function storeClass(Request $request): JsonResponse
    {
        $validated = $request->validate([
            'academic_year_id' => ['required', 'uuid'],
            'code' => ['required', 'string', 'max:32'],
            'name' => ['required', 'string', 'max:120'],
            'school_level' => ['required', 'string', 'max:48'],
            'section' => ['nullable', 'string', 'max:16'],
            'track_code' => ['nullable', 'string', 'max:32'],
            'capacity' => ['sometimes', 'integer', 'min:1'],
            'homeroom_teacher_id' => ['nullable', 'uuid'],
        ]);

        $schoolClass = SchoolClass::create([
            ...$validated,
            'tenant_id' => (string) $request->user()?->tenant_id,
        ]);

        return response()->json(['data' => $schoolClass], 201);
    }

    public function indexSubjects(Request $request): JsonResponse
    {
        $tenantId = (string) $request->user()?->tenant_id;
        $subjects = SchoolSubject::query()->where('tenant_id', $tenantId)->orderBy('name')->get();

        return response()->json(['data' => $subjects]);
    }

    public function storeSubject(Request $request): JsonResponse
    {
        $validated = $request->validate([
            'code' => ['required', 'string', 'max:32'],
            'name' => ['required', 'string', 'max:120'],
            'school_level' => ['required', 'string', 'max:48'],
            'default_weight' => ['sometimes', 'numeric', 'min:0.1'],
            'is_mandatory' => ['sometimes', 'boolean'],
        ]);

        $subject = SchoolSubject::create([
            ...$validated,
            'tenant_id' => (string) $request->user()?->tenant_id,
        ]);

        return response()->json(['data' => $subject], 201);
    }

    public function indexTeacherAssignments(Request $request): JsonResponse
    {
        $tenantId = (string) $request->user()?->tenant_id;
        $assignments = TeacherAssignment::query()
            ->where('tenant_id', $tenantId)
            ->with(['schoolClass', 'subject'])
            ->get();

        return response()->json(['data' => $assignments]);
    }

    public function storeTeacherAssignment(Request $request): JsonResponse
    {
        $validated = $request->validate([
            'academic_year_id' => ['required', 'uuid'],
            'class_id' => ['required', 'uuid'],
            'subject_id' => ['required', 'uuid'],
            'teacher_id' => ['required', 'uuid'],
            'weekly_hours' => ['sometimes', 'integer', 'min:1'],
            'is_council_member' => ['sometimes', 'boolean'],
        ]);

        $assignment = TeacherAssignment::create([
            ...$validated,
            'tenant_id' => (string) $request->user()?->tenant_id,
        ]);

        return response()->json(['data' => $assignment], 201);
    }
}
