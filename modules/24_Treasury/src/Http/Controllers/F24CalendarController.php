<?php

declare(strict_types=1);

namespace Modules\Treasury\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response;
use Modules\Treasury\Http\Requests\F24DeadlinesRequest;
use Modules\Treasury\Models\F24Delegation;
use Modules\Treasury\Services\F24\F24DeadlineCalendar;
use Modules\Treasury\Services\F24\F24SummaryPdfService;
use OpenApi\Attributes as OA;

/**
 * The calendar of the recurring F24 deadlines and the printable summary of a delegation.
 */
final class F24CalendarController extends Controller
{
    use ApiResponse;

    public function __construct(private readonly F24DeadlineCalendar $calendar, private readonly F24SummaryPdfService $summaries) {}

    #[OA\Get(path: '/api/v1/treasury/f24/deadlines', operationId: 'listTreasuryF24Deadlines', summary: 'F24 deadline calendar', description: 'The recurring statutory F24 deadlines of a year (VAT, withholding, income tax, stamp duty on e-invoices) moved to the next working day, each with the delegations of the company paid on that date. Ordinary dates only: a decree can postpone them.', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Treasury F24'], parameters: [
        new OA\Parameter(name: 'year', in: 'query', required: false, schema: new OA\Schema(type: 'integer', example: 2027)),
    ], responses: [
        new OA\Response(response: 200, description: 'The deadlines of the year, in date order', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
    ])]
    public function deadlines(F24DeadlinesRequest $request): JsonResponse
    {
        $year = $request->year();
        $delegations = F24Delegation::query()
            ->whereBetween('payment_date', ["{$year}-01-01", "{$year}-12-31"])
            ->get(['id', 'payment_date', 'status', 'total_payable'])
            ->groupBy(static fn (F24Delegation $delegation): string => $delegation->payment_date->toDateString());
        $today = now()->toDateString();

        $deadlines = array_map(static function (array $deadline) use ($delegations, $today): array {
            $matching = $delegations->get($deadline['due_date'], collect());
            $settled = $matching->isNotEmpty() && $matching->every(static fn (F24Delegation $d): bool => in_array($d->status, [F24Delegation::PAID, F24Delegation::SETTLED], true));

            return [
                ...$deadline,
                'label' => __("f24_deadlines.kinds.{$deadline['kind']}", ['period' => $deadline['period']]),
                'overdue' => $deadline['due_date'] < $today && ! $settled,
                'delegations' => $matching->map(static fn (F24Delegation $d): array => ['id' => (string) $d->id, 'status' => $d->status, 'total_payable' => (string) $d->total_payable])->values()->all(),
            ];
        }, $this->calendar->forYear($year));

        return $this->successResponse($deadlines, __('f24_deadlines.messages.listed'));
    }

    #[OA\Get(path: '/api/v1/treasury/f24/delegations/{id}/pdf', operationId: 'downloadTreasuryF24SummaryPdf', summary: 'Printable summary of an F24 delegation', description: 'A working paper with the taxpayer, the lines by section and the totals. Not the official form: pay with the telematic file or the form of the Agenzia delle Entrate.', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Treasury F24'], parameters: [
        new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')),
    ], responses: [
        new OA\Response(response: 200, description: 'The summary', content: new OA\MediaType(mediaType: 'application/pdf')),
        new OA\Response(response: 404, description: 'Not found in the active company', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
    ])]
    public function summaryPdf(string $id): Response
    {
        $pdf = $this->summaries->render(F24Delegation::query()->findOrFail($id));

        return new Response($pdf->content, 200, ['Content-Type' => 'application/pdf', 'Content-Disposition' => 'attachment; filename="'.$pdf->filename.'"']);
    }
}
