<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\SupplierPortal\Http\Controllers\AsnController;
use Modules\SupplierPortal\Http\Controllers\OrderAttachmentController;
use Modules\SupplierPortal\Http\Controllers\OrderChangeProposalController;
use Modules\SupplierPortal\Http\Controllers\PortalAsnController;
use Modules\SupplierPortal\Http\Controllers\PortalChangeProposalController;
use Modules\SupplierPortal\Http\Controllers\PortalOrderWorkspaceController;
use Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal;

$uuid = '[0-9a-fA-F-]{36}';

/*
| Order collaboration, internal side: the queue of the change proposals of the suppliers (approve applies them to the
| order, reject needs a reason), the incoming shipping notices with the lookup that pre-fills the goods receipt, and the
| technical files shared with the suppliers. module.access:supplier_portal decides who reads (GET) and who writes; the
| policy reserves the decision on a proposal.
*/
Route::prefix('api/v1/supplier-portal')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:supplier_portal'])
    ->name('api.v1.supplier-portal.')
    ->where(['id' => $uuid])
    ->group(function (): void {
        Route::get('/change-proposals', [OrderChangeProposalController::class, 'index'])->name('change-proposals.index');
        Route::get('/change-proposals/{id}', [OrderChangeProposalController::class, 'show'])->name('change-proposals.show');
        Route::post('/change-proposals/{id}/approve', [OrderChangeProposalController::class, 'approve'])->name('change-proposals.approve');
        Route::post('/change-proposals/{id}/reject', [OrderChangeProposalController::class, 'reject'])->name('change-proposals.reject');

        Route::get('/asns', [AsnController::class, 'index'])->name('asns.index');
        Route::get('/asns/{id}', [AsnController::class, 'show'])->name('asns.show');
        Route::get('/asns/{id}/packing-list', [AsnController::class, 'packingList'])->name('asns.packing-list');
        Route::get('/asns/{id}/sscc-labels', [AsnController::class, 'ssccLabels'])->name('asns.sscc-labels');

        Route::get('/purchase-orders/{id}/attachments', [OrderAttachmentController::class, 'index'])->name('order-attachments.index');
        Route::post('/purchase-orders/{id}/attachments', [OrderAttachmentController::class, 'store'])->name('order-attachments.store');
        Route::post('/purchase-orders/{id}/attachments/share', [OrderAttachmentController::class, 'share'])->name('order-attachments.share');
        Route::delete('/order-attachment-shares/{id}', [OrderAttachmentController::class, 'destroy'])->name('order-attachments.destroy');
    });

/*
| Order collaboration, goods receiving: the warehouse looks a shipping notice up (SSCC, notice number, delivery note), gets the
| lines and lots ready to receive, starts receiving and links the posted goods receipts. Gated by the inventory module access
| (read: every member; write: owners, administrators, warehouse, purchasing, technicians), as the goods receipt itself is.
*/
Route::prefix('api/v1/supplier-portal')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:inventory'])
    ->name('api.v1.supplier-portal.')
    ->where(['id' => $uuid])
    ->group(function (): void {
        Route::get('/asns/lookup', [AsnController::class, 'lookup'])->name('asns.lookup');
        Route::get('/asns/{id}/receiving', [AsnController::class, 'receiving'])->name('asns.receiving');
        Route::post('/asns/{id}/start-receiving', [AsnController::class, 'startReceiving'])->name('asns.start-receiving');
        Route::post('/asns/{id}/receipts', [AsnController::class, 'receipt'])->name('asns.receipts');
    });

/*
| Order collaboration, supplier side: the personal token (X-Supplier-Token) selects the tenant and the supplier; every
| record is scoped to both.
*/
Route::prefix('api/v1/supplier-self-service')
    ->middleware(['api', 'locale', 'throttle:60,1', AuthenticateSupplierPortal::class])
    ->name('api.v1.supplier-self-service.')
    ->where(['id' => $uuid, 'shareId' => $uuid])
    ->group(function (): void {
        Route::get('/purchase-orders/{id}/workspace', [PortalOrderWorkspaceController::class, 'show'])->name('purchase-orders.workspace');
        Route::post('/purchase-orders/{id}/confirm', [PortalOrderWorkspaceController::class, 'confirm'])->name('purchase-orders.confirm');
        Route::get('/purchase-orders/{id}/attachments', [PortalOrderWorkspaceController::class, 'attachments'])->name('purchase-orders.attachments.index');
        Route::get('/purchase-orders/{id}/attachments/{shareId}/download', [PortalOrderWorkspaceController::class, 'download'])->name('purchase-orders.attachments.download');
        Route::post('/purchase-orders/{id}/change-proposals', [PortalChangeProposalController::class, 'store'])->name('purchase-orders.change-proposals.store');

        Route::get('/change-proposals', [PortalChangeProposalController::class, 'index'])->name('change-proposals.index');
        Route::get('/change-proposals/{id}', [PortalChangeProposalController::class, 'show'])->name('change-proposals.show');
        Route::post('/change-proposals/{id}/withdraw', [PortalChangeProposalController::class, 'withdraw'])->name('change-proposals.withdraw');

        Route::get('/asns', [PortalAsnController::class, 'index'])->name('asns.index');
        Route::post('/asns', [PortalAsnController::class, 'store'])->name('asns.store');
        Route::get('/asns/{id}', [PortalAsnController::class, 'show'])->name('asns.show');
        Route::get('/asns/{id}/packing-list', [PortalAsnController::class, 'packingList'])->name('asns.packing-list');
        Route::get('/asns/{id}/sscc-labels', [PortalAsnController::class, 'ssccLabels'])->name('asns.sscc-labels');
        Route::put('/asns/{id}', [PortalAsnController::class, 'update'])->name('asns.update');
        Route::post('/asns/{id}/submit', [PortalAsnController::class, 'submit'])->name('asns.submit');
        Route::post('/asns/{id}/cancel', [PortalAsnController::class, 'cancel'])->name('asns.cancel');
    });
