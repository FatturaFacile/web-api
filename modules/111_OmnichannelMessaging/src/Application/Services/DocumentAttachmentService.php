<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Application\Services;

use App\Models\Invoice;
use App\Models\Quote;
use App\Models\SalesOrder;
use App\Services\Pdf\DocumentPdfService;
use App\Services\Tenancy\TenantContext;
use Enterprise\MultiTenant\Scopes\TenantScope;
use Illuminate\Support\Facades\Storage;
use Illuminate\Support\Facades\URL;
use Illuminate\Support\Str;
use Illuminate\Validation\ValidationException;
use Modules\OmnichannelMessaging\Application\Support\ResolvedEntity;
use Modules\OmnichannelMessaging\Models\MessageDeliveryLog;

/**
 * Renders the PDF of an ERP document (invoice with its Swiss QR-bill or Italian courtesy copy, quote, sales order confirmation) onto the attachment disk,
 * and hands the gateways a temporary signed URL to it. The file is written outside any database transaction.
 */
final class DocumentAttachmentService
{
    public const string InvoicePdf = 'InvoiceQrBillPdf';

    public const string QuotePdf = 'QuotePdf';

    public const string OrderPdf = 'OrderConfirmationPdf';

    public function __construct(private readonly DocumentPdfService $pdf, private readonly TenantContext $tenant) {}

    /**
     * @return array{path: string, type: string, filename: string}
     *
     * @throws ValidationException when the record has no PDF
     */
    public function store(ResolvedEntity $entity): array
    {
        $type = match (true) {
            $entity->model instanceof Invoice => self::InvoicePdf,
            $entity->model instanceof Quote => self::QuotePdf,
            $entity->model instanceof SalesOrder => self::OrderPdf,
            default => throw ValidationException::withMessages(['attach_pdf' => __('omnichannel_errors.no_document_for_entity')]),
        };

        $rendered = $this->pdf->render($entity->model);
        $filename = Str::slug(pathinfo($rendered->filename, PATHINFO_FILENAME)) ?: 'document';
        $path = trim((string) config('omnichannel.attachments.directory', 'omnichannel'), '/').'/'.$this->tenant->getTenantId().'/'.Str::uuid7().'/'.$filename.'.pdf';

        Storage::disk($this->disk())->put($path, $rendered->content);

        return ['path' => $path, 'type' => $type, 'filename' => $filename.'.pdf'];
    }

    public function signedUrl(MessageDeliveryLog $log, ?int $ttlMinutes = null): ?string
    {
        if ($log->attachment_storage_path === null) {
            return null;
        }

        return URL::temporarySignedRoute('omnichannel.media', now()->addMinutes($ttlMinutes ?? (int) config('omnichannel.attachments.url_ttl_minutes', 60)), ['log' => $log->id]);
    }

    /**
     * The message a signed media URL points to, whatever company it belongs to (the signature is the credential).
     */
    public function locate(string $logId): ?MessageDeliveryLog
    {
        return Str::isUuid($logId) ? MessageDeliveryLog::query()->withoutGlobalScope(TenantScope::class)->find($logId) : null;
    }

    public function filename(MessageDeliveryLog $log): ?string
    {
        return $log->attachment_storage_path === null ? null : basename($log->attachment_storage_path);
    }

    public function exists(MessageDeliveryLog $log): bool
    {
        return $log->attachment_storage_path !== null && Storage::disk($this->disk())->exists($log->attachment_storage_path);
    }

    public function disk(): string
    {
        return (string) config('omnichannel.attachments.disk', 'local');
    }
}
