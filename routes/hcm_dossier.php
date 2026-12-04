<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\HumanResources\Http\Controllers\HcmDossierController;

Route::prefix('v1/hcm')->middleware(['auth:sanctum', 'tenant', 'locale'])->group(function (): void {
    // The employee reads their own dossier and files change requests without the HR module role.
    Route::get('/me/dossier', [HcmDossierController::class, 'myDossier']);
    Route::get('/me/documents', [HcmDossierController::class, 'myDocuments']);
    Route::post('/me/change-requests', [HcmDossierController::class, 'submitChangeRequest']);

    Route::middleware('module.access:hr')->group(function (): void {
        Route::get('/employees', [HcmDossierController::class, 'index']);
        Route::post('/employees', [HcmDossierController::class, 'store']);
        Route::get('/employees/{id}', [HcmDossierController::class, 'show']);
        Route::put('/employees/{id}', [HcmDossierController::class, 'update']);
        Route::delete('/employees/{id}', [HcmDossierController::class, 'destroy']);

        Route::get('/employees/{id}/history', [HcmDossierController::class, 'history']);
        Route::post('/employees/{id}/amendments', [HcmDossierController::class, 'recordAmendment']);

        Route::get('/employees/{id}/permit-profile', [HcmDossierController::class, 'showPermitProfile']);
        Route::put('/employees/{id}/permit-profile', [HcmDossierController::class, 'upsertPermitProfile']);
        Route::post('/employees/{id}/remote-work-logs', [HcmDossierController::class, 'storeRemoteWorkLog']);
        Route::get('/employees/{id}/remote-work-summary', [HcmDossierController::class, 'remoteWorkSummary']);

        Route::post('/payslip-batches/split-and-publish', [HcmDossierController::class, 'splitAndPublishPayslips']);
        Route::get('/payslip-batches', [HcmDossierController::class, 'listBatches']);
        Route::get('/payslip-batches/{id}', [HcmDossierController::class, 'showBatch']);
        Route::post('/payslip-batches/{id}/assign-unmatched', [HcmDossierController::class, 'assignUnmatchedPage']);

        Route::get('/employees/{id}/documents', [HcmDossierController::class, 'employeeDocuments']);
        Route::get('/documents/{id}/view', [HcmDossierController::class, 'viewDocument']);
        Route::get('/documents/{id}/download', [HcmDossierController::class, 'downloadDocument']);
        Route::get('/documents/{id}/delivery-proof', [HcmDossierController::class, 'documentDeliveryProof']);

        Route::get('/change-requests', [HcmDossierController::class, 'listChangeRequests']);
        Route::post('/change-requests/{id}/review', [HcmDossierController::class, 'reviewChangeRequest']);

        Route::get('/dashboard/compliance-alerts', [HcmDossierController::class, 'complianceAlerts']);
        Route::get('/reference/border-municipalities', [HcmDossierController::class, 'borderMunicipalities']);
    });
});
