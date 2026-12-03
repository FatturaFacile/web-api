<?php

declare(strict_types=1);

namespace Modules\PrivateSchoolManagement\Http\Controllers;

use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Routing\Controller;
use Illuminate\Support\Facades\Gate;
use Modules\PrivateSchoolManagement\Models\ReportCardSubject;
use Modules\PrivateSchoolManagement\Models\TermReportCard;

class ReportCardScrutinyController extends Controller
{
    public function index(Request $request): JsonResponse
    {
        $tenantId = (string) $request->user()?->tenant_id;
        $cards = TermReportCard::query()
            ->where('tenant_id', $tenantId)
            ->when($request->query('class_id'), fn ($q, $c) => $q->where('class_id', $c))
            ->with(['student', 'subjects.subject'])
            ->get();

        return response()->json(['data' => $cards]);
    }

    public function storeScrutiny(Request $request): JsonResponse
    {
        $validated = $request->validate([
            'academic_year_id' => ['required', 'uuid'],
            'student_id' => ['required', 'uuid'],
            'class_id' => ['required', 'uuid'],
            'term_period' => ['required', 'string', 'max:32'],
            'conduct_grade' => ['nullable', 'numeric', 'min:1', 'max:10'],
            'school_credits' => ['nullable', 'integer', 'min:0', 'max:40'],
            'global_evaluation' => ['nullable', 'string'],
            'outcome' => ['required', 'string', 'in:promoted,remediation,retained'],
            'subjects' => ['required', 'array'],
            'subjects.*.subject_id' => ['required', 'uuid'],
            'subjects.*.proposed_mark' => ['nullable', 'numeric'],
            'subjects.*.ratified_mark' => ['nullable', 'numeric'],
            'subjects.*.teacher_notes' => ['nullable', 'string'],
        ]);

        $tenantId = (string) $request->user()?->tenant_id;

        $card = TermReportCard::create([
            'tenant_id' => $tenantId,
            'academic_year_id' => $validated['academic_year_id'],
            'student_id' => $validated['student_id'],
            'class_id' => $validated['class_id'],
            'term_period' => $validated['term_period'],
            'status' => 'draft',
            'conduct_grade' => $validated['conduct_grade'] ?? null,
            'school_credits' => $validated['school_credits'] ?? null,
            'global_evaluation' => $validated['global_evaluation'] ?? null,
            'outcome' => $validated['outcome'],
        ]);

        foreach ($validated['subjects'] as $sub) {
            ReportCardSubject::create([
                'tenant_id' => $tenantId,
                'report_card_id' => $card->id,
                'subject_id' => $sub['subject_id'],
                'proposed_mark' => $sub['proposed_mark'] ?? null,
                'ratified_mark' => $sub['ratified_mark'] ?? $sub['proposed_mark'] ?? null,
                'teacher_notes' => $sub['teacher_notes'] ?? null,
            ]);
        }

        return response()->json(['data' => $card->load('subjects')], 201);
    }

    public function ratifyAndPublish(Request $request, TermReportCard $reportCard): JsonResponse
    {
        Gate::authorize('ratifyAndSign', $reportCard);
        $now = CarbonImmutable::now();

        $signaturePayload = "{$reportCard->id}|{$reportCard->student_id}|{$reportCard->outcome}|{$now->toIso8601String()}";
        $reportCard->update([
            'status' => 'published',
            'principal_signature_hash' => hash('sha256', $signaturePayload),
            'signed_by_principal_id' => (string) $request->user()?->id,
            'signed_at' => $now,
            'published_at' => $now,
        ]);

        return response()->json(['data' => $reportCard]);
    }

    public function markFamilyRead(TermReportCard $reportCard): JsonResponse
    {
        if ($reportCard->family_read_at === null) {
            $reportCard->update(['family_read_at' => CarbonImmutable::now()]);
        }

        return response()->json(['data' => $reportCard]);
    }
}
