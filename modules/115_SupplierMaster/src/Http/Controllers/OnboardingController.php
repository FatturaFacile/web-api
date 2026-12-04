<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Response;
use Illuminate\Support\Facades\Gate;
use Modules\Procurement\Http\Controllers\Concerns\ProcurementControllerHelpers;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierMaster\Http\Requests\DecideOnboardingRequest;
use Modules\SupplierMaster\Http\Requests\SaveAnswersRequest;
use Modules\SupplierMaster\Http\Resources\OnboardingResource;
use Modules\SupplierMaster\Models\Onboarding;
use Modules\SupplierMaster\Services\OnboardingService;

/**
 * Supplier onboarding: document collection, ESG / compliance questionnaire, submission and the decision of the compliance
 * officer.
 */
final class OnboardingController extends Controller
{
    use ProcurementControllerHelpers;

    public function __construct(private readonly OnboardingService $onboardings) {}

    public function show(string $id): JsonResponse
    {
        $onboarding = $this->onboardings->current(Supplier::query()->findOrFail($id));

        return response()->json(['data' => $onboarding === null ? null : (new OnboardingResource($onboarding))->resolve()]);
    }

    public function start(Request $request, string $id): JsonResponse
    {
        $supplier = Supplier::query()->findOrFail($id);
        $this->authorize('update', $supplier);

        return (new OnboardingResource($this->onboardings->start($supplier, $this->actorId($request))))->response()->setStatusCode(Response::HTTP_CREATED);
    }

    public function saveAnswers(SaveAnswersRequest $request, string $id): OnboardingResource
    {
        $onboarding = Onboarding::query()->findOrFail($id);
        $this->authorize('update', $onboarding->supplier);

        return new OnboardingResource($this->onboardings->saveAnswers($onboarding, $request->validated('answers')));
    }

    public function submit(Request $request, string $id): OnboardingResource
    {
        $onboarding = Onboarding::query()->findOrFail($id);
        $this->authorize('update', $onboarding->supplier);

        return new OnboardingResource($this->onboardings->submit($onboarding, $this->actorId($request)));
    }

    public function decide(DecideOnboardingRequest $request, string $id): OnboardingResource
    {
        Gate::authorize('supplier-master.decide');
        $onboarding = Onboarding::query()->findOrFail($id);

        return new OnboardingResource($this->onboardings->decide(
            $onboarding,
            $request->input('decision') === 'approve',
            $request->input('notes'),
            (string) $this->actorId($request),
            ['ip' => $request->ip(), 'user_agent' => $request->userAgent()],
        ));
    }
}
