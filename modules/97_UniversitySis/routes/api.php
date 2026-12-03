<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Route;
use Modules\UniversitySis\Http\Controllers\CareerController;
use Modules\UniversitySis\Http\Controllers\ExamController;
use Modules\UniversitySis\Http\Controllers\GraduationController;
use Modules\UniversitySis\Http\Controllers\MobilityController;
use Modules\UniversitySis\Http\Controllers\ProgramController;
use Modules\UniversitySis\Http\Controllers\StudyPlanController;
use Modules\UniversitySis\Http\Controllers\TuitionController;

/*
|--------------------------------------------------------------------------
| University and higher education student information system (Mod 400 / Issue #646)
|--------------------------------------------------------------------------
|
| Two access groups share the prefix: the registrar office and the teachers (module "university_sis") and the student endpoints (module
| "university_sis_student"), where the gate `university.career` limits a student to the own career.
*/
Route::prefix('api/v1/university')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:university_sis'])
    ->group(function (): void {
        Route::get('dashboard', [CareerController::class, 'dashboard'])->name('university.dashboard');

        Route::get('programs', [ProgramController::class, 'index'])->name('university.programs.index');
        Route::post('programs', [ProgramController::class, 'store'])->name('university.programs.store');
        Route::get('programs/{id}', [ProgramController::class, 'show'])->whereUuid('id')->name('university.programs.show');
        Route::put('programs/{id}', [ProgramController::class, 'update'])->whereUuid('id')->name('university.programs.update');
        Route::delete('programs/{id}', [ProgramController::class, 'destroy'])->whereUuid('id')->name('university.programs.destroy');
        Route::get('programs/{id}/catalog', [ProgramController::class, 'catalog'])->whereUuid('id')->name('university.programs.catalog');
        Route::get('courses', [ProgramController::class, 'courses'])->name('university.courses.index');
        Route::post('courses', [ProgramController::class, 'storeCourse'])->name('university.courses.store');
        Route::put('courses/{id}', [ProgramController::class, 'updateCourse'])->whereUuid('id')->name('university.courses.update');
        Route::delete('courses/{id}', [ProgramController::class, 'destroyCourse'])->whereUuid('id')->name('university.courses.destroy');
        Route::post('prerequisites', [ProgramController::class, 'storePrerequisite'])->name('university.prerequisites.store');
        Route::delete('prerequisites/{id}', [ProgramController::class, 'destroyPrerequisite'])->whereUuid('id')->name('university.prerequisites.destroy');

        Route::get('careers', [CareerController::class, 'index'])->name('university.careers.index');
        Route::post('careers', [CareerController::class, 'store'])->name('university.careers.store');
        Route::post('careers/rank-admissions', [CareerController::class, 'rankAdmissions'])->name('university.careers.rank-admissions');
        Route::put('careers/{id}', [CareerController::class, 'update'])->whereUuid('id')->name('university.careers.update');
        Route::post('careers/{id}/matriculate', [CareerController::class, 'matriculate'])->whereUuid('id')->name('university.careers.matriculate');
        Route::post('careers/{id}/status', [CareerController::class, 'status'])->whereUuid('id')->name('university.careers.status');
        Route::post('careers/{id}/renew', [CareerController::class, 'renew'])->whereUuid('id')->name('university.careers.renew');
        Route::post('careers/{id}/switch-program', [CareerController::class, 'switchProgram'])->whereUuid('id')->name('university.careers.switch-program');
        Route::post('careers/{id}/transfer-in', [CareerController::class, 'transferIn'])->whereUuid('id')->name('university.careers.transfer-in');
        Route::post('careers/{id}/transfer-out', [CareerController::class, 'transferOut'])->whereUuid('id')->name('university.careers.transfer-out');

        Route::get('study-plans', [StudyPlanController::class, 'index'])->name('university.study-plans.index');
        Route::post('study-plans/{id}/approve', [StudyPlanController::class, 'approve'])->whereUuid('id')->name('university.study-plans.approve');
        Route::post('study-plans/{id}/reject', [StudyPlanController::class, 'reject'])->whereUuid('id')->name('university.study-plans.reject');

        Route::get('tuition', [TuitionController::class, 'index'])->name('university.tuition.index');
        Route::post('careers/{id}/tuition/assess', [TuitionController::class, 'assess'])->whereUuid('id')->name('university.tuition.assess');
        Route::post('tuition/sweep-overdue', [TuitionController::class, 'sweepOverdue'])->name('university.tuition.sweep-overdue');
        Route::post('tuition/{id}/mark-paid', [TuitionController::class, 'markPaid'])->whereUuid('id')->name('university.tuition.mark-paid');
        Route::post('exports/{kind}', [TuitionController::class, 'export'])->name('university.exports');

        Route::get('exam-sessions', [ExamController::class, 'index'])->name('university.exam-sessions.index');
        Route::post('exam-sessions', [ExamController::class, 'store'])->name('university.exam-sessions.store');
        Route::put('exam-sessions/{id}', [ExamController::class, 'update'])->whereUuid('id')->name('university.exam-sessions.update');
        Route::delete('exam-sessions/{id}', [ExamController::class, 'destroy'])->whereUuid('id')->name('university.exam-sessions.destroy');
        Route::post('exam-sessions/{id}/close-booking', [ExamController::class, 'closeBooking'])->whereUuid('id')->name('university.exam-sessions.close-booking');
        Route::get('exam-sessions/{id}/bookings', [ExamController::class, 'bookings'])->whereUuid('id')->name('university.exam-sessions.bookings');
        Route::put('exam-sessions/{id}/grades', [ExamController::class, 'grades'])->whereUuid('id')->name('university.exam-sessions.grades');
        Route::post('exam-sessions/{id}/publish-grades', [ExamController::class, 'publish'])->whereUuid('id')->name('university.exam-sessions.publish');
        Route::post('exam-sessions/{id}/apply-silent-consent', [ExamController::class, 'silentConsent'])->whereUuid('id')->name('university.exam-sessions.silent-consent');
        Route::post('exam-sessions/{id}/close-minutes', [ExamController::class, 'closeMinutes'])->whereUuid('id')->name('university.exam-sessions.close-minutes');
        Route::get('exam-sessions/{id}/verify-seal', [ExamController::class, 'verifySeal'])->whereUuid('id')->name('university.exam-sessions.verify-seal');

        Route::get('mobility', [MobilityController::class, 'index'])->name('university.mobility.index');
        Route::post('mobility/{id}/approve', [MobilityController::class, 'approve'])->whereUuid('id')->name('university.mobility.approve');
        Route::post('mobility/{id}/reject', [MobilityController::class, 'reject'])->whereUuid('id')->name('university.mobility.reject');
        Route::post('mobility/{id}/tor', [MobilityController::class, 'tor'])->whereUuid('id')->name('university.mobility.tor');
        Route::post('mobility/{id}/recognize', [MobilityController::class, 'recognize'])->whereUuid('id')->name('university.mobility.recognize');

        Route::get('thesis', [GraduationController::class, 'index'])->name('university.thesis.index');
        Route::post('thesis/{id}/approve-supervisor', [GraduationController::class, 'approve'])->whereUuid('id')->name('university.thesis.approve');
        Route::post('thesis/{id}/plagiarism', [GraduationController::class, 'plagiarism'])->whereUuid('id')->name('university.thesis.plagiarism');
        Route::post('thesis/{id}/schedule', [GraduationController::class, 'schedule'])->whereUuid('id')->name('university.thesis.schedule');
        Route::post('thesis/{id}/graduate', [GraduationController::class, 'graduate'])->whereUuid('id')->name('university.thesis.graduate');
    });

Route::prefix('api/v1/university')
    ->middleware(['api', 'auth:sanctum', 'tenant', 'locale', 'module.access:university_sis_student'])
    ->group(function (): void {
        Route::get('me', [CareerController::class, 'me'])->name('university.me');

        Route::get('careers/{id}', [CareerController::class, 'show'])->whereUuid('id')->name('university.careers.show');
        Route::get('careers/{id}/events', [CareerController::class, 'events'])->whereUuid('id')->name('university.careers.events');
        Route::get('careers/{id}/transcript', [CareerController::class, 'transcript'])->whereUuid('id')->name('university.careers.transcript');
        Route::get('careers/{id}/catalog', [CareerController::class, 'catalog'])->whereUuid('id')->name('university.careers.catalog');
        Route::post('careers/{id}/simulate-gpa', [CareerController::class, 'simulate'])->whereUuid('id')->name('university.careers.simulate-gpa');

        Route::get('careers/{id}/study-plans', [StudyPlanController::class, 'forCareer'])->whereUuid('id')->name('university.careers.study-plans');
        Route::post('careers/{id}/study-plans/preview', [StudyPlanController::class, 'preview'])->whereUuid('id')->name('university.study-plans.preview');
        Route::post('careers/{id}/study-plans', [StudyPlanController::class, 'store'])->whereUuid('id')->name('university.study-plans.store');
        Route::put('study-plans/{id}', [StudyPlanController::class, 'update'])->whereUuid('id')->name('university.study-plans.update');
        Route::post('study-plans/{id}/submit', [StudyPlanController::class, 'submit'])->whereUuid('id')->name('university.study-plans.submit');

        Route::get('careers/{id}/tuition', [TuitionController::class, 'forCareer'])->whereUuid('id')->name('university.careers.tuition');

        Route::get('careers/{id}/exam-board', [ExamController::class, 'board'])->whereUuid('id')->name('university.careers.exam-board');
        Route::get('careers/{id}/bookings', [ExamController::class, 'careerBookings'])->whereUuid('id')->name('university.careers.bookings');
        Route::get('exam-sessions/{id}/eligibility', [ExamController::class, 'eligibility'])->whereUuid('id')->name('university.exam-sessions.eligibility');
        Route::post('exam-sessions/{id}/bookings', [ExamController::class, 'book'])->whereUuid('id')->name('university.exam-sessions.book');
        Route::delete('bookings/{id}', [ExamController::class, 'cancel'])->whereUuid('id')->name('university.bookings.cancel');
        Route::post('bookings/{id}/decision', [ExamController::class, 'decide'])->whereUuid('id')->name('university.bookings.decision');
        Route::post('careers/{id}/anvur-surveys', [ExamController::class, 'survey'])->whereUuid('id')->name('university.careers.anvur-surveys');

        Route::get('careers/{id}/mobility', [MobilityController::class, 'forCareer'])->whereUuid('id')->name('university.careers.mobility');
        Route::post('careers/{id}/mobility', [MobilityController::class, 'store'])->whereUuid('id')->name('university.careers.mobility.store');
        Route::post('mobility/{id}/submit', [MobilityController::class, 'submit'])->whereUuid('id')->name('university.mobility.submit');

        Route::get('careers/{id}/graduation', [GraduationController::class, 'forCareer'])->whereUuid('id')->name('university.careers.graduation');
        Route::post('careers/{id}/thesis', [GraduationController::class, 'store'])->whereUuid('id')->name('university.careers.thesis.store');
        Route::post('thesis/{id}/deposit', [GraduationController::class, 'deposit'])->whereUuid('id')->name('university.thesis.deposit');
        Route::get('thesis/{id}/diploma-supplement', [GraduationController::class, 'supplement'])->whereUuid('id')->name('university.thesis.diploma-supplement');
        Route::get('thesis/{id}/open-badge', [GraduationController::class, 'openBadge'])->whereUuid('id')->name('university.thesis.open-badge');
    });
