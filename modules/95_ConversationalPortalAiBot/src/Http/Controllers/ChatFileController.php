<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Models\Invoice;
use App\Models\Tenant;
use App\Services\Pdf\DocumentPdfService;
use App\Services\Tenancy\TenantContext;
use Illuminate\Http\Request;
use Illuminate\Http\Response;
use OpenApi\Attributes as OA;

/**
 * Download of an invoice PDF through the short-lived signed link a chat card carries. The signature binds the invoice, the company and the account the
 * link was issued for; the invoice is read again under those two values, so a link of one customer never opens the invoice of another.
 */
final class ChatFileController extends Controller
{
    public function __construct(private readonly TenantContext $tenants, private readonly DocumentPdfService $pdf) {}

    #[OA\Get(path: '/api/v1/chatbot/files/invoices/{invoice}', operationId: 'chatbotInvoicePdf', summary: 'Download an invoice PDF through a signed chat link', security: [], tags: ['Chatbot'], responses: [new OA\Response(response: 200, description: 'PDF'), new OA\Response(response: 403, description: 'Invalid or expired link')])]
    public function invoice(Request $request, string $invoice): Response
    {
        $tenant = Tenant::query()->find((string) $request->query('t'));
        abort_if($tenant === null, 404);

        $this->tenants->setTenant($tenant);

        $model = Invoice::query()->where('tenant_id', $tenant->id)->where('contact_id', (string) $request->query('a'))->findOrFail($invoice);
        $rendered = $this->pdf->render($model);

        return response($rendered->content, 200, [
            'Content-Type' => 'application/pdf',
            'Content-Disposition' => 'attachment; filename="'.$rendered->filename.'"',
        ]);
    }
}
