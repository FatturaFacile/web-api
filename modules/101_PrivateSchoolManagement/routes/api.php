<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\PrivateSchoolManagement\Http\Controllers\AcademicSetupController;
use Modules\PrivateSchoolManagement\Http\Controllers\ClassRegisterController;
use Modules\PrivateSchoolManagement\Http\Controllers\EnrollmentTuitionController;
use Modules\PrivateSchoolManagement\Http\Controllers\MinisterialExportController;
use Modules\PrivateSchoolManagement\Http\Controllers\ReportCardScrutinyController;

Route::middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:private_school'])
    ->prefix('api/v1/private-schools')
    ->group(function (): void {
        Route::get('academic-years', [AcademicSetupController::class, 'indexAcademicYears']);
        Route::post('academic-years', [AcademicSetupController::class, 'storeAcademicYear']);
        Route::get('classes', [AcademicSetupController::class, 'indexClasses']);
        Route::post('classes', [AcademicSetupController::class, 'storeClass']);
        Route::get('subjects', [AcademicSetupController::class, 'indexSubjects']);
        Route::post('subjects', [AcademicSetupController::class, 'storeSubject']);
        Route::get('teacher-assignments', [AcademicSetupController::class, 'indexTeacherAssignments']);
        Route::post('teacher-assignments', [AcademicSetupController::class, 'storeTeacherAssignment']);

        Route::get('enrollments', [EnrollmentTuitionController::class, 'indexContracts']);
        Route::post('enrollments', [EnrollmentTuitionController::class, 'storeContract']);
        Route::post('enrollments/{contract}/override-arrears', [EnrollmentTuitionController::class, 'overrideArrearsLock']);
        Route::get('installments', [EnrollmentTuitionController::class, 'indexInstallments']);
        Route::post('installments/{installment}/pay', [EnrollmentTuitionController::class, 'markInstallmentPaid']);
        Route::post('metered-consumptions', [EnrollmentTuitionController::class, 'storeMeteredConsumption']);

        Route::post('register/lessons', [ClassRegisterController::class, 'signInLesson']);
        Route::post('register/attendance', [ClassRegisterController::class, 'recordAttendance']);
        Route::post('register/attendance/{attendanceLog}/justify', [ClassRegisterController::class, 'justifyAttendance']);
        Route::post('register/attendance/{attendanceLog}/review', [ClassRegisterController::class, 'reviewJustification']);
        Route::post('register/grades', [ClassRegisterController::class, 'storeGrade']);
        Route::post('register/conference-slots', [ClassRegisterController::class, 'storeConferenceSlot']);
        Route::post('register/conference-slots/{slot}/book', [ClassRegisterController::class, 'bookConferenceSlot']);

        Route::get('report-cards', [ReportCardScrutinyController::class, 'index']);
        Route::post('report-cards', [ReportCardScrutinyController::class, 'storeScrutiny']);
        Route::post('report-cards/{reportCard}/ratify-publish', [ReportCardScrutinyController::class, 'ratifyAndPublish']);
        Route::post('report-cards/{reportCard}/read-receipt', [ReportCardScrutinyController::class, 'markFamilyRead']);

        Route::get('exports', [MinisterialExportController::class, 'index']);
        Route::post('exports/sidi-mim', [MinisterialExportController::class, 'exportSidiMim']);
        Route::post('exports/ade-730', [MinisterialExportController::class, 'exportAde730']);
        Route::post('exports/ust-bfs', [MinisterialExportController::class, 'exportUstBfs']);
    });
