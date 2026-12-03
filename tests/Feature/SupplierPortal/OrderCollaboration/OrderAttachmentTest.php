<?php

declare(strict_types=1);

use App\Models\Attachment;
use App\Models\PurchaseOrder as PlatformPurchaseOrder;
use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\UploadedFile;
use Illuminate\Routing\Middleware\ThrottleRequests;
use Illuminate\Support\Facades\Mail;
use Illuminate\Support\Facades\Storage;
use Illuminate\Support\Str;
use Modules\Procurement\Models\PurchaseOrder;
use Modules\SupplierPortal\Models\OrderAttachmentShare;

require_once __DIR__.'/Support.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    Mail::fake();
    config(['filesystems.default' => 'local', 'filesystems.private_disk' => 'local']);
    Storage::fake('local');
    $this->withoutMiddleware(ThrottleRequests::class);
    $this->travelTo('2027-06-10 08:00:00');
    $this->tenant = ocTenant();
    $this->buyer = ocMember($this->tenant, 'purchasing');
    $this->supplier = ocSupplier($this->tenant);
    $this->token = ocToken($this->tenant, $this->buyer, $this->supplier);
    $this->order = ocOrder($this->supplier, [['qty' => '10', 'price' => '5.0000'], ['qty' => '20', 'price' => '1.0000']]);
});

afterEach(fn () => app(TenantContext::class)->clear());

function ocUpload(PurchaseOrder $order, array $extra = [], ?UploadedFile $file = null): mixed
{
    return ocActAs(test()->buyer, test()->tenant)->post(
        "/api/v1/supplier-portal/purchase-orders/{$order->id}/attachments",
        ['file' => $file ?? UploadedFile::fake()->createWithContent('bracket.pdf', '%PDF-1.4 bracket drawing'), 'kind' => 'drawing', ...$extra],
        ['Accept' => 'application/json'],
    );
}

/**
 * A file attached to the order through the platform attachments (the way the rest of the app does it).
 */
function ocPlainAttachment(PurchaseOrder $order, string $content = 'internal costing'): Attachment
{
    return app(TenantContext::class)->runWithTenant(Tenant::query()->findOrFail($order->tenant_id), static function () use ($order, $content): Attachment {
        $path = "tenants/{$order->tenant_id}/attachments/".Str::uuid().'-costing.pdf';
        Storage::disk('local')->put($path, $content);

        return Attachment::create(['tenant_id' => $order->tenant_id, 'attachable_type' => PlatformPurchaseOrder::class, 'attachable_id' => $order->id, 'original_name' => 'costing.pdf', 'disk' => 'local', 'path' => $path, 'mime_type' => 'application/pdf', 'size' => strlen($content)]);
    });
}

test('the buyer uploads a drawing, shares it on the order, and the supplier downloads the very same file', function (): void {
    $share = ocUpload($this->order, ['title' => 'Bracket drawing rev C'])->assertCreated()->json('data');

    expect($share['kind'])->toBe('drawing')->and($share['title'])->toBe('Bracket drawing rev C')->and($share['file_name'])->toBe('bracket.pdf')->and($share['purchase_order_line_id'])->toBeNull();
    Storage::disk('local')->assertExists(Attachment::query()->withoutGlobalScopes()->findOrFail($share['attachment_id'])->path);

    $listed = ocPortal($this->token)->getJson("/api/v1/supplier-self-service/purchase-orders/{$this->order->id}/attachments")->assertOk()->assertJsonCount(1, 'data')->json('data.0');
    expect($listed['id'])->toBe($share['id'])->and($listed)->not->toHaveKey('attachment_id')->and($listed)->not->toHaveKey('path');

    $download = ocPortal($this->token)->get("/api/v1/supplier-self-service/purchase-orders/{$this->order->id}/attachments/{$share['id']}/download")->assertOk();
    expect($download->streamedContent())->toBe('%PDF-1.4 bracket drawing')
        ->and($download->headers->get('X-Content-Type-Options'))->toBe('nosniff')
        ->and($download->headers->get('Content-Disposition'))->toContain('bracket.pdf');
});

test('a file can be shared for one line of the order only', function (): void {
    [$first] = ocLines($this->order);

    $share = ocUpload($this->order, ['purchase_order_line_id' => $first->id, 'kind' => 'specification'])->assertCreated()->json('data');

    expect($share['purchase_order_line_id'])->toBe($first->id)->and($share['kind'])->toBe('specification');
    ocUpload($this->order, ['purchase_order_line_id' => (string) Str::uuid()])->assertStatus(422)->assertJsonPath('code', 'ATTACHMENT_LINE_NOT_IN_ORDER');
});

test('uploads are refused for unknown kinds, disallowed types and oversized files', function (): void {
    ocUpload($this->order, ['kind' => 'invoice'])->assertStatus(422)->assertJsonValidationErrors('kind');
    ocUpload($this->order, [], UploadedFile::fake()->create('setup.exe', 10, 'application/octet-stream'))->assertStatus(422)->assertJsonValidationErrors('file');
    ocUpload($this->order, [], UploadedFile::fake()->create('huge.pdf', 21000, 'application/pdf'))->assertStatus(422)->assertJsonValidationErrors('file');
    ocUpload($this->order, [], UploadedFile::fake()->create('model.step', 10, 'application/octet-stream'))->assertCreated();
});

test('only files that were shared are visible: the other attachments of the order stay internal', function (): void {
    $internal = ocPlainAttachment($this->order);
    $shared = ocPlainAttachment($this->order, 'drawing');

    ocPortal($this->token)->getJson("/api/v1/supplier-self-service/purchase-orders/{$this->order->id}/attachments")->assertOk()->assertJsonCount(0, 'data');

    $share = ocActAs($this->buyer, $this->tenant)->postJson("/api/v1/supplier-portal/purchase-orders/{$this->order->id}/attachments/share", ['attachment_id' => $shared->id, 'kind' => 'drawing'])->assertCreated()->json('data');
    expect($share['file_name'])->toBe('costing.pdf');

    $visible = ocPortal($this->token)->getJson("/api/v1/supplier-self-service/purchase-orders/{$this->order->id}/attachments")->assertOk()->assertJsonCount(1, 'data')->json('data');
    expect($visible[0]['id'])->toBe($share['id']);

    // The identifier of the attachment itself is not a share: it cannot be downloaded through the portal.
    ocPortal($this->token)->get("/api/v1/supplier-self-service/purchase-orders/{$this->order->id}/attachments/{$internal->id}/download")->assertNotFound();
});

test('sharing the same file again updates the share instead of duplicating it', function (): void {
    $attachment = ocPlainAttachment($this->order);
    $first = ocActAs($this->buyer, $this->tenant)->postJson("/api/v1/supplier-portal/purchase-orders/{$this->order->id}/attachments/share", ['attachment_id' => $attachment->id, 'kind' => 'other'])->assertCreated()->json('data.id');
    $second = ocActAs($this->buyer, $this->tenant)->postJson("/api/v1/supplier-portal/purchase-orders/{$this->order->id}/attachments/share", ['attachment_id' => $attachment->id, 'kind' => 'certificate', 'title' => 'ISO'])->assertCreated()->json('data');

    expect($second['id'])->toBe($first)->and($second['kind'])->toBe('certificate')->and(OrderAttachmentShare::query()->withoutGlobalScopes()->count())->toBe(1);
});

test('only a file attached to this very order can be shared', function (): void {
    $otherOrder = ocOrder($this->supplier, [['qty' => '1', 'price' => '1.0000']]);
    $foreign = ocPlainAttachment($otherOrder);

    ocActAs($this->buyer, $this->tenant)->postJson("/api/v1/supplier-portal/purchase-orders/{$this->order->id}/attachments/share", ['attachment_id' => $foreign->id, 'kind' => 'drawing'])->assertStatus(422)->assertJsonPath('code', 'ATTACHMENT_NOT_ON_ORDER');
    ocActAs($this->buyer, $this->tenant)->postJson("/api/v1/supplier-portal/purchase-orders/{$this->order->id}/attachments/share", ['attachment_id' => (string) Str::uuid(), 'kind' => 'drawing'])->assertStatus(422)->assertJsonPath('code', 'ATTACHMENT_NOT_ON_ORDER');
});

test('the buyer lists the shared files and can stop sharing one', function (): void {
    $share = ocUpload($this->order)->assertCreated()->json('data.id');

    ocActAs($this->buyer, $this->tenant)->getJson("/api/v1/supplier-portal/purchase-orders/{$this->order->id}/attachments")->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', $share);

    ocActAs($this->buyer, $this->tenant)->deleteJson("/api/v1/supplier-portal/order-attachment-shares/{$share}")->assertNoContent();

    ocPortal($this->token)->getJson("/api/v1/supplier-self-service/purchase-orders/{$this->order->id}/attachments")->assertOk()->assertJsonCount(0, 'data');
    ocPortal($this->token)->get("/api/v1/supplier-self-service/purchase-orders/{$this->order->id}/attachments/{$share}/download")->assertNotFound();
    expect(Attachment::query()->withoutGlobalScopes()->count())->toBe(1);
});

test('a supplier never downloads or lists the files of another supplier\'s order', function (): void {
    $share = ocUpload($this->order)->assertCreated()->json('data.id');
    $otherSupplier = ocSupplier($this->tenant);
    $otherToken = ocToken($this->tenant, $this->buyer, $otherSupplier);
    $otherOrder = ocOrder($otherSupplier, [['qty' => '1', 'price' => '1.0000']]);

    ocPortal($otherToken)->getJson("/api/v1/supplier-self-service/purchase-orders/{$this->order->id}/attachments")->assertNotFound();
    ocPortal($otherToken)->get("/api/v1/supplier-self-service/purchase-orders/{$this->order->id}/attachments/{$share}/download")->assertNotFound();
    // Own order, but the identifier of a share of someone else's order.
    ocPortal($otherToken)->get("/api/v1/supplier-self-service/purchase-orders/{$otherOrder->id}/attachments/{$share}/download")->assertNotFound();
    ocPortal($otherToken)->getJson("/api/v1/supplier-self-service/purchase-orders/{$otherOrder->id}/attachments")->assertOk()->assertJsonCount(0, 'data');
});

test('another company can neither list, upload, share nor unshare on this order', function (): void {
    $share = ocUpload($this->order)->assertCreated()->json('data.id');
    $attachment = ocPlainAttachment($this->order);
    $otherTenant = ocTenant('Altra Azienda');
    $stranger = ocMember($otherTenant, 'admin');

    ocActAs($stranger, $otherTenant)->getJson("/api/v1/supplier-portal/purchase-orders/{$this->order->id}/attachments")->assertNotFound();
    ocUploadAs($stranger, $otherTenant, $this->order)->assertNotFound();
    ocActAs($stranger, $otherTenant)->postJson("/api/v1/supplier-portal/purchase-orders/{$this->order->id}/attachments/share", ['attachment_id' => $attachment->id, 'kind' => 'drawing'])->assertNotFound();
    ocActAs($stranger, $otherTenant)->deleteJson("/api/v1/supplier-portal/order-attachment-shares/{$share}")->assertNotFound();
});

function ocUploadAs(mixed $user, mixed $tenant, PurchaseOrder $order): mixed
{
    return ocActAs($user, $tenant)->post("/api/v1/supplier-portal/purchase-orders/{$order->id}/attachments", ['file' => UploadedFile::fake()->create('x.pdf', 10, 'application/pdf'), 'kind' => 'drawing'], ['Accept' => 'application/json']);
}

test('sharing files is a write on the supplier portal: readers see them but cannot upload, share or unshare', function (): void {
    $share = ocUpload($this->order)->assertCreated()->json('data.id');
    $accountant = ocMember($this->tenant, 'accountant');
    $member = ocMember($this->tenant, 'member');

    ocActAs($accountant, $this->tenant)->getJson("/api/v1/supplier-portal/purchase-orders/{$this->order->id}/attachments")->assertOk()->assertJsonCount(1, 'data');
    ocUploadAs($member, $this->tenant, $this->order)->assertForbidden();
    ocActAs($member, $this->tenant)->deleteJson("/api/v1/supplier-portal/order-attachment-shares/{$share}")->assertForbidden();
});

test('a share whose file disappeared from the storage answers with a clear error', function (): void {
    $share = ocUpload($this->order)->assertCreated()->json('data');
    Storage::disk('local')->delete(Attachment::query()->withoutGlobalScopes()->findOrFail($share['attachment_id'])->path);

    ocPortal($this->token)->get("/api/v1/supplier-self-service/purchase-orders/{$this->order->id}/attachments/{$share['id']}/download")->assertNotFound()->assertJsonPath('code', 'ATTACHMENT_FILE_MISSING');
});

test('the attachment keeps the platform attachment contract so the generic attachment list shows it too', function (): void {
    $share = ocUpload($this->order)->assertCreated()->json('data');
    $attachment = Attachment::query()->withoutGlobalScopes()->findOrFail($share['attachment_id']);

    expect($attachment->attachable_type)->toBe(PlatformPurchaseOrder::class)
        ->and($attachment->attachable_id)->toBe($this->order->id)
        ->and($attachment->tenant_id)->toBe($this->tenant->id)
        ->and($attachment->path)->toStartWith("tenants/{$this->tenant->id}/attachments/");
});
