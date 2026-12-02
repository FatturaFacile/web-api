<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\SupplierPortal\Http\Controllers\ComplianceController;
use Modules\SupplierPortal\Http\Controllers\PortalAuthController;
use Modules\SupplierPortal\Http\Controllers\PortalDossierController;
use Modules\SupplierPortal\Http\Controllers\PortalOrgUserController;
use Modules\SupplierPortal\Http\Controllers\PortalUserAdminController;
use Modules\SupplierPortal\Http\Middleware\AuthenticateSupplierPortal;

$uuid = '[0-9a-fA-F-]{36}';

/*
| Internal side: the compliance dossier of the suppliers (matrix, documents, history, preview, templates), the emergency
| overrides of the compliance block and the portal users of the suppliers. module.access:supplier_portal decides who
| reads and who writes; the policy reserves the overrides and the portal user management.
*/
Route::prefix('api/v1/supplier-portal')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:supplier_portal'])
    ->name('api.v1.supplier-portal.')
    ->where(['id' => $uuid, 'supplierId' => $uuid, 'requirementId' => $uuid])
    ->group(function (): void {
        Route::get('/suppliers/{supplierId}/compliance', [ComplianceController::class, 'dossier'])->name('compliance.dossier');
        Route::get('/suppliers/{supplierId}/compliance/requirements/{requirementId}/history', [ComplianceController::class, 'history'])->name('compliance.history');
        Route::get('/compliance/suppliers', [ComplianceController::class, 'suppliers'])->name('compliance.suppliers');
        Route::get('/compliance/documents', [ComplianceController::class, 'documents'])->name('compliance.documents');
        Route::get('/compliance/catalogue', [ComplianceController::class, 'catalogue'])->name('compliance.catalogue');
        Route::get('/documents/{id}/preview', [ComplianceController::class, 'preview'])->name('documents.preview');

        Route::get('/compliance/overrides', [ComplianceController::class, 'overrides'])->name('compliance.overrides.index');
        Route::post('/compliance/overrides', [ComplianceController::class, 'grantOverride'])->name('compliance.overrides.store');
        Route::post('/compliance/overrides/{id}/revoke', [ComplianceController::class, 'revokeOverride'])->name('compliance.overrides.revoke');

        Route::get('/suppliers/{supplierId}/portal-users', [PortalUserAdminController::class, 'index'])->name('portal-users.index');
        Route::post('/suppliers/{supplierId}/portal-users', [PortalUserAdminController::class, 'invite'])->name('portal-users.invite');
        Route::post('/portal-users/{id}/suspend', [PortalUserAdminController::class, 'suspend'])->name('portal-users.suspend');
        Route::post('/portal-users/{id}/reactivate', [PortalUserAdminController::class, 'reactivate'])->name('portal-users.reactivate');
        Route::post('/portal-users/{id}/resend-invitation', [PortalUserAdminController::class, 'resendInvitation'])->name('portal-users.resend-invitation');
    });

/*
| Supplier side, public: the passwordless login. Throttled, and the answers never reveal whether an address is known.
*/
Route::prefix('api/v1/supplier-self-service/auth')
    ->middleware(['api', 'locale', 'throttle:10,1'])
    ->name('api.v1.supplier-self-service.auth.')
    ->group(function (): void {
        Route::post('/login-request', [PortalAuthController::class, 'loginRequest'])->name('login-request');
        Route::post('/verify', [PortalAuthController::class, 'verify'])->name('verify');
        Route::post('/second-factor', [PortalAuthController::class, 'secondFactor'])->name('second-factor');
    });

/*
| Supplier side, authenticated by the legacy X-Supplier-Token or by the bearer session of the passwordless login.
*/
Route::prefix('api/v1/supplier-self-service')
    ->middleware(['api', 'locale', 'throttle:60,1', AuthenticateSupplierPortal::class])
    ->name('api.v1.supplier-self-service.')
    ->where(['id' => $uuid, 'requirementId' => $uuid])
    ->group(function (): void {
        Route::get('/auth/session', [PortalAuthController::class, 'session'])->name('auth.session');
        Route::post('/auth/logout', [PortalAuthController::class, 'logout'])->name('auth.logout');
        Route::post('/auth/2fa/setup', [PortalAuthController::class, 'twoFactorSetup'])->name('auth.2fa.setup');
        Route::post('/auth/2fa/enable', [PortalAuthController::class, 'twoFactorEnable'])->name('auth.2fa.enable');
        Route::post('/auth/2fa/send-code', [PortalAuthController::class, 'twoFactorSendCode'])->name('auth.2fa.send-code');
        Route::post('/auth/2fa/disable', [PortalAuthController::class, 'twoFactorDisable'])->name('auth.2fa.disable');

        Route::get('/dossier', [PortalDossierController::class, 'show'])->name('dossier.show');
        Route::get('/dossier/requirements/{requirementId}/history', [PortalDossierController::class, 'history'])->name('dossier.history');
        Route::get('/dossier/documents/{id}/file', [PortalDossierController::class, 'file'])->name('dossier.file');

        Route::get('/org/users', [PortalOrgUserController::class, 'index'])->name('org.users.index');
        Route::post('/org/users', [PortalOrgUserController::class, 'store'])->name('org.users.store');
        Route::put('/org/users/{id}', [PortalOrgUserController::class, 'update'])->name('org.users.update');
        Route::post('/org/users/{id}/suspend', [PortalOrgUserController::class, 'suspend'])->name('org.users.suspend');
        Route::post('/org/users/{id}/reactivate', [PortalOrgUserController::class, 'reactivate'])->name('org.users.reactivate');
    });
