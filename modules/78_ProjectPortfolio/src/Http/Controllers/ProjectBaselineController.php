<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Http\Controllers;

use Illuminate\Http\JsonResponse;
use Illuminate\Routing\Controller;
use Modules\ProjectPortfolio\Commands\CaptureProjectBaselineCommand;
use Modules\ProjectPortfolio\Http\Requests\CaptureBaselineRequest;
use Modules\ProjectPortfolio\Http\Resources\ProjectBaselineResource;
use Modules\ProjectPortfolio\Models\Project;
use Modules\ProjectPortfolio\Models\ProjectBaseline;
use Modules\ProjectPortfolio\Queries\GetProjectBaselineVarianceQuery;

final class ProjectBaselineController extends Controller
{
    public function store(
        CaptureBaselineRequest $request,
        Project $project,
        CaptureProjectBaselineCommand $command,
    ): JsonResponse {
        $baseline = $command->handle(
            $project,
            (string) $request->validated('name'),
            $request->user()?->id !== null ? (string) $request->user()->id : null,
        );

        return response()->json([
            'success' => true,
            'message' => 'Project baseline captured.',
            'data' => new ProjectBaselineResource($baseline),
        ], 201);
    }

    public function variance(
        Project $project,
        ProjectBaseline $baseline,
        GetProjectBaselineVarianceQuery $query,
    ): JsonResponse {
        $project->ensureOwns($baseline);

        $result = $query->handle($project, $baseline);

        return response()->json([
            'success' => true,
            'message' => 'Baseline variance calculated.',
            'data' => [
                'baseline' => new ProjectBaselineResource($result['baseline']),
                'summary' => $result['summary'],
                'rows' => $result['rows'],
            ],
        ]);
    }
}
