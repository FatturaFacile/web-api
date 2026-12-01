<?php

declare(strict_types=1);

namespace Modules\PrivateSchoolManagement\Http\Controllers;

use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Routing\Controller;
use Modules\PrivateSchoolManagement\Models\MinisterialExport;
use Modules\PrivateSchoolManagement\Services\MinisterialExportService;

class MinisterialExportController extends Controller
{
    public function __construct(
        private readonly MinisterialExportService $exportService,
    ) {}

    public function index(Request $request): JsonResponse
    {
        $tenantId = (string) $request->user()?->tenant_id;
        $exports = MinisterialExport::query()
            ->where('tenant_id', $tenantId)
            ->orderByDesc('generated_at')
            ->get();

        return response()->json(['data' => $exports]);
    }

    public function exportSidiMim(Request $request): JsonResponse
    {
        $validated = $request->validate([
            'academic_year_id' => ['required', 'uuid'],
            'format' => ['sometimes', 'string', 'in:csv,xml'],
        ]);

        $export = $this->exportService->generateSidiMimExport(
            (string) $request->user()?->tenant_id,
            $validated['academic_year_id'],
            $validated['format'] ?? 'csv',
            (string) $request->user()?->id,
        );

        return response()->json(['data' => $export], 201);
    }

    public function exportAde730(Request $request): JsonResponse
    {
        $validated = $request->validate([
            'tax_year' => ['required', 'integer', 'min:2020', 'max:2100'],
        ]);

        $export = $this->exportService->generateAde730Export(
            (string) $request->user()?->tenant_id,
            (int) $validated['tax_year'],
            (string) $request->user()?->id,
        );

        return response()->json(['data' => $export], 201);
    }

    public function exportUstBfs(Request $request): JsonResponse
    {
        $validated = $request->validate([
            'academic_year_id' => ['required', 'uuid'],
        ]);

        $export = $this->exportService->generateUstBfsExport(
            (string) $request->user()?->tenant_id,
            $validated['academic_year_id'],
            (string) $request->user()?->id,
        );

        return response()->json(['data' => $export], 201);
    }
}
