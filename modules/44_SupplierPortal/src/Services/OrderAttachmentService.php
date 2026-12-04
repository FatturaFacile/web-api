<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Services;

use App\Models\Attachment;
use App\Models\PurchaseOrder as PlatformPurchaseOrder;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Storage;
use Illuminate\Support\Str;
use Modules\Procurement\Models\PurchaseOrder;
use Modules\Procurement\Models\PurchaseOrderLine;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierPortal\Exceptions\OrderCollaborationException;
use Modules\SupplierPortal\Models\OrderAttachmentShare;
use Symfony\Component\HttpFoundation\Response;
use Symfony\Component\HttpFoundation\StreamedResponse;

/**
 * Technical files of a purchase order (drawings, specifications, certificates) that the buyer shares with the supplier.
 * The files are the platform attachments of the order (private disk, one folder per company); a share makes one of them
 * visible on the portal, for the whole order or for one of its lines. The supplier only ever reaches the files shared on
 * its own orders, and the download is checked against the order, the supplier and the company on every request.
 */
final readonly class OrderAttachmentService
{
    /**
     * The classes the attachments of a purchase order are stored under (the platform model and the procurement one share the
     * table of the order).
     *
     * @var list<class-string>
     */
    public const array AttachableTypes = [PlatformPurchaseOrder::class, PurchaseOrder::class];

    public function __construct(private SupplierSelfService $self, private SupplierPortalLedger $ledger) {}

    /**
     * Files shared on an order of the supplier (404 for any other order).
     *
     * @return Collection<int, OrderAttachmentShare>
     */
    public function listForSupplier(Supplier $supplier, string $orderId): Collection
    {
        $order = $this->self->purchaseOrder($supplier, $orderId);

        return $this->shares((string) $order->tenant_id, (string) $order->id);
    }

    /**
     * Files shared on an order of the company, for the buyer.
     *
     * @return Collection<int, OrderAttachmentShare>
     */
    public function listForOrder(string $tenantId, string $orderId): Collection
    {
        return $this->shares($tenantId, (string) $this->order($tenantId, $orderId)->id);
    }

    /**
     * The stored file of a share, for the supplier that owns the order.
     *
     * @throws OrderCollaborationException when the file is gone from the storage
     */
    public function download(Supplier $supplier, string $orderId, string $shareId): StreamedResponse
    {
        $order = $this->self->purchaseOrder($supplier, $orderId);
        $share = OrderAttachmentShare::query()->where('tenant_id', $order->tenant_id)->where('purchase_order_id', $order->id)->findOrFail($shareId);
        $attachment = Attachment::query()->where('tenant_id', $order->tenant_id)->findOrFail($share->attachment_id);
        $disk = Storage::disk($attachment->getStorageDisk());

        if (! $disk->exists((string) $attachment->path)) {
            throw OrderCollaborationException::because('attachment_file_missing', [], Response::HTTP_NOT_FOUND);
        }

        $this->ledger->record('SUPPLIER_ORDER_ATTACHMENT_DOWNLOADED', $share, ['supplier_id' => $supplier->id, 'purchase_order_id' => $order->id]);

        return $disk->download((string) $attachment->path, (string) $attachment->original_name, ['X-Content-Type-Options' => 'nosniff']);
    }

    /**
     * Uploads a file on the order and shares it with the supplier.
     *
     * @param  array{kind: string, title?: ?string, purchase_order_line_id?: ?string}  $meta
     *
     * @throws OrderCollaborationException
     */
    public function upload(string $tenantId, string $orderId, UploadedFile $file, array $meta, ?string $actorId): OrderAttachmentShare
    {
        $order = $this->order($tenantId, $orderId);
        $this->assertLineOfOrder($order, $meta['purchase_order_line_id'] ?? null);

        $disk = (string) config('filesystems.private_disk', config('filesystems.default', 'local'));
        $extension = strtolower($file->getClientOriginalExtension() !== '' ? $file->getClientOriginalExtension() : (string) ($file->guessExtension() ?? 'bin'));
        $name = (string) $file->getClientOriginalName();
        $path = $file->storeAs("tenants/{$tenantId}/attachments", Str::uuid().'-'.Str::slug(pathinfo($name, PATHINFO_FILENAME)).'.'.$extension, $disk);

        return DB::transaction(function () use ($tenantId, $order, $file, $meta, $actorId, $disk, $path, $name): OrderAttachmentShare {
            $attachment = Attachment::create([
                'tenant_id' => $tenantId,
                'attachable_type' => (new PlatformPurchaseOrder)->getMorphClass(),
                'attachable_id' => $order->id,
                'uploaded_by' => $actorId,
                'original_name' => $name,
                'disk' => $disk,
                'path' => $path,
                'mime_type' => (string) $file->getMimeType(),
                'size' => $file->getSize(),
            ]);

            return $this->createShare($tenantId, $order, $attachment, $meta, $actorId);
        });
    }

    /**
     * Shares a file already attached to the order (through the platform attachments).
     *
     * @param  array{kind: string, title?: ?string, purchase_order_line_id?: ?string}  $meta
     *
     * @throws OrderCollaborationException
     */
    public function share(string $tenantId, string $orderId, string $attachmentId, array $meta, ?string $actorId): OrderAttachmentShare
    {
        $order = $this->order($tenantId, $orderId);
        $this->assertLineOfOrder($order, $meta['purchase_order_line_id'] ?? null);

        $attachment = Attachment::query()
            ->where('tenant_id', $tenantId)
            ->whereIn('attachable_type', self::AttachableTypes)
            ->where('attachable_id', $order->id)
            ->whereKey($attachmentId)
            ->first() ?? throw OrderCollaborationException::because('attachment_not_on_order');

        return DB::transaction(fn (): OrderAttachmentShare => $this->createShare($tenantId, $order, $attachment, $meta, $actorId));
    }

    /**
     * The supplier stops seeing the file; the attachment of the order is untouched.
     */
    public function unshare(string $tenantId, string $shareId): void
    {
        $share = OrderAttachmentShare::query()->where('tenant_id', $tenantId)->findOrFail($shareId);
        $share->delete();
        $this->ledger->record('SUPPLIER_ORDER_ATTACHMENT_UNSHARED', $share, ['purchase_order_id' => $share->purchase_order_id, 'attachment_id' => $share->attachment_id]);
    }

    /**
     * @return Collection<int, OrderAttachmentShare>
     */
    private function shares(string $tenantId, string $orderId): Collection
    {
        return OrderAttachmentShare::query()->with('attachment')->where('tenant_id', $tenantId)->where('purchase_order_id', $orderId)->orderBy('created_at')->get();
    }

    /**
     * @param  array{kind: string, title?: ?string, purchase_order_line_id?: ?string}  $meta
     */
    private function createShare(string $tenantId, PurchaseOrder $order, Attachment $attachment, array $meta, ?string $actorId): OrderAttachmentShare
    {
        $lineId = $meta['purchase_order_line_id'] ?? null;
        $title = isset($meta['title']) && trim((string) $meta['title']) !== '' ? trim((string) $meta['title']) : null;
        $share = OrderAttachmentShare::query()
            ->where('tenant_id', $tenantId)
            ->where('attachment_id', $attachment->id)
            ->where('purchase_order_id', $order->id)
            ->when($lineId === null, static fn ($query) => $query->whereNull('purchase_order_line_id'), static fn ($query) => $query->where('purchase_order_line_id', $lineId))
            ->first();

        if ($share === null) {
            $share = OrderAttachmentShare::create([
                'tenant_id' => $tenantId,
                'attachment_id' => $attachment->id,
                'purchase_order_id' => $order->id,
                'purchase_order_line_id' => $lineId,
                'kind' => $meta['kind'],
                'title' => $title,
                'shared_by' => $actorId,
            ]);
        } else {
            $share->update(['kind' => $meta['kind'], 'title' => $title]);
        }

        $this->ledger->record('SUPPLIER_ORDER_ATTACHMENT_SHARED', $share, ['purchase_order_id' => $order->id, 'attachment_id' => $attachment->id, 'kind' => $meta['kind']]);

        return $share->load('attachment');
    }

    private function order(string $tenantId, string $orderId): PurchaseOrder
    {
        return PurchaseOrder::query()->where('tenant_id', $tenantId)->findOrFail($orderId);
    }

    /**
     * @throws OrderCollaborationException when the line is not one of the order
     */
    private function assertLineOfOrder(PurchaseOrder $order, ?string $lineId): void
    {
        if ($lineId !== null && ! PurchaseOrderLine::query()->where('purchase_order_id', $order->id)->whereKey($lineId)->exists()) {
            throw OrderCollaborationException::because('attachment_line_not_in_order');
        }
    }
}
