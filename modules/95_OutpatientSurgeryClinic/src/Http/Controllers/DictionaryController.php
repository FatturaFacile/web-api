<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\OutpatientSurgeryClinic\Application\Queries\ClinicQueries;
use Modules\OutpatientSurgeryClinic\Application\Services\ClinicDictionary;
use Modules\OutpatientSurgeryClinic\Http\Controllers\Concerns\InteractsWithClinic;
use Modules\OutpatientSurgeryClinic\Models\SurgicalProcedure;
use OpenApi\Attributes as OA;

/**
 * The dictionary of the vertical (every text of the SURGERY_CLINIC group of the translation store in the language of the request, plus the catalogues), the
 * dashboard and the synoptic board of the operating block. The frontend keeps no text of its own.
 */
final class DictionaryController extends Controller
{
    use ApiResponse;
    use InteractsWithClinic;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/verticals/surgery-clinic/dictionary', operationId: 'surgeryClinicVerticalDictionary', summary: 'Texts (it, de, fr, en) and catalogues of the outpatient surgery clinic vertical', security: self::SECURITY, tags: ['SurgeryClinic'], responses: [new OA\Response(response: 200, description: 'Dictionary')])]
    #[OA\Get(path: '/api/v1/surgery-clinic/dictionary', operationId: 'surgeryClinicVerticalDictionaryAlias', summary: 'Same dictionary under the module prefix', security: self::SECURITY, tags: ['SurgeryClinic'], responses: [new OA\Response(response: 200, description: 'Dictionary')])]
    public function dictionary(ClinicQueries $queries, ClinicDictionary $dictionary): JsonResponse
    {
        Gate::authorize('viewAny', SurgicalProcedure::class);

        $locale = $dictionary->language((string) app()->getLocale());

        return $this->successResponse(['locale' => $locale, 'texts' => $dictionary->texts($locale), 'catalogs' => $queries->catalogs()], $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/surgery-clinic/dashboard', operationId: 'surgeryClinicDashboard', summary: 'Clinic dashboard: procedures of the day, kits to sterilise, draft claims, payable fees', security: self::SECURITY, tags: ['SurgeryClinic'], responses: [new OA\Response(response: 200, description: 'Dashboard')])]
    public function dashboard(ClinicQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', SurgicalProcedure::class);

        return $this->successResponse($queries->dashboard(), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/surgery-clinic/board', operationId: 'surgeryClinicBoard', summary: 'Synoptic board of the operating block: rooms and recovery beds with the blocks of the day', security: self::SECURITY, tags: ['SurgeryClinic'], responses: [new OA\Response(response: 200, description: 'Board')])]
    public function board(Request $request, ClinicQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', SurgicalProcedure::class);

        $date = $request->query('date');

        return $this->successResponse($queries->board(is_string($date) ? $date : null, (int) $request->query('days', 1)), $this->message('board_loaded'));
    }

    #[OA\Get(path: '/api/v1/surgery-clinic/doctor-portal/dictionary', operationId: 'surgeryClinicDoctorPortalDictionary', summary: 'Texts of the vertical for the doctor portal (no clinic catalogues)', security: self::SECURITY, tags: ['SurgeryClinic'], responses: [new OA\Response(response: 200, description: 'Dictionary')])]
    public function doctorDictionary(ClinicDictionary $dictionary): JsonResponse
    {
        Gate::authorize('viewAny', SurgicalProcedure::class);

        $locale = $dictionary->language((string) app()->getLocale());

        return $this->successResponse(['locale' => $locale, 'texts' => $dictionary->texts($locale), 'catalogs' => []], $this->message('loaded'));
    }
}
