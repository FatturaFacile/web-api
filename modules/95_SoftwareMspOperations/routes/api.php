<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\SoftwareMspOperations\Http\Controllers\AssetController;
use Modules\SoftwareMspOperations\Http\Controllers\BillingController;
use Modules\SoftwareMspOperations\Http\Controllers\CloudSubscriptionController;
use Modules\SoftwareMspOperations\Http\Controllers\ContractController;
use Modules\SoftwareMspOperations\Http\Controllers\DashboardController;
use Modules\SoftwareMspOperations\Http\Controllers\DistributorController;
use Modules\SoftwareMspOperations\Http\Controllers\PortalController;
use Modules\SoftwareMspOperations\Http\Controllers\ReleaseNoteController;
use Modules\SoftwareMspOperations\Http\Controllers\SlaController;
use Modules\SoftwareMspOperations\Http\Controllers\TicketIntegrationController;

/*
|--------------------------------------------------------------------------
| Software house, system integrator and MSP operations (Mod 281 / Issue #527)
|--------------------------------------------------------------------------
*/

// Staff: finance and operations roles (module "msp").
Route::prefix('api/v1/msp')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:msp'])
    ->group(function (): void {
        Route::get('dashboard', [DashboardController::class, 'dashboard'])->name('msp.dashboard');
        Route::get('kpis/history', [DashboardController::class, 'history'])->name('msp.kpis.history');
        Route::post('kpis/snapshot', [DashboardController::class, 'snapshot'])->name('msp.kpis.snapshot');

        // Prepaid-hours contracts and the immutable ledger.
        Route::get('contracts', [ContractController::class, 'index'])->name('msp.contracts.index');
        Route::post('contracts', [ContractController::class, 'store'])->name('msp.contracts.store');
        Route::get('contracts/{id}', [ContractController::class, 'show'])->whereUuid('id')->name('msp.contracts.show');
        Route::put('contracts/{id}', [ContractController::class, 'update'])->whereUuid('id')->name('msp.contracts.update');
        Route::delete('contracts/{id}', [ContractController::class, 'destroy'])->whereUuid('id')->name('msp.contracts.destroy');
        Route::post('contracts/{id}/activate', [ContractController::class, 'activate'])->whereUuid('id')->name('msp.contracts.activate');
        Route::post('contracts/{id}/cancel', [ContractController::class, 'cancel'])->whereUuid('id')->name('msp.contracts.cancel');
        Route::post('contracts/{id}/renew', [ContractController::class, 'renew'])->whereUuid('id')->name('msp.contracts.renew');
        Route::get('contracts/{id}/ledger', [ContractController::class, 'ledger'])->whereUuid('id')->name('msp.contracts.ledger');
        Route::post('contracts/{id}/adjustments', [ContractController::class, 'adjust'])->whereUuid('id')->name('msp.contracts.adjust');
        Route::post('contracts/{id}/top-ups', [ContractController::class, 'topUp'])->whereUuid('id')->name('msp.contracts.top-up');
        Route::get('contracts/{id}/deduction-preview', [ContractController::class, 'preview'])->whereUuid('id')->name('msp.contracts.deduction-preview');
        Route::get('contracts/{id}/renewal-preview', [ContractController::class, 'renewalPreview'])->whereUuid('id')->name('msp.contracts.renewal-preview');
        Route::post('contracts/{id}/renewal-proposals', [ContractController::class, 'propose'])->whereUuid('id')->name('msp.contracts.renewal-propose');
        Route::get('renewal-proposals', [ContractController::class, 'proposals'])->name('msp.renewal-proposals.index');
        Route::post('deductions/{id}/reverse', [ContractController::class, 'reverse'])->whereUuid('id')->name('msp.deductions.reverse');

        // SLA matrices, ticket timers and service credits.
        Route::get('sla-matrices', [SlaController::class, 'matrices'])->name('msp.sla-matrices.index');
        Route::post('sla-matrices', [SlaController::class, 'storeMatrix'])->name('msp.sla-matrices.store');
        Route::get('sla-matrices/{id}', [SlaController::class, 'showMatrix'])->whereUuid('id')->name('msp.sla-matrices.show');
        Route::put('sla-matrices/{id}', [SlaController::class, 'updateMatrix'])->whereUuid('id')->name('msp.sla-matrices.update');
        Route::delete('sla-matrices/{id}', [SlaController::class, 'destroyMatrix'])->whereUuid('id')->name('msp.sla-matrices.destroy');
        Route::get('sla/tickets', [SlaController::class, 'timers'])->name('msp.sla.tickets.index');
        Route::get('sla/tickets/by-ticket/{ticketId}', [SlaController::class, 'timerOfTicket'])->whereUuid('ticketId')->name('msp.sla.tickets.show');
        Route::post('sla/scan', [SlaController::class, 'scan'])->name('msp.sla.scan');
        Route::get('sla/credits', [SlaController::class, 'credits'])->name('msp.sla.credits.index');
        Route::post('sla/credits/compute', [SlaController::class, 'computeCredit'])->name('msp.sla.credits.compute');
        Route::post('sla/credits/{id}/apply', [SlaController::class, 'applyCredit'])->whereUuid('id')->name('msp.sla.credits.apply');
        Route::post('sla/credits/{id}/waive', [SlaController::class, 'waiveCredit'])->whereUuid('id')->name('msp.sla.credits.waive');

        // Cloud / SaaS subscriptions, seat changes with pro-rata, billing lines.
        Route::get('cloud-subscriptions', [CloudSubscriptionController::class, 'index'])->name('msp.cloud.index');
        Route::post('cloud-subscriptions', [CloudSubscriptionController::class, 'store'])->name('msp.cloud.store');
        Route::get('cloud-subscriptions/{id}', [CloudSubscriptionController::class, 'show'])->whereUuid('id')->name('msp.cloud.show');
        Route::put('cloud-subscriptions/{id}', [CloudSubscriptionController::class, 'update'])->whereUuid('id')->name('msp.cloud.update');
        Route::post('cloud-subscriptions/{id}/cancel', [CloudSubscriptionController::class, 'cancel'])->whereUuid('id')->name('msp.cloud.cancel');
        Route::get('cloud-subscriptions/{id}/seat-events', [CloudSubscriptionController::class, 'events'])->whereUuid('id')->name('msp.cloud.events');
        Route::get('cloud-subscriptions/{id}/seat-preview', [CloudSubscriptionController::class, 'preview'])->whereUuid('id')->name('msp.cloud.preview');
        Route::post('cloud-subscriptions/{id}/seat-changes', [CloudSubscriptionController::class, 'change'])->whereUuid('id')->name('msp.cloud.change');
        Route::get('seat-events', [CloudSubscriptionController::class, 'allEvents'])->name('msp.seat-events.index');
        Route::post('seat-events/{id}/approve', [CloudSubscriptionController::class, 'approve'])->whereUuid('id')->name('msp.seat-events.approve');
        Route::post('seat-events/{id}/reject', [CloudSubscriptionController::class, 'reject'])->whereUuid('id')->name('msp.seat-events.reject');
        Route::get('billing/pending-lines', [BillingController::class, 'pending'])->name('msp.billing.pending');
        Route::get('billing/lines', [BillingController::class, 'lines'])->name('msp.billing.lines');
        Route::post('billing/generate-recurring', [BillingController::class, 'generate'])->name('msp.billing.generate');
        Route::post('billing/invoices', [BillingController::class, 'invoice'])->name('msp.billing.invoice');

        // Distributor bills and reconciliation.
        Route::get('distributor-invoices', [DistributorController::class, 'index'])->name('msp.distributor.index');
        Route::post('distributor-invoices', [DistributorController::class, 'store'])->name('msp.distributor.store');
        Route::get('distributor-invoices/{id}', [DistributorController::class, 'show'])->whereUuid('id')->name('msp.distributor.show');
        Route::delete('distributor-invoices/{id}', [DistributorController::class, 'destroy'])->whereUuid('id')->name('msp.distributor.destroy');
        Route::put('distributor-lines/{id}', [DistributorController::class, 'mapLine'])->whereUuid('id')->name('msp.distributor.map-line');
        Route::get('reconciliation/runs', [DistributorController::class, 'runs'])->name('msp.reconciliation.runs');
        Route::post('reconciliation/runs', [DistributorController::class, 'run'])->name('msp.reconciliation.run');
        Route::get('reconciliation/runs/{id}', [DistributorController::class, 'showRun'])->whereUuid('id')->name('msp.reconciliation.show');
        Route::post('reconciliation/findings/{id}/fix', [DistributorController::class, 'fix'])->whereUuid('id')->name('msp.reconciliation.fix');

        // Customer CMDB.
        Route::get('assets', [AssetController::class, 'index'])->name('msp.assets.index');
        Route::get('assets/expiring', [AssetController::class, 'expiring'])->name('msp.assets.expiring');
        Route::post('assets', [AssetController::class, 'store'])->name('msp.assets.store');
        Route::get('assets/{id}', [AssetController::class, 'show'])->whereUuid('id')->name('msp.assets.show');
        Route::put('assets/{id}', [AssetController::class, 'update'])->whereUuid('id')->name('msp.assets.update');
        Route::delete('assets/{id}', [AssetController::class, 'destroy'])->whereUuid('id')->name('msp.assets.destroy');
        Route::post('assets/{id}/transition', [AssetController::class, 'transition'])->whereUuid('id')->name('msp.assets.transition');
        Route::post('assets/{id}/links', [AssetController::class, 'link'])->whereUuid('id')->name('msp.assets.link');
        Route::delete('assets/{id}/links/{type}/{linkedId}', [AssetController::class, 'unlink'])->whereUuid('id')->whereUuid('linkedId')->whereIn('type', ['ticket', 'contract'])->name('msp.assets.unlink');

        // Release notes.
        Route::get('release-notes', [ReleaseNoteController::class, 'index'])->name('msp.release-notes.index');
        Route::post('release-notes', [ReleaseNoteController::class, 'store'])->name('msp.release-notes.store');
        Route::put('release-notes/{id}', [ReleaseNoteController::class, 'update'])->whereUuid('id')->name('msp.release-notes.update');
        Route::delete('release-notes/{id}', [ReleaseNoteController::class, 'destroy'])->whereUuid('id')->name('msp.release-notes.destroy');
        Route::post('release-notes/{id}/publish', [ReleaseNoteController::class, 'publish'])->whereUuid('id')->name('msp.release-notes.publish');

        // Helpdesk ticket integration.
        Route::get('tickets/{ticketId}', [TicketIntegrationController::class, 'show'])->whereUuid('ticketId')->name('msp.tickets.show');
        Route::get('tickets/{ticketId}/deduction-preview', [TicketIntegrationController::class, 'preview'])->whereUuid('ticketId')->name('msp.tickets.deduction-preview');
        Route::put('tickets/{ticketId}/assets', [TicketIntegrationController::class, 'syncAssets'])->whereUuid('ticketId')->name('msp.tickets.assets');
    });

// Customer portal: the session of the signed-in customer resolves the tenant and the customer.
Route::prefix('api/v1/portal/msp')
    ->middleware(['api', 'portal.session', 'locale', 'throttle:60,1'])
    ->group(function (): void {
        Route::get('overview', [PortalController::class, 'overview'])->name('msp.portal.overview');
        Route::get('contracts/{id}/ledger', [PortalController::class, 'ledger'])->whereUuid('id')->name('msp.portal.ledger');
        Route::get('assets', [PortalController::class, 'assets'])->name('msp.portal.assets');
        Route::get('cloud-subscriptions', [PortalController::class, 'subscriptions'])->name('msp.portal.subscriptions');
        Route::get('cloud-subscriptions/{id}/seat-preview', [PortalController::class, 'seatPreview'])->whereUuid('id')->name('msp.portal.seat-preview');
        Route::post('cloud-subscriptions/{id}/seat-requests', [PortalController::class, 'requestSeats'])->whereUuid('id')->name('msp.portal.seat-request');
        Route::get('seat-requests', [PortalController::class, 'seatRequests'])->name('msp.portal.seat-requests');
        Route::post('seat-requests/{id}/approve', [PortalController::class, 'approve'])->whereUuid('id')->name('msp.portal.seat-approve');
        Route::post('seat-requests/{id}/reject', [PortalController::class, 'reject'])->whereUuid('id')->name('msp.portal.seat-reject');
        Route::get('release-notes', [PortalController::class, 'releaseNotes'])->name('msp.portal.release-notes');
        Route::get('release-notes/{id}/download', [PortalController::class, 'download'])->whereUuid('id')->name('msp.portal.release-note-download');
        Route::post('tickets', [PortalController::class, 'openTicket'])->name('msp.portal.tickets');
    });
