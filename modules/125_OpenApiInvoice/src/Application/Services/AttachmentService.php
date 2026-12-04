<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Application\Services;

use Illuminate\Contracts\Filesystem\Filesystem;
use Illuminate\Support\Facades\Http;
use Illuminate\Support\Facades\Storage;
use Illuminate\Support\Str;
use Modules\OpenApiInvoice\Domain\Exceptions\OpenApiInvoiceException;
use Modules\OpenApiInvoice\Models\OaiInvoice;
use Throwable;

/**
 * Attachments of an invoice (PDF courtesy copies and the like). The API hands out signed URLs that expire after about a day:
 * they are fetched into the storage disk by a job, and served from there. Only https URLs on the known hosts are followed.
 */
final class AttachmentService
{
    private const int MAX_BYTES = 26_214_400;

    private function disk(): Filesystem
    {
        $disk = config('openapi_invoice.attachment_disk');

        return Storage::disk(is_string($disk) && $disk !== '' ? $disk : null);
    }

    /**
     * Fetches every attachment that is not stored yet. A failed file is recorded and retried on the next refresh.
     */
    public function store(OaiInvoice $invoice): OaiInvoice
    {
        $attachments = (array) ($invoice->attachments ?? []);

        foreach ($attachments as $index => $attachment) {
            if (! empty($attachment['stored_path']) || empty($attachment['downloadUrl'])) {
                continue;
            }

            try {
                $this->assertAllowedUrl((string) $attachment['downloadUrl']);
                $response = Http::timeout(60)->withHeaders(['Accept' => '*/*'])->get((string) $attachment['downloadUrl']);

                if (! $response->successful() || strlen($response->body()) > self::MAX_BYTES) {
                    $attachments[$index]['download_error'] = 'HTTP '.$response->status();

                    continue;
                }

                $name = Str::slug(pathinfo((string) ($attachment['fileName'] ?? 'attachment'), PATHINFO_FILENAME), '_').'.'.(pathinfo((string) ($attachment['fileName'] ?? ''), PATHINFO_EXTENSION) ?: 'bin');
                $path = 'openapi-invoice/'.$invoice->tenant_id.'/'.$invoice->id.'/'.$index.'_'.$name;
                $this->disk()->put($path, $response->body());
                $attachments[$index]['stored_path'] = $path;
                $attachments[$index]['stored_at'] = now()->toIso8601String();
                unset($attachments[$index]['download_error']);
            } catch (Throwable $e) {
                $attachments[$index]['download_error'] = $e->getMessage();
            }
        }

        $invoice->forceFill(['attachments' => $attachments])->save();

        return $invoice->refresh();
    }

    /**
     * @return array{content: string, mime: string, filename: string}
     */
    public function read(OaiInvoice $invoice, int $index): array
    {
        $attachment = ((array) ($invoice->attachments ?? []))[$index] ?? null;

        if (! is_array($attachment)) {
            throw new OpenApiInvoiceException('attachment_not_found', 'Attachment not found.', 404);
        }

        if (empty($attachment['stored_path']) || ! $this->disk()->exists((string) $attachment['stored_path'])) {
            $invoice = $this->store($invoice);
            $attachment = ((array) ($invoice->attachments ?? []))[$index] ?? [];
        }

        if (empty($attachment['stored_path']) || ! $this->disk()->exists((string) $attachment['stored_path'])) {
            throw new OpenApiInvoiceException('attachment_unavailable', 'The attachment link expired: refresh the invoice to obtain a new one.', 409);
        }

        return [
            'content' => (string) $this->disk()->get((string) $attachment['stored_path']),
            'mime' => (string) ($attachment['mimeType'] ?? 'application/octet-stream'),
            'filename' => (string) ($attachment['fileName'] ?? 'attachment'),
        ];
    }

    private function assertAllowedUrl(string $url): void
    {
        $parts = parse_url($url);
        $host = strtolower((string) ($parts['host'] ?? ''));

        if (($parts['scheme'] ?? '') !== 'https' || $host === '') {
            throw new OpenApiInvoiceException('attachment_url_refused', 'The attachment URL must be https.', 422);
        }

        foreach ((array) config('openapi_invoice.attachment_host_suffixes', []) as $suffix) {
            if ($host === $suffix || str_ends_with($host, '.'.$suffix)) {
                return;
            }
        }

        throw new OpenApiInvoiceException('attachment_url_refused', 'The attachment host is not allowed.', 422);
    }
}
