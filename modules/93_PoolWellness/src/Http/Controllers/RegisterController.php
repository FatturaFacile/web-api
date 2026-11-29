<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\PoolWellness\Application\Actions\GenerateSanitarySelfControlRegisterAction;
use Modules\PoolWellness\Application\Handlers\RegisterEntryHandler;
use Modules\PoolWellness\Application\Services\PoolTexts;
use Modules\PoolWellness\Domain\Enums\ReadingParameter;
use Modules\PoolWellness\Http\Controllers\Concerns\InteractsWithPool;
use Modules\PoolWellness\Http\Requests\RegisterEntryRequest;
use Modules\PoolWellness\Models\RegisterEntry;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\StreamedResponse;

/**
 * Sanitary self-control register (UNI 10637 in Italy, SIA 385/9 in Switzerland): the filtered ledger, the manual entries and the CSV export.
 */
final class RegisterController extends Controller
{
    use ApiResponse;
    use InteractsWithPool;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/verticals/pool-wellness/register', operationId: 'poolWellnessRegisterIndex', summary: 'Self-control register: water tests, backwashes, make-up and corrective actions with out-of-spec parameters', security: self::SECURITY, tags: ['Pool Wellness'], responses: [new OA\Response(response: 200, description: 'Register')])]
    public function index(GenerateSanitarySelfControlRegisterAction $action): JsonResponse
    {
        Gate::authorize('viewAny', RegisterEntry::class);
        $perPage = $this->perPage(50);
        $page = max(1, (int) request()->query('page', 1));
        $register = $action->execute($this->filters(), $page, $perPage);

        return $this->successResponse(
            ['summary' => $register['summary'], 'entries' => $register['entries']],
            $this->message('listed'),
            200,
            ['current_page' => $page, 'per_page' => $perPage, 'total' => $register['total'], 'last_page' => max(1, (int) ceil($register['total'] / $perPage))],
        );
    }

    #[OA\Post(path: '/api/v1/verticals/pool-wellness/register/entries', operationId: 'poolWellnessRegisterEntriesStore', summary: 'Enter a backwash, make-up, sanitization, corrective action or inspection', security: self::SECURITY, tags: ['Pool Wellness'], responses: [new OA\Response(response: 201, description: 'Entry')])]
    public function store(RegisterEntryRequest $request, RegisterEntryHandler $handler, GenerateSanitarySelfControlRegisterAction $action): JsonResponse
    {
        Gate::authorize('create', RegisterEntry::class);
        $entry = $handler->create($request->validated(), $this->userId());
        $row = $action->entries(['installation_id' => (string) $entry->installation_id, 'entry_type' => $entry->entry_type->value, 'from' => $entry->recorded_at->toDateString(), 'to' => $entry->recorded_at->toDateString()])
            ->firstWhere('id', (string) $entry->id);

        return $this->createdResponse($row, $this->message('entry_saved'));
    }

    #[OA\Get(path: '/api/v1/verticals/pool-wellness/register/export', operationId: 'poolWellnessRegisterExport', summary: 'CSV export of the self-control register for the inspection authority', security: self::SECURITY, tags: ['Pool Wellness'], responses: [new OA\Response(response: 200, description: 'CSV file')])]
    public function export(GenerateSanitarySelfControlRegisterAction $action, PoolTexts $texts): StreamedResponse
    {
        Gate::authorize('viewAny', RegisterEntry::class);
        $rows = $action->entries($this->filters());
        $keys = ReadingParameter::values();
        $headers = array_merge(
            [$texts->t('POOL.REPORT.RECORDED_AT'), $texts->t('POOL.REPORT.INSTALLATION'), $texts->t('POOL.REPORT.ENTRY_TYPE')],
            array_map(fn (string $key): string => $texts->t('POOL.PARAM.'.$key), $keys),
            [$texts->t('POOL.REPORT.LSI_STATE'), $texts->t('POOL.REPORT.STATUS'), $texts->t('POOL.REPORT.OUT_OF_SPEC'), $texts->t('POOL.REPORT.QUANTITY_M3'), $texts->t('POOL.REPORT.OPERATOR'), $texts->t('POOL.REPORT.NOTES')],
        );

        return response()->streamDownload(function () use ($rows, $headers, $keys, $texts): void {
            $out = fopen('php://output', 'w');
            // A cell that starts like a formula is neutralised for spreadsheets.
            $safe = static fn (string $cell): string => $cell !== '' && in_array($cell[0], ['=', '+', '-', '@'], true) ? "'".$cell : $cell;
            fputcsv($out, $headers, ';');

            foreach ($rows as $row) {
                $readings = (array) ($row['readings'] ?? []);
                fputcsv($out, array_map($safe, array_merge(
                    [$row['recorded_at'], $row['installation_name'], $texts->t('POOL.V.'.$row['entry_type'])],
                    array_map(static fn (string $key): string => isset($readings[$key]) ? (string) $readings[$key] : '', $keys),
                    [
                        $row['lsi_state'] === null ? '' : $texts->t('POOL.V.'.$row['lsi_state']),
                        $row['compliance_status'] === null ? '' : $texts->t('POOL.V.'.$row['compliance_status']),
                        implode(', ', array_map(fn (string $key): string => $texts->t('POOL.PARAM.'.$key), $row['out_of_spec_parameters'])),
                        $row['quantity_m3'] === null ? '' : (string) $row['quantity_m3'],
                        (string) $row['operator_name'],
                        (string) $row['notes'],
                    ],
                )), ';');
            }

            fclose($out);
        }, 'self-control-register-'.now()->format('Ymd').'.csv', ['Content-Type' => 'text/csv; charset=UTF-8']);
    }
}
